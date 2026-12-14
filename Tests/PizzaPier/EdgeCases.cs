using System;
using System.IO;
using System.Linq;
using DotyArcade.Games.PizzaPier;
using DotyArcade.Sdk;

internal static partial class Program
{
    // Fixtures use the module's real codec. Movement, collection, upgrades and races go through InputFrame.
    static PizzaPierGame OpenPier(Seat seat, Action<PierState> arrange = null)
    {
        var game = new PizzaPierGame();
        game.Start(seat.Context());
        if (arrange != null)
        {
            var setup = new PierState();
            arrange(setup);
            game.Restore(PierSave.Write(setup));
        }
        return game;
    }

    static void EdgeCases()
    {
        RestoreChecks();
        ReplayChecks();
        PowerChecks();
        BuildChecks();
        MenuButtonChecks();
        RaceChecks();
        MixedInputChecks();
        Console.WriteLine("PASS Corruption, input, replay, Guest, all pickups, upgrade limits, four races and cleanup.");
    }

    static void RestoreChecks()
    {
        var seat = new Seat();
        var g = OpenPier(seat);
        Visit(g); Visit(g);
        var before = g.CaptureCheckpoint();
        int writes = seat.Writes;
        var preview = PizzaPierGame.Preview(before);
        Check(preview.Length > 0 && preview.Length <= 48 && !preview.Contains('\n') && !preview.Contains('\r'),
              "short one-line progress preview");
        void Reject(byte[] payload)
        {
            try { g.Restore(payload); throw new Exception("invalid checkpoint accepted"); }
            catch (InvalidDataException) { }
            Check(seat.Writes == writes && before.SequenceEqual(g.CaptureCheckpoint()), "bad save changed progress");
        }
        Reject(null);
        Reject(new byte[384 * 1024 + 1]);
        Reject(before.Append((byte)0).ToArray());
        for (int i = 0; i < before.Length; ++i)
        {
            Reject(before.Take(i).ToArray());
            var altered = (byte[])before.Clone();
            altered[i] ^= 1;
            Reject(altered);
        }
        // These have valid checksums. They must still fail semantic validation.
        void BadField(Action<PierState> change)
        {
            var invalid = PierSave.Read(before);
            change(invalid);
            Reject(PierSave.Write(invalid));
        }
        BadField(s => s.Cash = -1);
        BadField(s => s.Lead.Position = new Spot(float.NaN, 0));
        BadField(s => s.Porter = new Spot(0, PierState.EdgeZ + 1));
        BadField(s => s.Remainder = double.PositiveInfinity);
        foreach (var plan in new[] { Plan.Oven, Plan.Twin, Plan.Tray, Plan.Wheels })
            BadField(s => s.Rank[(int)plan] = PizzaPierGame.Plans[(int)plan].Costs.Length + 1);
        BadField(s => { s.Rank[(int)Plan.Oven] = 6; s.Stock[0] = 12; });
        BadField(s => { s.Rank[(int)Plan.Tray] = 8; s.Lead.Hand = 11; });
        BadField(s => s.Lead.Hand = s.Capacity + 1);
        BadField(s => s.Orders[0].Remaining = 1 + s.Orders[0].Size);
        BadField(s => s.Power[0] = 999999);
        BadField(s => s.Seed = 0);
        BadField(s => s.Page = (Page)99);
        BadField(s => s.Chosen = PizzaPierGame.Choices);
        BadField(s => s.Lead.Scoops = 1);
        BadField(s => s.Mate.Scoops = 1);
        BadField(s => s.Desserts = 1);
        BadField(s => s.Rank[(int)Plan.Ferris] = 1);
        BadField(s => s.Rank[(int)Plan.Prize] = 1);
        BadField(s => s.Page = Page.Parade);
        BadField(s => s.Orders[3].Open(2));
        BadField(s => s.Challenge = Rush.Drinks);
        BadField(s => s.Page = Page.Festival);
        BadField(s => s.Lead.RunTo = Stop.Counter);
        BadField(s => { s.Lead.RunTo = Stop.Oven; s.Lead.Hand = s.Capacity; });
        BadField(s =>
        {
            s.Rank[(int)Plan.Fizz] = 1;
            s.Lead.RunTo = Stop.Fizz;
            s.Lead.Hand = s.Lead.Drinks = 1;
        });
        g.Exit();
    }

    static void ReplayChecks()
    {
        var seat = new Seat();
        var g = OpenPier(seat);
        Visit(g); Tap(g, A); Tap(g, X);
        var paused = g.CaptureCheckpoint();
        Check(g.S.Lead.RunTo == Stop.Counter && g.S.Lead.DashLeft > 0, "interrupted during dash");
        g.Pause();
        Tap(g, Y); Tap(g, X); Wait(g, 400);
        Check(g.Paused && paused.SequenceEqual(g.CaptureCheckpoint()), "paused progress");
        g.Resume();
        foreach (var bad in new[] { float.NaN, float.NegativeInfinity, float.PositiveInfinity })
        {
            g.Tick(A, bad);
            g.Tick(new InputFrame { Y = true, MoveX = bad }, Dt);
            g.Tick(new InputFrame { A = true, MoveY = bad }, Dt);
            g.Tick(new InputFrame { X = true, LookX = bad }, Dt);
            g.Tick(new InputFrame { A = true, LookY = bad }, Dt);
        }
        g.Tick(X, -1);
        Check(paused.SequenceEqual(g.CaptureCheckpoint()), "invalid frames changed game");

        var guest = new Seat { IsGuest = true, ReducedMotion = true };
        var other = OpenPier(guest);
        other.Restore(paused);
        Array.Clear(paused, 0, paused.Length);
        Check(seat.Writes == 0 && guest.Writes == 0 && other.CaptureCheckpoint().SequenceEqual(g.CaptureCheckpoint()),
              "default write, restore write or aliased save");
        for (int i = 0; i < 1800; i++)
        {
            var move = i % 61 == 0 ? A : i % 173 == 0 ? X : default;
            if (i % 91 == 33) move = new InputFrame { MoveX = float.MaxValue, MoveY = -float.MaxValue };
            float dt = i % 3 == 0 ? 1f / 120 : 1f / 30;
            g.Tick(move, dt);
            other.Tick(move, dt);
            if (i % 41 == 0)
            {
                var now = other.CaptureCheckpoint();
                Check(now.SequenceEqual(g.CaptureCheckpoint()), "replay diverged at frame " + i);
                other.Restore(now);
            }
        }
        Check(seat.Writes > 0 && guest.Writes == 0 && g.S.Served > 2 && g.S.Collected > 0, "Guest replay");
        Check(g.CaptureCheckpoint().SequenceEqual(other.CaptureCheckpoint()), "replay finish");
        int prior = seat.Writes;
        g.Exit(); g.Exit(); g.Resume(); Tap(g, A);
        Check(g.S == null && g.Paused && prior == seat.Writes, "exit cleanup");
        g.Start(guest.Context()); Visit(g); Visit(g); Select(g, (int)Plan.Tray);
        Check(g.S.Level(Plan.Tray) == 1 && guest.Writes == 0 && prior == seat.Writes, "reused instance leaked a seat");
        ClosePlans(g);
        g.Exit(); other.Exit();

        var unavailable = new Seat { Accept = false };
        var local = OpenPier(unavailable);
        Visit(local); Visit(local);
        Check(unavailable.Writes > 0 && unavailable.Latest == null && local.S.Cash > 0, "failed write lost play");
        unavailable.Accept = true;
        Select(local, (int)Plan.Tray);
        Check(unavailable.Latest != null && PierSave.Read(unavailable.Latest).Served == local.S.Served &&
              unavailable.Latest.SequenceEqual(local.CaptureCheckpoint()), "save recovery");
        ClosePlans(local);
        local.Exit();
    }

    static void PowerChecks()
    {
        var g = OpenPier(new Seat());
        var kinds = new System.Collections.Generic.HashSet<Boost>();
        // The chef can be standing right on the next spawn. Observe collection before it vanishes.
        g.Changed += e => { if (e.Kind == ActionKind.Boost) kinds.Add((Boost)e.Count); };
        Visit(g); Visit(g);
        for (int round = 1; round <= (int)Boost.None; round++)
        {
            int timeout = 60 * PierState.Hz;
            while (g.S.Drop == Boost.None && g.S.Collected < round && timeout-- > 0) g.Tick(default, Dt);
            Check(timeout > 0, "missing pickup");
            for (int i = 0; i < 240 && g.S.Drop != Boost.None; ++i)
            {
                var dir = (g.S.DropAt - g.S.Lead.Position).Unit;
                g.Tick(new InputFrame { MoveX = dir.X, MoveY = dir.Z }, Dt);
            }
            Check(g.S.Collected == round && g.S.Drop == Boost.None && kinds.Count == round, "collect distinct pickups");
        }
        g.Exit();

        // Each delivery starts at the same distance, with identical stock and no active streak.
        PizzaPierGame Delivery(Boost boost)
        {
            var game = OpenPier(new Seat(), s =>
            {
                s.Served = 2; s.Lead.Hand = 2; s.Lead.Position = new Spot(-2, 0);
                s.DropAt = s.Lead.Position; s.Drop = boost; s.DropLife = 10;
                if (boost == Boost.None) { s.DropLife = 0; s.NextDrop = 600; }
            });
            Wait(game, 1);
            if (boost != Boost.None)
            {
                Check(game.S.Collected == 1 && game.S.Drop == Boost.None, "pickup counted once");
                game.Restore(game.CaptureCheckpoint());
            }
            Visit(game);
            return game;
        }
        var basic = Delivery(Boost.None);
        foreach (var kind in kinds)
        {
            var bonus = Delivery(kind);
            switch (kind)
            {
                case Boost.Turbo: Check(bonus.S.Ticks < basic.S.Ticks, "speed boost"); break;
                case Boost.Double: Check(bonus.S.Cash == 2 * basic.S.Cash, "double payout"); break;
                case Boost.Infinite: Check(bonus.S.Lead.Hand == 2 && bonus.S.Served == 4, "unlimited stack"); break;
                case Boost.Soda: Check(bonus.S.Cash > basic.S.Cash && bonus.S.PaidDrinks == 2, "soda tips"); break;
                case Boost.Toss: Check(bonus.S.Lead.Position.X < 0 && bonus.S.Served == 4, "long-distance throw"); break;
                case Boost.Gold: Check(bonus.S.Cash > basic.S.Cash, "treasure"); break;
            }
            if (kind != Boost.Gold)
            {
                Check(bonus.S.Active(kind), "active boost after restore");
                Wait(bonus, bonus.S.Power[(int)kind]);
                Check(!bonus.S.Active(kind), "boost expiration");
            }
            bonus.Exit();
        }
        basic.Exit();
        var missed = OpenPier(new Seat());
        Visit(missed); Visit(missed); Wait(missed, 1);
        Wait(missed, missed.S.DropLife);
        Check(missed.S.Drop == Boost.None && missed.S.Collected == 0 && missed.S.NextDrop > 0, "missed pickup");
        missed.Exit();
    }

    static void BuildChecks()
    {
        var seat = new Seat();
        var g = OpenPier(seat);
        void Denied(int id)
        {
            int cash = g.S.Cash, writes = seat.Writes;
            var ranks = (int[])g.S.Rank.Clone();
            Select(g, id);
            Check(g.S.Page == Page.Plans && g.S.Cash == cash && g.S.Rank.SequenceEqual(ranks) &&
                  seat.Writes == writes && g.S.Challenge == Rush.None, "purchase should be unavailable " + id);
            long tick = g.S.Ticks;
            g.Restore(g.CaptureCheckpoint());
            Wait(g, 75);
            Check(g.S.Ticks == tick && g.S.Chosen == id, "shop clock or cursor changed");
            ClosePlans(g);
        }
        Denied((int)Plan.Tray);
        g.Exit();
        g = OpenPier(seat, s => s.Cash = PierState.Ceiling);
        Denied((int)Plan.Light);
        for (int i = (int)Plan.SurfDining; i <= (int)Plan.Fireworks; ++i) Denied(i);
        for (int i = 1; i < PizzaPierGame.Races.Length; i++) Denied(PizzaPierGame.Plans.Length + i);
        for (int i = 0; i < (int)Plan.Light; i++)
        {
            var plan = (Plan)i;
            bool oven = plan == Plan.Oven || plan == Plan.Twin;
            int cap = oven ? 6 : (plan == Plan.Tray || plan == Plan.Wheels) ? 8 : 3;
            Check(PizzaPierGame.Plans[i].Costs.Length == cap, "missing upgrades for " + plan);
            int rank = 0;
            long tick = g.S.Ticks;
            foreach (int cost in PizzaPierGame.Plans[i].Costs)
            {
                int cash = g.S.Cash, writes = seat.Writes;
                float speed = g.S.Speed;
                int bake = oven ? g.S.BakeTime(i) : 0;
                if (rank == 0) Select(g, i);
                else Tap(g, A);
                Check(g.S.Rank[i] == ++rank && g.S.Cash == cash - cost, "incorrect price/rank " + i);
                Check(g.S.CoreLevels == i * 3 + Math.Min(rank, 3), "extra tiers counted toward full-pier");
                if (oven)
                    Check(g.S.Shelves(i) == 2 + rank + Math.Max(0, rank - 3) &&
                          g.S.BakeTime(i) > 0 && g.S.BakeTime(i) < bake, "oven capacity or speed " + plan);
                if (plan == Plan.Tray) Check(g.S.Capacity == 2 + rank, "tray capacity at level " + rank);
                if (plan == Plan.Wheels) Check(g.S.Speed > speed, "skate speed at level " + rank);
                Check(g.S.Page == Page.Plans && g.S.Chosen == i && g.S.Ticks == tick &&
                      seat.Writes == writes + 1 && seat.Latest.SequenceEqual(g.CaptureCheckpoint()),
                      "consecutive builds lost focus, ran the simulation or failed to save " + i);
            }
            Denied(i);
        }
        Denied((int)Plan.Light);
        Wait(g, 20 * PierState.Hz);
        Check(g.S.StaffPies > 0 && g.S.Served == 0 && g.S.Stock.All(n => n >= 1), "Pip's reserved pie and own sales");
        int light = (int)Plan.Light;
        for (int i = 0; i < 1000 && g.Requirement(light) != ""; ++i) Visit(g);
        Check(g.Requirement(light) == "", "lighthouse still locked with all other tiers");
        for (int level = 1; level <= PizzaPierGame.Plans[light].Costs.Length; ++level)
        {
            Select(g, light);
            Check(g.S.Level(Plan.Light) == level && g.Hud.Completed, "lighthouse tier " + level);
        }
        Denied(light);
        g.Exit();
    }

    static void MenuButtonChecks()
    {
        var seat = new Seat();
        var context = seat.Context();
        var g = new PizzaPierGame();
        g.Start(context);
        g.Restore(PierSave.Write(new PierState { Cash = 24 }));
        var initial = g.Hud;
        Check(g.ShowButtonHints && initial.Prompt.Length > 0, "missing first delivery hint");
        context.ShowButtonHints = false;
        Check(!g.ShowButtonHints && g.Hud.Prompt == "" && g.Hud.Objective == initial.Objective &&
              g.Hud.Counter == initial.Counter, "hidden controls changed game information");
        var view = new InputFrame { Select = true };
        var back = new InputFrame { B = true };
        g.Tick(back, Dt);
        Check(!g.Paused && g.S.Page == Page.Deck && g.S.Ticks == 1, "B stopped play on the pier");
        foreach (var close in new[] { back, view, Y, new InputFrame { B = true, A = true },
                                      new InputFrame { Select = true, A = true } })
        {
            g.Tick(view, Dt);
            Check(g.S.Page == Page.Plans && g.S.Chosen == (int)Plan.Tray, "View did not open plans");
            g.Tick(close, Dt);
            Check(g.S.Page == Page.Deck && g.S.Cash == 24 && !g.S.Has(Plan.Tray) && seat.Writes == 0,
                  "closing plans bought the highlighted tray");
        }
        g.Tick(Y, Dt);
        var left = new InputFrame { LeftBumper = true };
        var right = new InputFrame { RightBumper = true };
        g.Tick(new InputFrame { MoveY = -1 }, Dt);
        int row = g.S.Chosen % 4;
        g.Tick(left, Dt);
        Check(g.S.Chosen == row, "LB changed the plan row");
        g.Tick(left, Dt);
        Check(g.S.Chosen == PizzaPierGame.Plans.Length + row, "LB did not wrap to races");
        g.Tick(right, Dt);
        Check(g.S.Chosen == row, "RB did not wrap to the kitchen");
        g.Tick(new InputFrame { LeftBumper = true, RightBumper = true }, Dt);
        Check(g.S.Chosen == row, "opposing bumpers moved the plan cursor");
        Check(PizzaPierGame.Tabs.Length == 9 && PizzaPierGame.Plans.Length == 32 &&
              PizzaPierGame.Races.Length == 4 && PizzaPierGame.Choices == PizzaPierGame.Tabs.Length * 4,
              "expected eight building sections and four races");
        for (int tab = 1; tab < PizzaPierGame.Tabs.Length; ++tab)
        {
            g.Tick(right, Dt);
            Check(g.S.Chosen == 4 * tab + row, "RB skipped a section or changed row");
        }
        for (int tab = PizzaPierGame.Tabs.Length - 2; tab >= 0; --tab)
        {
            g.Tick(left, Dt);
            Check(g.S.Chosen == 4 * tab + row, "LB skipped a section or changed row");
        }
        g.Tick(new InputFrame { MoveY = 1 }, Dt);
        g.Tick(new InputFrame { RightBumper = true, A = true, MoveX = 1 }, Dt);
        g.Tick(new InputFrame { MoveX = 1 }, Dt);
        Check(g.S.Page == Page.Plans && g.S.Chosen == (int)Plan.Tray && seat.Writes == 0,
              "bumper moved twice or bought a plan");
        g.Tick(A, Dt);
        Check(g.S.Has(Plan.Tray) && g.S.Cash == 0 && g.S.Page == Page.Plans && g.S.Chosen == (int)Plan.Tray,
              "build with Y and A after cancelling");
        var purchase = g.CaptureCheckpoint();
        Wait(g, 120);
        g.Pause();
        g.Tick(back, Dt);
        g.Tick(A, Dt);
        g.Resume();
        Check(!g.Paused && purchase.SequenceEqual(g.CaptureCheckpoint()), "post-purchase pause changed plans");
        g.Restore(purchase);
        context.ShowButtonHints = true;
        Check(g.ShowButtonHints && seat.Writes == 1 && seat.Latest.SequenceEqual(purchase) &&
              purchase.SequenceEqual(g.CaptureCheckpoint()), "changing button hints altered the save");
        ClosePlans(g);
        Check(g.Hud.Prompt.Length > 0, "restored button hints missing on deck");
        g.Exit();

        g = OpenPier(seat, s => { s.Challenge = Rush.Lunch; s.ChallengeLeft = 2; });
        string notice = null;
        g.Changed += evt => { if (evt.Kind == ActionKind.Notice) notice = evt.Label; };
        g.Tick(view, Dt);
        Check(g.S.Page == Page.Deck && g.S.ChallengeLeft == 1 && notice == PizzaPierGame.Races[0].Task,
              "View should show the goal while the race clock runs");
        g.Tick(back, Dt);
        Check(g.S.Page == Page.Missed, "B stopped the race clock");
        var missed = g.CaptureCheckpoint();
        foreach (var close in new[] { back, new InputFrame { B = true, A = true } })
        {
            g.Restore(missed);
            g.Tick(close, Dt);
            Check(g.S.Page == Page.Deck && g.S.Challenge == Rush.None && seat.Latest.SequenceEqual(g.CaptureCheckpoint()),
                  "B should leave a missed race without retrying");
        }
        g.Exit();
    }

    static void RaceChecks()
    {
        var seat = new Seat();
        var g = OpenPier(seat, s => s.Cash = 100000);
        foreach (var p in new[] { Plan.Fizz, Plan.Picnic, Plan.Boat, Plan.Oven, Plan.Tray, Plan.Wheels })
            Select(g, (int)p);
        for (int i = 0; i < PizzaPierGame.Races.Length; ++i)
        {
            var race = PizzaPierGame.Races[i];
            Select(g, PizzaPierGame.Plans.Length + i);
            Check(g.S.Challenge == (Rush)i && g.S.Page == Page.Deck, "start " + race.Name);
            int remaining = g.S.ChallengeLeft;
            Tap(g, Y);
            Check(g.S.ChallengeLeft < remaining && g.S.Page == Page.Deck, "clock exploit");
            for (int visit = 0; visit < 200 && g.S.Page == Page.Deck; ++visit)
            {
                Visit(g);
                g.Restore(g.CaptureCheckpoint());
            }
            Check(g.S.Page == Page.Won && g.S.Score >= race.Target && g.S.Prize == race.Reward &&
                  g.S.BestTime[i] > 0 && g.S.Medals == i + 1, "finish " + race.Name);
            int paid = g.S.Cash;
            g.Restore(seat.Latest);
            Tap(g, A);
            Check(g.S.Page == Page.Deck && g.S.Challenge == Rush.None && g.S.Cash == paid, "duplicate prize");
        }
        g.Exit();

        // A manual handoff at 120 Hz can finish a race between two simulation steps.
        // Crossing the 20-pie threshold simultaneously should publish one valid winning save.
        var last = OpenPier(seat, s =>
        {
            s.Challenge = Rush.Lunch;
            s.ChallengeLeft = 1;
            s.Score = PizzaPierGame.Races[0].Target - 2;
            s.Served = 18; s.Lead.Hand = 2; s.Lead.Position = PierState.At(Stop.Counter);
        });
        int writes = seat.Writes;
        last.Tick(new InputFrame { A = true, MoveX = .3f }, 1f / 120);
        Check(last.S.Page == Page.Won && seat.Writes == writes + 1 &&
              seat.Latest.SequenceEqual(last.CaptureCheckpoint()), "fractional frame lost race completion");
        last.Restore(seat.Latest);
        Check(last.S.Page == Page.Won && last.S.Served == 20, "restore fractional win");
        int coins = last.S.Cash;
        last.Tick(new InputFrame { B = true }, Dt);
        Check(last.S.Page == Page.Deck && last.S.Cash == coins && last.S.Challenge == Rush.None,
              "B did not dismiss the win with its original prize");
        last.Exit();
    }

    // Exercise simultaneous buttons, missed frames and interruptions beyond the scripted routes.
    static void MixedInputChecks()
    {
        var rng = new Random(8755443);
        var seat = new Seat();
        var g = OpenPier(seat, s => s.Cash = 1000000);
        for (int i = 0; i < 32000; ++i)
        {
            var input = new InputFrame {
                A = rng.Next(18) == 0, X = rng.Next(55) == 0, Y = rng.Next(250) == 0,
                MoveX = rng.Next(8) == 0 ? rng.Next(-1, 2) : 0, MoveY = rng.Next(8) == 0 ? rng.Next(-1, 2) : 0
            };
            if (g.S.Page == Page.Plans)
            {
                if (rng.Next(6) == 0) input.A = true;
                if (rng.Next(3) == 0) input.MoveX = 1;
                if (rng.Next(3) == 0) input.MoveY = -1;
                if (rng.Next(10) == 0) input.Y = true;
            }
            float dt = rng.Next(9) switch {
                0 => 0, 1 => .0667f, 2 => Dt, 3 => Dt / 2, 4 => Dt * 2, 5 => .0001f,
                _ => (float)rng.NextDouble() * .07f
            };
            if (i % 300 == 0) g.Pause();
            if (i % 300 == 30) g.Resume();
            g.Tick(input, dt);
            if (i % 53 != 0) continue;
            byte[] bytes = g.CaptureCheckpoint();
            g.Restore(bytes);
            Check(bytes.SequenceEqual(g.CaptureCheckpoint()), "mixed-input checkpoint " + i);
        }
        Check(seat.Writes > 0 && g.S.Served > 0 && g.S.Rank.Sum() > 0, "mixed inputs made no progress");
        g.Exit();
    }
}
