using System;
using DotyArcade.Sdk;
using static DotyArcade.Games.PizzaPier.PierState;

namespace DotyArcade.Games.PizzaPier
{
    public sealed partial class PizzaPierGame : ILocalMultiplayer
    {
        GameContext context;
        internal PierState S { get; private set; }
        internal bool Paired => context?.Players.Count == 2;
        internal bool Reduced => context?.Settings.ReducedMotion ?? true;
        internal bool Keyboard => context != null && context.Players[0].ControllerId < 0;
        internal bool ShowButtonHints => context?.ShowButtonHints == true;
        internal bool Paused { get; private set; }
        internal event Action<PierEvent> Changed;
        bool saveDue;
        int held;
        float repeat;

        public void Start(GameContext player)
        {
            context = player ?? throw new ArgumentNullException(nameof(player));
            S = new PierState(); reported.Clear();
            Paused = saveDue = false; held = 0; repeat = 0;
        }
        public void Pause() => Paused = true;
        public void Resume() { if (context != null) Paused = false; }
        public void Exit()
        {
            Paused = true; Changed = null; reported.Clear(); context = null; S = null;
        }
        public byte[] CaptureCheckpoint() => PierSave.Write(S);
        public void Restore(byte[] payload)
        {
            var copy = PierSave.Read(payload);
            S = copy;
            held = 0; repeat = 0; saveDue = false;
        }
        public static byte[] Migrate(int oldSchema, byte[] copy) => PierSave.Upgrade(oldSchema, copy);
        public static string Preview(byte[] checkpoint)
        {
            var s = PierSave.Read(checkpoint);
            if (s.Seating > 0)
            {
                int servers = s.Hired + (s.Has(Plan.Porter) ? 1 : 0);
                return $"{s.Seating} patio seats · {servers} " + (servers == 1 ? "server" : "servers");
            }
            if (s.ExpansionLevels > 0) return $"{s.ExpansionLevels}/12 expansions · {s.Served} pizzas";
            if (s.Boardwalk) return $"Carnival · {s.Served} pizzas";
            if (s.Won) return $"Lighthouse lit · {s.Medals}/4 races";
            if (s.Served == 0) return s.Lead.Hand > 0 ? $"{s.Lead.Hand} on the tray" : "First order";
            return $"{s.Served} pies · {s.Cash} coins";
        }
        public GameHud Hud => S == null ? default : new GameHud(Goal, S.Cash.ToString(), ShowButtonHints ? "A  " + Prompt : "", S.Won);
        void Checkpoint()
        {
            saveDue = false;
            if (!context.Saves.IsGuest) context.Saves.Checkpoint(CaptureCheckpoint());
        }
        void Emit(ActionKind type, Spot from, Spot to, string text = "", int count = 1, Stop destination = Stop.None)
            => Changed?.Invoke(new PierEvent(type, from, to, text, count, destination));

        internal Stop Suggest() => Suggest(S.Lead);
        internal Stop Suggest(Cook cook)
        {
            if (cook.RunTo != Stop.None) return cook.RunTo;
            if (cook.Hand == 0)
            {
                if (Paired && S.Has(Plan.Twin) && S.Stock[1] > 0 && cook == S.Mate) return Stop.Twin;
                if (S.Has(Plan.Twin) && S.Stock[1] > 0 &&
                    (S.Stock[0] == 0 || (S.Site(Stop.Twin) - cook.Position).Length + .25f < (S.Site(Stop.Oven) - cook.Position).Length))
                    return Stop.Twin;
                return Stop.Oven;
            }
            if (S.Challenge == Rush.Drinks && cook.Drinks < cook.Hand && !S.Active(Boost.Soda))
                return Stop.Fizz;
            bool campaign = S.Challenge == Rush.None;
            if (campaign)
            {
                Stop first = HarborChoice(cook, true);
                if (first != Stop.None) return first;
            }
            if (campaign && S.Won)
            {
                bool flight = S.Orders[3].Ready && (S.Orders[3].Number < BalloonGoal || cook.Position.X < 0);
                if (Paired && cook == S.Mate && S.Lead.Hand > 0) flight = false;
                if (flight && S.Has(Plan.Fizz) && cook.Drinks < cook.Hand && !S.Active(Boost.Soda)) return Stop.Fizz;
                if (S.Has(Plan.Gelato) && cook.Scoops < cook.Hand &&
                    (S.Desserts < DessertGoal || (!flight && S.Orders[2].Ready))) return Stop.Scoop;
                if (flight) return Stop.Balloon;
            }
            // Split service when both are carrying pies. Personal control always wins.
            if (Paired && campaign && cook == S.Mate && S.Lead.Hand > 0)
            {
                var partner = Suggest(S.Lead);
                if (partner != Stop.Counter && S.Orders[0].Ready) return Stop.Counter;
                if (partner != Stop.Boat && S.Orders[2].Ready) return Stop.Boat;
                if (partner != Stop.Picnic && S.Orders[1].Ready) return Stop.Picnic;
            }
            if (S.Orders[1].Ready && (S.Challenge == Rush.Picnic || (campaign && S.Orders[1].Number < TableGoal)))
                return Stop.Picnic;
            if (S.Orders[2].Ready && (S.Challenge == Rush.Regatta || (campaign && S.Orders[2].Number < BoatGoal)))
                return Stop.Boat;
            if (S.Challenge == Rush.Regatta && S.Orders[2].Cooldown < 2 * Hz) return Stop.Boat;
            if (S.Challenge == Rush.Picnic && S.Orders[1].Cooldown < 2 * Hz) return Stop.Picnic;
            if (campaign)
            {
                var offer = HarborChoice(cook, false);
                if (offer != Stop.None) return offer;
            }
            if (campaign && cook.Hand >= 3 && S.Orders[2].Ready) return Stop.Boat;
            if (campaign && cook.Hand >= 2 && S.Orders[1].Ready) return Stop.Picnic;
            return Stop.Counter;
        }
        internal string Prompt => PromptFor(S.Lead);
        internal string PromptFor(Cook cook)
        {
            switch (Suggest(cook))
            {
                case Stop.Oven: return S.Stock[0] == 0 ? "Wait at oven" : "Grab pizzas";
                case Stop.Twin: return "Use twin oven";
                case Stop.Fizz: return "Pour drinks";
                case Stop.Picnic: return "Serve picnic";
                case Stop.Boat: return "Load boat";
                case Stop.Scoop: return "Add gelato";
                case Stop.Surf: return "Serve surfers";
                case Stop.Sub: return "Load the sub";
                case Stop.Palms: return "Serve the cafe";
                case Stop.Seal: return "Feed the seal";
                case Stop.SurfDining: return "Surf patio";
                case Stop.SubDining: return "Dock patio";
                case Stop.PalmDining: return "Palm patio";
                case Stop.SealDining: return "Pool patio";
                case Stop.Balloon: return "Fill balloon";
                default: return "Serve counter";
            }
        }
        static bool Bad(float v) => float.IsNaN(v) || float.IsInfinity(v);
        static bool Bad(InputFrame input) => Bad(input.MoveX) || Bad(input.MoveY) || Bad(input.LookX) || Bad(input.LookY);
        public void Tick(InputFrame input, float seconds) => Advance(input, default, seconds);
        public void TickLocal(InputFrame first, InputFrame second, float seconds) => Advance(first, second, seconds);

        void Advance(InputFrame first, InputFrame second, float seconds)
        {
            if (Paused || context == null || Bad(seconds) || seconds < 0 || Bad(first) || (Paired && Bad(second))) return;
            seconds = Math.Min(.067f, seconds);
            // The owner chooses how to spend the shared coins and when to retry a race.
            if (S.Page != Page.Deck) { Menu(first, seconds); return; }
            if (first.Y || first.Select)
            {
                if (S.Challenge != Rush.None)
                    Emit(ActionKind.Notice, S.Lead.Position, S.Lead.Position, Races[(int)S.Challenge].Task);
                else
                {
                    S.Page = Page.Plans; S.Chosen = Recommended; S.Hint = 0; held = 0; repeat = 0;
                    context.Audio.Play(Cue.Confirm);
                    return;
                }
            }

            // A pass is resolved first, so the receiving chef can serve it on this very frame.
            if (Paired && second.Y) Pass();
            var lead = Steer(S.Lead, first);
            var mate = Paired ? Steer(S.Mate, second) : default;
            if (S.Challenge != Rush.None && S.Score >= Races[(int)S.Challenge].Target)
            {
                // An input edge can deliver between two simulation steps on a 120 Hz display.
                RaceClock(false);
                Checkpoint();
                return;
            }
            S.Remainder += (double)seconds * Hz;
            while (S.Remainder >= 1 && S.Page == Page.Deck)
            {
                S.Remainder--;
                Step(lead, mate);
            }
            if (S.Page != Page.Deck) S.Remainder = 0;
            if (saveDue) Checkpoint();
        }

        Spot Steer(Cook cook, InputFrame input)
        {
            var axis = new Spot(Math.Clamp(input.MoveX, -1, 1), Math.Clamp(input.MoveY, -1, 1));
            float magnitude = axis.Length;
            if (magnitude < .18f) axis = default;
            else
            {
                axis = axis.Unit * Math.Min(1, magnitude);
                cook.RunTo = Stop.None;
            }
            if (input.B) { cook.RunTo = Stop.None; cook.DashLeft = 0; return axis; }
            if (input.A)
            {
                Stop target = Suggest(cook);
                if (axis.Length == 0) cook.RunTo = target;
                else if ((cook.Position - S.Site(target)).Length <= 2.4f) Interact(cook, target);
            }
            if (input.X && cook.DashWait == 0)
            {
                var dir = axis.Length > 0 ? axis.Unit : (S.Site(Suggest(cook)) - cook.Position).Unit;
                cook.DashDir = dir.Length > 0 ? dir : cook.Facing;
                cook.DashLeft = DashTime; cook.DashWait = DashPeriod;
                Emit(ActionKind.Dash, cook.Position, cook.Position);
            }
            return axis;
        }

        void Step(Spot lead, Spot mate)
        {
            S.Ticks++;
            if (S.ComboLeft > 0 && --S.ComboLeft == 0) S.Combos = 0;
            for (int i = 0; i < S.Power.Length; i++) if (S.Power[i] > 0) S.Power[i]--;
            for (int i = 0; i < 2; i++)
            {
                if (i == 1 && !S.Has(Plan.Twin)) continue;
                if (S.Stock[i] >= S.Shelves(i)) continue;
                S.OvenTime[i] += (S.Active(Boost.Turbo) ? 3 : 1) * (Paired ? 2 : 1);
                if (S.OvenTime[i] >= S.BakeTime(i)) { S.Stock[i]++; S.OvenTime[i] = 0; }
            }
            for (int i = 0; i < S.Orders.Length; i++)
            {
                Ticket order = S.Orders[i];
                if (order.Cooldown <= 0 || --order.Cooldown > 0) continue;
                int size = i == 0 ? (order.Number % 4 == 1 ? 1 : order.Number % 4 == 3 ? 3 : 2)
                    : i == 1 ? 2 + S.Level(Plan.Picnic) : i == 2 ? 3 + S.Level(Plan.Boat)
                    : i == 3 ? 1 + S.Level(Plan.Balloon) : S.PartySize(HarborStop(i));
                order.Open(size);
            }
            bool leadDash = Move(S.Lead, lead);
            bool mateDash = Paired && Move(S.Mate, mate);
            PowerUps();
            MeetStation(S.Lead, lead, leadDash);
            if (Paired) MeetStation(S.Mate, mate, mateDash);
            Porter();
            StaffRoutes();
            RaceClock();
        }

        bool Move(Cook cook, Spot axis)
        {
            if (cook.DashWait > 0) cook.DashWait--;
            bool dash = cook.DashLeft > 0;
            var move = axis;
            if (dash) { cook.DashLeft--; move = cook.DashDir; }
            else if (cook.RunTo != Stop.None)
            {
                var path = S.Site(cook.RunTo) - cook.Position;
                move = path.Length > Reach(cook.RunTo, true) ? path.Unit : default;
            }
            if (move.Length > 0) cook.Facing = move.Unit;
            float speed = S.Speed;
            // Hot wheels can outrun the original dash on high-level skates.
            if (dash) speed = Math.Max(16.5f, speed * 1.25f);
            cook.Position = S.OnDeck(cook.Position + move * (speed / Hz));
            return dash;
        }

        void MeetStation(Cook cook, Spot axis, bool dash)
        {
            if (cook.RunTo != Stop.None)
            {
                var target = cook.RunTo;
                if ((S.Site(target) - cook.Position).Length <= Reach(target, true) && Interact(cook, target))
                {
                    cook.RunTo = Stop.None;
                    cook.DashLeft = 0;
                }
            }
            else if (axis.Length > 0 || dash)
            {
                if (S.Has(Plan.Gelato) && (S.Site(Stop.Scoop) - cook.Position).Length <= Reach(Stop.Scoop, false) &&
                    Interact(cook, Stop.Scoop)) return;
                for (var stop = Stop.Oven; stop <= Stop.Fizz; stop++)
                    if ((S.Site(stop) - cook.Position).Length <= Reach(stop, false) && Interact(cook, stop)) return;
                if (cook.Hand == 0) return;

                // Sky toss can reach several orders at once. The nearest open
                // table wins even if an older station comes first in the list.
                var closest = Stop.None;
                float best = Reach(Stop.Counter, false);
                for (var stop = Stop.Counter; stop <= Stop.SealDining; stop++)
                {
                    if (stop == Stop.Scoop || !S.Order(stop).Ready) continue;
                    float distance = (S.Site(stop) - cook.Position).Length;
                    if (distance > best) continue;
                    closest = stop;
                    best = distance;
                }
                if (closest != Stop.None) Interact(cook, closest);
            }
        }

        void Pass()
        {
            var from = S.Mate;
            var to = S.Lead;
            int send = Math.Min(from.Hand, S.Capacity - to.Hand);
            if (send == 0)
            {
                Emit(ActionKind.Notice, from.Position, to.Position,
                    from.Hand == 0 ? "P2 needs a pizza to pass" : "P1's tray is full");
                return;
            }
            int sodas = Math.Min(send, from.Drinks);
            to.Hand += send; from.Hand -= send;
            to.Drinks += sodas; from.Drinks -= sodas;
            int gelato = Math.Min(send, from.Scoops);
            to.Scoops += gelato; from.Scoops -= gelato;
            S.Relayed += send;
            from.RunTo = Stop.None;
            if (to.RunTo == Stop.Oven || to.RunTo == Stop.Twin) to.RunTo = Stop.None;
            Emit(ActionKind.Pass, from.Position, to.Position, "Team pass!  +8 per pizza on delivery", send);
            TeamAward("perfect-pass");
            saveDue = true;
        }

        float Reach(Stop stop, bool assisted)
        {
            if (stop >= Stop.Counter && stop != Stop.Scoop && S.Active(Boost.Toss)) return assisted ? 7.1f : 2.5f;
            return assisted ? 1.17f : 1.06f;
        }
        bool Interact(Cook cook, Stop stop)
        {
            if (stop == Stop.Oven || stop == Stop.Twin)
            {
                int i = stop == Stop.Oven ? 0 : 1;
                if (cook.Hand == S.Capacity) return cook.RunTo == stop;
                if (S.Stock[i] == 0) return false;
                int count = Math.Min(S.Stock[i], S.Capacity - cook.Hand);
                if (Paired && S.Stock[i] > 1)
                {
                    var other = cook == S.Lead ? S.Mate : S.Lead;
                    if (other.RunTo == stop) count = Math.Min(count, (S.Stock[i] + 1) / 2);
                }
                S.Stock[i] -= count; cook.Hand += count;
                Emit(ActionKind.Take, S.Site(stop), cook.Position, "", count);
                return true;
            }
            if (cook.Hand == 0) return false;
            if (stop == Stop.Scoop)
            {
                if (!S.Has(Plan.Gelato) || cook.Scoops == cook.Hand) return false;
                cook.Scoops = cook.Hand;
                Emit(ActionKind.Pour, S.Site(stop), cook.Position, "Gelato!  +" + S.ScoopValue + " per scoop");
                return true;
            }
            if (stop == Stop.Fizz)
            {
                if (!S.Has(Plan.Fizz) || cook.Drinks == cook.Hand) return false;
                cook.Drinks = cook.Hand;
                Emit(ActionKind.Pour, S.Site(stop), cook.Position, "Sodas!");
                return true;
            }
            var order = S.Order(stop);
            if (!order.Ready) return false;
            Deliver(stop, Math.Min(order.Remaining, cook.Hand), cook);
            return true;
        }

        void Deliver(Stop stop, int n, Cook cook, Server runner = null)
        {
            bool staff = cook == null;
            int relayed = cook == S.Lead ? Math.Min(n, S.Relayed) : 0;
            var order = S.Order(stop);
            int fizz = 0, scoops = 0;
            if (staff)
            {
                if (runner==null) S.StaffHand -= n;
                else runner.Hand -= n;
                // Staff can run the shop while the chef explores. Save their
                // first sale, then roughly once per full set of patio orders.
                int previous = S.StaffPies;
                S.StaffPies = Add(previous, n);
                if (previous == 0 || S.StaffPies / 24 != previous / 24) saveDue = true;
            }
            else
            {
                S.Relayed -= relayed;
                S.Served = Add(S.Served, n);
                fizz = S.Active(Boost.Soda) ? n : Math.Min(cook.Drinks, n);
                S.PaidDrinks = Add(S.PaidDrinks, fizz);
                scoops = Math.Min(n, cook.Scoops);
                S.Desserts = Add(S.Desserts, scoops);
                cook.Scoops -= scoops;
                cook.Drinks = Math.Max(0, cook.Drinks - n);
                if (!S.Active(Boost.Infinite)) cook.Hand -= n;
                S.Combos = Math.Min(S.ComboCap, S.Combos + 1);
                S.BestCombo = Math.Max(S.BestCombo, S.Combos);
                S.ComboLeft = ComboWindow;
                if (S.Challenge == Rush.Lunch) S.Score += n;
                if (S.Challenge == Rush.Drinks) S.Score += fizz;
            }
            int pay = scoops * S.ScoopValue + 8 * relayed + n * (S.CoinValue + (staff ? 0 : (S.Combos - 1) * 2)) + fizz * (7 + 3 * S.Level(Plan.Fizz));
            order.Remaining -= n;
            if (stop == Stop.Picnic) pay += n * (4 + 3 * S.Level(Plan.Picnic));
            if (stop == Stop.Boat) pay += n * (8 + 5 * S.Level(Plan.Boat));
            if (stop == Stop.Balloon) pay += n * (18 + 6 * S.Level(Plan.Balloon)) + 12 * fizz;
            if (stop >= Stop.Surf)
            {
                pay += n * S.HarborTip(stop);
                if (stop == Stop.Surf && S.Active(Boost.Turbo)) pay += 20 * n;
                if (stop == Stop.Palms) pay += 25 * fizz;
                if (stop == Stop.Seal) pay += 32 * scoops;
            }
            if (order.Remaining == 0)
            {
                order.Number = Add(order.Number, 1);
                pay += 15 * S.Level(Plan.Tips);
                order.Cooldown = stop == Stop.Counter ? 42 : stop == Stop.Picnic ? 4 * Hz :
                                 stop == Stop.Balloon ? S.AirTime : stop == Stop.Boat ? (11 - 2 * S.Level(Plan.Boat)) * Hz :
                                 S.HarborWait(stop);
                if (stop == Stop.Picnic && S.Challenge == Rush.Picnic || stop == Stop.Boat && S.Challenge == Rush.Regatta)
                    S.Score++;
            }
            if (S.Boardwalk) pay += pay * S.Level(Plan.Ferris) / 4;
            if (S.Has(Plan.Fireworks)) pay += pay * S.Level(Plan.Fireworks) / 10;
            if (!staff) RewardDelivery(cook, stop, order, scoops);
            if (S.Active(Boost.Double)) pay *= 2;
            S.Cash = Add(S.Cash, pay);
            Emit(!staff && S.Combos >= 3 ? ActionKind.Combo : ActionKind.Serve,
                 staff ? runner?.Position ?? S.Porter : cook.Position, S.Site(stop), "+" + pay, n, stop);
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
            var target = S.Site(loaded ? Stop.Counter : oven == 1 ? Stop.Twin : Stop.Oven) + new Spot(0, -1.41f);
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
                Deliver(Stop.Counter, Math.Min(S.Orders[0].Remaining, S.StaffHand), null);
            S.StaffDelay = 24;
        }
    }
}
