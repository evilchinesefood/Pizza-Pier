using System;
using DotyArcade.Sdk;
using static DotyArcade.Games.PizzaPier.PierState;

namespace DotyArcade.Games.PizzaPier
{
    public sealed partial class PizzaPierGame : IGameModule
    {
        GameContext context;
        internal PierState S { get; private set; }
        internal bool Reduced => context?.Settings.ReducedMotion ?? true;
        internal bool Keyboard => context != null && context.Players[0].ControllerId < 0;
        internal bool Paused { get; private set; }
        internal event Action<PierEvent> Changed;
        bool saveDue;
        int held;
        float repeat;

        public void Start(GameContext player)
        {
            context = player ?? throw new ArgumentNullException(nameof(player));
            S = new PierState();
            Paused = saveDue = false; held = 0; repeat = 0;
        }
        public void Pause() => Paused = true;
        public void Resume() { if (context != null) Paused = false; }
        public void Exit()
        {
            Paused = true; Changed = null; context = null; S = null;
        }
        public byte[] CaptureCheckpoint() => PierSave.Write(S);
        public void Restore(byte[] payload)
        {
            var copy = PierSave.Read(payload);
            S = copy;
            held = 0; repeat = 0; saveDue = false;
        }
        public static string Preview(byte[] checkpoint)
        {
            var s = PierSave.Read(checkpoint);
            if (s.Won) return $"Lighthouse lit · {s.Medals}/4 races";
            if (s.Served == 0) return s.Hand > 0 ? $"{s.Hand} on the tray" : "First order";
            return $"{s.Served} pies · {s.Cash} coins";
        }
        public GameHud Hud => S == null ? default : new GameHud(Goal, S.Cash.ToString(), "A  " + Prompt, S.Won);
        void Checkpoint()
        {
            saveDue = false;
            if (!context.Saves.IsGuest) context.Saves.Checkpoint(CaptureCheckpoint());
        }
        void Emit(ActionKind type, Spot from, Spot to, string text = "", int count = 1)
            => Changed?.Invoke(new PierEvent(type, from, to, text, count));

        internal Stop Suggest()
        {
            if (S.RunTo != Stop.None) return S.RunTo;
            if (S.Hand == 0)
            {
                if (S.Has(Plan.Twin) && S.Stock[1] > 0 &&
                    (S.Stock[0] == 0 || (At(Stop.Twin) - S.Chef).Length + .25f < (At(Stop.Oven) - S.Chef).Length))
                    return Stop.Twin;
                return Stop.Oven;
            }
            if (S.Challenge == Rush.Drinks && S.Drinks < S.Hand && !S.Active(Boost.Soda))
                return Stop.Fizz;
            bool campaign = S.Challenge == Rush.None;
            if (S.Orders[1].Ready && (S.Challenge == Rush.Picnic || (campaign && S.Orders[1].Number < TableGoal)))
                return Stop.Picnic;
            if (S.Orders[2].Ready && (S.Challenge == Rush.Regatta || (campaign && S.Orders[2].Number < BoatGoal)))
                return Stop.Boat;
            if (S.Challenge == Rush.Regatta && S.Orders[2].Cooldown < 2 * Hz) return Stop.Boat;
            if (S.Challenge == Rush.Picnic && S.Orders[1].Cooldown < 2 * Hz) return Stop.Picnic;
            if (campaign && S.Hand >= 3 && S.Orders[2].Ready) return Stop.Boat;
            if (campaign && S.Hand >= 2 && S.Orders[1].Ready) return Stop.Picnic;
            return Stop.Counter;
        }
        internal string Prompt
        {
            get
            {
                var stop = Suggest();
                switch (stop)
                {
                    case Stop.Oven: return S.Stock[0] == 0 ? "Wait at oven" : "Grab pizzas";
                    case Stop.Twin: return "Use twin oven";
                    case Stop.Fizz: return "Pour drinks";
                    case Stop.Picnic: return "Serve picnic";
                    case Stop.Boat: return "Load boat";
                    default: return "Serve counter";
                }
            }
        }
        static bool Bad(float v) => float.IsNaN(v) || float.IsInfinity(v);
        public void Tick(InputFrame input, float seconds)
        {
            if (Paused || context == null || Bad(seconds) || seconds < 0 ||
                Bad(input.MoveX) || Bad(input.MoveY) || Bad(input.LookX) || Bad(input.LookY)) return;
            seconds = Math.Min(.067f, seconds);
            input.MoveX = Math.Clamp(input.MoveX, -1, 1);
            input.MoveY = Math.Clamp(input.MoveY, -1, 1);
            if (S.Page != Page.Deck) { Menu(input, seconds); return; }
            if (input.Y)
            {
                if (S.Challenge != Rush.None)
                {
                    Emit(ActionKind.Notice, S.Chef, S.Chef, Races[(int)S.Challenge].Task);
                    // A race must not stop its clock when the build button is pressed.
                }
                else
                {
                    S.Page = Page.Plans; S.Chosen = Recommended; S.Hint = 0; held = 0; repeat = 0;
                    context.Audio.Play(Cue.Confirm);
                    return;
                }
            }
            var axis = new Spot(input.MoveX, input.MoveY);
            float magnitude = axis.Length;
            if (magnitude < .18f) axis = default;
            else
            {
                axis = axis.Unit * Math.Min(1, magnitude);
                S.RunTo = Stop.None;
            }
            if (input.A)
            {
                Stop target = Suggest();
                if (axis.Length == 0) S.RunTo = target;
                else if ((S.Chef - At(target)).Length <= 2.4f && Interact(target) &&
                         S.Challenge != Rush.None && S.Score >= Races[(int)S.Challenge].Target)
                {
                    // An input edge can finish a delivery between two simulation steps.
                    // Settle it before publishing a checkpoint, even on a 120 Hz display.
                    RaceClock(false);
                    Checkpoint();
                    return;
                }
            }
            if (input.X && S.DashWait == 0)
            {
                var dir = axis.Length > 0 ? axis.Unit : (At(Suggest()) - S.Chef).Unit;
                S.DashDir = dir.Length > 0 ? dir : S.Facing;
                S.DashLeft = DashTime; S.DashWait = DashPeriod;
                Emit(ActionKind.Dash, S.Chef, S.Chef);
            }
            S.Remainder += (double)seconds * Hz;
            while (S.Remainder >= 1 && S.Page == Page.Deck)
            {
                S.Remainder--;
                Step(axis);
            }
            if (S.Page != Page.Deck) S.Remainder = 0;
            if (saveDue) Checkpoint();
        }

        void Step(Spot axis)
        {
            S.Ticks++;
            if (S.ComboLeft > 0 && --S.ComboLeft == 0) S.Combos = 0;
            if (S.DashWait > 0) S.DashWait--;
            for (int i = 0; i < S.Power.Length; i++) if (S.Power[i] > 0) S.Power[i]--;
            for (int i = 0; i < 2; i++)
            {
                if (i == 1 && !S.Has(Plan.Twin)) continue;
                if (S.Stock[i] >= S.Shelves(i)) continue;
                S.OvenTime[i] += S.Active(Boost.Turbo) ? 3 : 1;
                if (S.OvenTime[i] >= S.BakeTime(i)) { S.Stock[i]++; S.OvenTime[i] = 0; }
            }
            for (int i = 0; i < S.Orders.Length; i++)
            {
                Ticket order = S.Orders[i];
                if (order.Cooldown <= 0 || --order.Cooldown > 0) continue;
                int size = i == 0 ? (order.Number % 4 == 1 ? 1 : order.Number % 4 == 3 ? 3 : 2)
                    : i == 1 ? 2 + S.Level(Plan.Picnic) : 3 + S.Level(Plan.Boat);
                order.Open(size);
            }
            bool dash = S.DashLeft > 0;
            var move = axis;
            if (dash) { S.DashLeft--; move = S.DashDir; }
            else if (S.RunTo != Stop.None)
            {
                var path = At(S.RunTo) - S.Chef;
                move = path.Length > Reach(S.RunTo, true) ? path.Unit : default;
            }
            if (move.Length > 0) S.Facing = move.Unit;
            S.Chef = (S.Chef + move * ((dash ? 16.5f : S.Speed) / Hz)).OnDeck;
            PowerUps();
            if (S.RunTo != Stop.None)
            {
                var target = S.RunTo;
                if ((At(target) - S.Chef).Length <= Reach(target, true) && Interact(target))
                {
                    S.RunTo = Stop.None;
                    S.DashLeft = 0;
                }
            }
            else if (axis.Length > 0 || dash)
            {
                for (var stop = Stop.Oven; stop <= Stop.Boat; stop++)
                    if ((At(stop) - S.Chef).Length <= Reach(stop, false) && Interact(stop)) break;
            }
            Porter();
            RaceClock();
        }

        float Reach(Stop stop, bool assisted)
        {
            if (stop >= Stop.Counter && S.Active(Boost.Toss)) return assisted ? 7.1f : 2.5f;
            return assisted ? 1.17f : 1.06f;
        }
        bool Interact(Stop stop)
        {
            if (stop == Stop.Oven || stop == Stop.Twin)
            {
                int i = stop == Stop.Oven ? 0 : 1;
                if (S.Hand == S.Capacity) return S.RunTo == stop;
                if (S.Stock[i] == 0) return false;
                int count = Math.Min(S.Stock[i], S.Capacity - S.Hand);
                S.Stock[i] -= count; S.Hand += count;
                Emit(ActionKind.Take, At(stop), S.Chef, "", count);
                return true;
            }
            if (S.Hand == 0) return false;
            if (stop == Stop.Fizz)
            {
                if (!S.Has(Plan.Fizz) || S.Drinks == S.Hand) return false;
                S.Drinks = S.Hand;
                Emit(ActionKind.Pour, At(stop), S.Chef, "Sodas!");
                return true;
            }
            var order = S.Order(stop);
            if (!order.Ready) return false;
            Deliver(stop, Math.Min(order.Remaining, S.Hand), false);
            return true;
        }

        void Deliver(Stop stop, int n, bool staff)
        {
            var order = S.Order(stop);
            int fizz = 0;
            if (staff)
            {
                S.StaffHand -= n;
                S.StaffPies = Add(S.StaffPies, n);
            }
            else
            {
                S.Served = Add(S.Served, n);
                fizz = S.Active(Boost.Soda) ? n : Math.Min(S.Drinks, n);
                S.PaidDrinks = Add(S.PaidDrinks, fizz);
                S.Drinks = Math.Max(0, S.Drinks - n);
                if (!S.Active(Boost.Infinite)) S.Hand -= n;
                S.Combos = Math.Min(S.ComboCap, S.Combos + 1);
                S.BestCombo = Math.Max(S.BestCombo, S.Combos);
                S.ComboLeft = ComboWindow;
                if (S.Challenge == Rush.Lunch) S.Score += n;
                if (S.Challenge == Rush.Drinks) S.Score += fizz;
            }
            int pay = n * (S.CoinValue + (staff ? 0 : (S.Combos - 1) * 2)) + fizz * (7 + 3 * S.Level(Plan.Fizz));
            order.Remaining -= n;
            if (stop == Stop.Picnic) pay += n * (4 + 3 * S.Level(Plan.Picnic));
            if (stop == Stop.Boat) pay += n * (8 + 5 * S.Level(Plan.Boat));
            if (order.Remaining == 0)
            {
                order.Number = Add(order.Number, 1);
                order.Cooldown = stop == Stop.Counter ? 42 : stop == Stop.Picnic ? 4 * Hz : (11 - 2 * S.Level(Plan.Boat)) * Hz;
                if (stop == Stop.Picnic && S.Challenge == Rush.Picnic || stop == Stop.Boat && S.Challenge == Rush.Regatta)
                    S.Score++;
            }
            if (S.Active(Boost.Double)) pay *= 2;
            S.Cash = Add(S.Cash, pay);
            Emit(!staff && S.Combos >= 3 ? ActionKind.Combo : ActionKind.Serve,
                 staff ? S.Porter : S.Chef, At(stop), "+" + pay, n);
            if (!staff && (S.Served == n || S.Served / 10 != (S.Served - n) / 10 || stop != Stop.Counter && order.Remaining == 0))
                saveDue = true;
        }

        void Porter()
        {
            int rank = S.Level(Plan.Porter);
            if (rank == 0) return;
            if (S.StaffDelay > 0) { S.StaffDelay--; return; }
            bool loaded = S.StaffHand > 0;
            int oven = S.Has(Plan.Twin) && S.Stock[1] >= S.Stock[0] ? 1 : 0;
            var target = At(loaded ? Stop.Counter : oven == 1 ? Stop.Twin : Stop.Oven) + new Spot(0, -1.41f);
            Spot diff = target - S.Porter;
            if (diff.Length > .2f)
            {
                S.Porter = S.Porter + diff.Unit * ((1.4f + rank * .58f) / Hz);
                return;
            }
            if (!loaded)
            {
                // Always reserve the last pie for the player.
                int n = Math.Min(rank, S.Stock[oven] - 1);
                if (n <= 0) return;
                S.Stock[oven] -= n; S.StaffHand = n;
            }
            else if (S.Orders[0].Ready)
                Deliver(Stop.Counter, Math.Min(S.Orders[0].Remaining, S.StaffHand), true);
            S.StaffDelay = 24;
        }
    }
}
