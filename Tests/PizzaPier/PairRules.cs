using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DotyArcade.Games.PizzaPier;
using DotyArcade.Sdk;

internal static partial class Program
{
    sealed class PairBook : IArcadePassport
    {
        public bool Accept = true;
        public readonly List<(int seat, string id)> Awards = new List<(int, string)>();
        public readonly List<(int seat, string id)> Finds = new List<(int, string)>();
        public int Reports => Awards.Count + Finds.Count;

        public bool Unlock(string id, int seatIndex = 0)
        {
            Awards.Add((seatIndex, id));
            return Accept && Awards.Count(x => x == (seatIndex, id)) == 1;
        }

        public bool Discover(string id, string label, int seatIndex = 0)
        {
            Check(label.Length > 0 && label.Length <= 48, "discovery label");
            Finds.Add((seatIndex, id));
            return Accept && Finds.Count(x => x == (seatIndex, id)) == 1;
        }
    }

    // Matching names and icons are deliberate. The SDK identifies each participant by seat.
    static GameContext TwoSeats(Seat owner, PairBook book, int pad = 17, string partner = "two") =>
        new GameContext(new PlayerSeat("one", "Pat", 3, pad), owner, owner, owner, book,
            new PlayerSeat(partner, "Pat", 3, pad + 1));

    static PizzaPierGame OpenPair(Seat owner, PairBook book, Action<PierState> arrange = null)
    {
        var game = new PizzaPierGame();
        int reports = book.Reports, writes = owner.Writes;
        game.Start(TwoSeats(owner, book));
        if (arrange != null)
        {
            var s = new PierState();
            arrange(s);
            game.Restore(PierSave.Write(s));
        }
        Check(game.Paired && reports == book.Reports && writes == owner.Writes, "pair launch side effects");
        return game;
    }

    static void PairRules()
    {
        SharedOrders();
        TeamPass();
        LargeTrayPass();
        PairHandoff();
        PairReplay();
        Console.WriteLine("PASS Shared orders, seat attribution, passes, partner changes, Guest and two-seat replay.");
    }

    static void SharedOrders()
    {
        var owner = new Seat();
        var book = new PairBook();
        var g = OpenPair(owner, book);
        g.TickLocal(A, A, Dt);
        for (int i = 0; i < 40 && g.S.Mate.RunTo != Stop.None; ++i) g.TickLocal(default, default, Dt);
        Check(g.S.Lead.Hand == 1 && g.S.Mate.Hand == 1 && g.S.Stock[0] == 0, "share the first two pies");
        Check(book.Reports == 0 && owner.Writes == 0, "pickup credited as sale");
        g.Exit();

        // Two chefs arriving at the very last slice cannot close or charge for a ticket twice.
        g = OpenPair(owner, book, s =>
        {
            s.Lead.Position = s.Mate.Position = PierState.At(Stop.Counter);
            s.Lead.Hand = s.Mate.Hand = 1;
            s.Orders[0].Remaining = 1;
            s.Challenge = Rush.Lunch; s.ChallengeLeft = 90;
        });
        g.TickLocal(A, A, Dt);
        Check(g.S.Served == 1 && g.S.Orders[0].Number == 1 && g.S.Cash == g.S.CoinValue &&
              g.S.Lead.Hand == 0 && g.S.Mate.Hand == 1, "contested last slice");
        Check(g.S.Score == 1 && g.S.ChallengeLeft == 89 && g.S.Ticks == 1, "double-counted shared race clock");
        Check(book.Awards.SequenceEqual(new[] { (0, "first-slice") }) &&
              book.Finds.SequenceEqual(new[] { (0, "penguin") }), "waiting chef received a sale");
        for (int i = 0; i < 80 && g.S.Mate.Hand > 0; ++i) g.TickLocal(default, default, Dt);
        Check(g.S.Score == 2 && g.S.Orders[0].Number == 2 && book.Awards.Contains((1, "first-slice")) &&
              book.Finds.Contains((1, "bunny")), "waiting chef missed the next guest");
        g.Exit();

        // A picnic and counter sale on the same tick. Only the nearer chef gets the pickup.
        book = new PairBook();
        g = OpenPair(owner, book, s =>
        {
            s.Rank[(int)Plan.Picnic] = 1; s.Orders[1].Open(3);
            s.Orders[0].Remaining = s.Orders[1].Remaining = 1;
            s.Lead.Position = PierState.At(Stop.Picnic);
            s.Mate.Position = PierState.At(Stop.Counter);
            s.Lead.Hand = s.Mate.Hand = 1;
            s.Served = 3;
            s.Drop = Boost.Turbo; s.DropAt = s.Mate.Position; s.DropLife = 5;
        });
        g.TickLocal(A, A, Dt);
        Check(g.S.Orders[0].Number == 1 && g.S.Orders[1].Number == 1 && g.S.Served == 5, "split service");
        Check(book.Awards.Contains((0, "picnic-party")) && !book.Awards.Contains((1, "picnic-party")) &&
              book.Finds.Contains((1, "penguin")) && !book.Finds.Contains((0, "penguin")), "split delivery credit");
        Check(g.S.Collected == 1 && g.S.Active(Boost.Turbo) && book.Finds.Contains((1, "hot-wheels")) &&
              book.Awards.Contains((1, "power-up")) && !book.Awards.Contains((0, "power-up")), "pickup credit");
        g.Exit();

        // Both contributions on one partial display frame must settle a single victory before autosave.
        book = new PairBook();
        g = OpenPair(owner, book, s =>
        {
            s.Lead.Position = s.Mate.Position = PierState.At(Stop.Counter);
            s.Lead.Hand = s.Mate.Hand = 1;
            s.Challenge = Rush.Lunch; s.ChallengeLeft = 1;
            s.Score = PizzaPierGame.Races[0].Target - 2;
            s.Served = 18;
        });
        var serve = new InputFrame { A = true, MoveX = .3f };
        int writes = owner.Writes;
        g.TickLocal(serve, serve, Dt / 2);
        Check(g.S.Page == Page.Won && g.S.Served == 20 && g.S.Medals == 1 && g.S.Orders[0].Number == 1 &&
              owner.Writes == writes + 1 && owner.Latest.SequenceEqual(g.CaptureCheckpoint()), "simultaneous race finish");
        for (int i = 0; i < 2; ++i)
            Check(book.Awards.Count(x => x == (i, "race-day")) == 1 && book.Awards.Contains((i, "first-slice")) &&
                  book.Finds.Contains((i, "penguin")), "shared ticket and race attribution");
        g.TickLocal(default, A, Dt);
        Check(g.S.Page == Page.Won, "partner dismissed owner results");
        g.Exit();
    }

    static void TeamPass()
    {
        var owner = new Seat();
        var book = new PairBook();
        var g = OpenPair(owner, book);
        int passes = 0;
        g.Changed += e => { if (e.Kind == ActionKind.Pass) passes++; };
        g.TickLocal(default, Y, Dt);
        Check(passes == 0 && owner.Writes == 0 && book.Reports == 0, "empty pass");
        var setup = new PierState();
        setup.Lead.Hand = setup.Mate.Hand = setup.Capacity;
        setup.Rank[(int)Plan.Fizz] = 1; setup.Mate.Drinks = 1;
        g.Restore(PierSave.Write(setup));
        g.TickLocal(default, Y, Dt);
        Check(g.S.Mate.Hand == setup.Capacity && g.S.Relayed == 0 && passes == 0 && owner.Writes == 0 &&
              book.Reports == 0, "full tray pass");

        setup.Lead.Hand = 1;
        setup.Mate.RunTo = Stop.Counter;
        g.Restore(PierSave.Write(setup));
        g.TickLocal(default, Y, Dt);
        Check(passes == 1 && g.S.Lead.Hand == 2 && g.S.Lead.Drinks == 1 && g.S.Mate.Hand == 1 &&
              g.S.Mate.Drinks == 0 && g.S.Mate.RunTo == Stop.None, "partial pass lost pizza or drink");
        Check(g.S.Relayed == 1 && g.S.Cash == 0 && owner.Latest.SequenceEqual(g.CaptureCheckpoint()), "pass bonus paid early");
        Check(book.Awards.Contains((0, "perfect-pass")) && book.Awards.Contains((1, "perfect-pass")), "team pass credit");
        g.Restore(owner.Latest);
        g.TickLocal(A, default, Dt);
        for (int i = 0; i < 240 && g.S.Lead.RunTo != Stop.None; ++i) g.TickLocal(default, default, Dt);
        Check(g.S.Cash == 2 * g.S.CoinValue + 10 + 8 && g.S.Relayed == 0 && g.S.PaidDrinks == 1, "pass + soda payout");

        // Cancel a pending oven trip and score on delivery, including a pass and service in one frame.
        setup = new PierState(); setup.Lead.RunTo = Stop.Oven;
        setup.Lead.Position = PierState.At(Stop.Counter);
        setup.Mate.Hand = 2;
        g.Restore(PierSave.Write(setup));
        g.TickLocal(A, Y, Dt);
        Check(g.S.Lead.RunTo == Stop.None && g.S.Served == 2 && g.S.Cash == 2 * (g.S.CoinValue + 8) &&
              g.S.Relayed == 0 && g.S.Mate.Hand == 0 && passes == 2, "pass and immediate service");
        Check(book.Awards.Count(x => x.id == "perfect-pass") == 2, "duplicate pass award in one session");

        g.TickLocal(Y, default, Dt);
        var shop = g.CaptureCheckpoint();
        long tick = g.S.Ticks;
        g.TickLocal(default, new InputFrame { MoveX = 1, A = true, Y = true }, Dt);
        Check(g.S.Page == Page.Plans && shop.SequenceEqual(g.CaptureCheckpoint()), "partner spent host coins");
        g.TickLocal(A, default, Dt);
        Check(g.S.Has(Plan.Tray) && book.Awards.Contains((0, "first-build")) &&
              !book.Awards.Contains((1, "first-build")), "building ownership");
        Check(g.S.Page == Page.Plans && g.S.Chosen == (int)Plan.Tray && g.S.Ticks == tick &&
              owner.Latest.SequenceEqual(g.CaptureCheckpoint()), "owner build did not stay in Plans");
        var bought = g.CaptureCheckpoint();
        var back = new InputFrame { B = true };
        g.TickLocal(default, back, Dt);
        g.TickLocal(default, new InputFrame { Select = true, RightBumper = true, A = true }, Dt);
        Check(bought.SequenceEqual(g.CaptureCheckpoint()), "partner changed owner plans after purchase");
        g.TickLocal(back, default, Dt);
        Check(g.S.Page == Page.Deck && !g.Paused, "owner could not leave Plans after purchase");
        g.Exit();

        // Endless pies can replenish a tray, but cannot multiply one pass into repeated bonuses.
        g = OpenPair(owner, new PairBook(), s =>
        {
            s.Power[(int)Boost.Infinite] = 300;
            s.Lead.Position = PierState.At(Stop.Counter);
            s.Mate.Hand = 2;
        });
        g.TickLocal(A, Y, Dt);
        int first = g.S.Cash;
        Check(first == 2 * (g.S.CoinValue + 8) && g.S.Lead.Hand == 2 && g.S.Relayed == 0, "infinite pass");
        g.TickLocal(A, default, Dt);
        for (int i = 0; i < 80 && g.S.Lead.RunTo != Stop.None; ++i) g.TickLocal(default, default, Dt);
        Check(g.S.Served == 3 && g.S.Cash == first + g.S.CoinValue + 2, "repeated pass bonus");
        g.Exit();
    }

    static void LargeTrayPass()
    {
        var owner = new Seat();
        var book = new PairBook();
        var g = OpenPair(owner, book, s =>
        {
            s.Rank[(int)Plan.Oven] = 6;
            s.Rank[(int)Plan.Tray] = 8;
            s.Stock[0] = 11;
            s.Mate.Position = s.Site(Stop.Oven);
        });
        g.TickLocal(default, A, Dt);
        Check(g.S.Mate.Hand == 10 && g.S.Stock[0] == 1 && g.S.CoreLevels == 6, "helper large tray pickup");
        var full = g.CaptureCheckpoint();
        g.Restore(full);
        Check(g.S.Mate.Hand == 10 && book.Reports == 0, "helper large tray restore");
        g.TickLocal(default, Y, Dt);
        Check(g.S.Mate.Hand == 0 && g.S.Lead.Hand == 10 && g.S.Relayed == 10 &&
              owner.Latest.SequenceEqual(g.CaptureCheckpoint()), "large team pass was truncated");
        g.Exit();

        var solo = OpenPier(new Seat());
        solo.Restore(owner.Latest);
        Check(solo.S.Lead.Hand == 10 && solo.S.Relayed == 10 && solo.S.Mate.Hand == 0, "large pass lost on solo resume");
        Visit(solo);
        Check(solo.S.Served == 2 && solo.S.Lead.Hand == 8 && solo.S.Relayed == 8 &&
              solo.S.Cash == 2 * (solo.S.CoinValue + 8), "large pass consumed more than one order");
        solo.Exit();
    }

    static void PairHandoff()
    {
        var owner = new Seat();
        var book = new PairBook();
        var g = new PizzaPierGame();
        g.Start(owner.Context());
        Visit(g);
        var solo = g.CaptureCheckpoint();
        g.Exit();
        var first = TwoSeats(owner, book);
        g.Start(first);
        g.Restore(solo);
        Check(g.Paired && g.S.Lead.Hand == 2 && g.S.Mate.Hand == 0 &&
              solo.SequenceEqual(g.CaptureCheckpoint()), "solo to two chefs");

        // A new controller must be attached to the same seat. Game logic must ignore its numeric ID.
        g.TickLocal(A, A, Dt);
        g.TickLocal(X, X, Dt);
        g.Pause();
        var paired = g.CaptureCheckpoint();
        g.TickLocal(Y, A, 1);
        g.TickLocal(A, Y, Dt);
        Check(g.Paused && paired.SequenceEqual(g.CaptureCheckpoint()), "paused pass or delivery");
        first.Players[1].Reassign(85);
        first.Players[0].Reassign(86);
        g.Resume();
        var replacement = new PizzaPierGame();
        var freshBook = new PairBook();
        var replacementSeat = new Seat();
        replacement.Start(TwoSeats(replacementSeat, freshBook, 102, "third"));
        replacement.Restore(paired);
        Check(freshBook.Reports == 0 && replacementSeat.Writes == 0, "credit on partner attachment");
        for (int i = 0; i < 200; i++)
        {
            g.TickLocal(default, default, Dt);
            replacement.TickLocal(default, default, Dt);
        }
        Check(g.S.Served == 2 && g.S.Mate.Hand > 0 &&
              g.CaptureCheckpoint().SequenceEqual(replacement.CaptureCheckpoint()), "reconnected input order drift");
        var before = g.CaptureCheckpoint();
        int writes = owner.Writes, reports = book.Reports;
        foreach (var value in new[] { float.NaN, float.PositiveInfinity, float.NegativeInfinity })
        {
            g.TickLocal(A, Y, value);
            g.TickLocal(A, new InputFrame { Y = true, MoveX = value }, Dt);
            g.TickLocal(new InputFrame { LookY = value }, Y, Dt);
        }
        g.TickLocal(Y, A, -1);
        void Reject(Action<PierState> change)
        {
            var bad = PierSave.Read(before);
            change(bad);
            try { g.Restore(PierSave.Write(bad)); throw new Exception("invalid helper checkpoint loaded"); }
            catch (InvalidDataException) { }
        }
        Reject(s => s.Mate.Position = new Spot(0, float.NaN));
        Reject(s => s.Mate.Hand = s.Capacity + 1);
        Reject(s => s.Mate.Drinks = s.Mate.Hand + 1);
        Reject(s => s.Mate.RunTo = Stop.Boat);
        Reject(s => s.Mate.DashLeft = PierState.DashTime + 1);
        Reject(s => s.Relayed = s.Lead.Hand + 1);
        Check(before.SequenceEqual(g.CaptureCheckpoint()) && owner.Writes == writes && book.Reports == reports,
              "invalid helper state had side effects");
        g.Exit(); g.Exit();
        g.TickLocal(A, Y, Dt);
        Check(!g.Paired && g.S == null && owner.Writes == writes && book.Reports == reports, "stale pair after exit");
        replacement.Exit();

        g.Start(owner.Context());
        g.Restore(before);
        int dormant = g.S.Mate.Hand;
        Check(!g.Paired && before.SequenceEqual(g.CaptureCheckpoint()), "two chefs to solo");
        Visit(g); Visit(g);
        Check(g.S.Mate.Hand == dormant && g.S.Served > 2, "absent helper tray changed during solo service");
        var resumed = g.CaptureCheckpoint();
        g.Exit();
        var newBook = new PairBook();
        g.Start(TwoSeats(owner, newBook, 210, "fourth"));
        g.Restore(resumed);
        Check(newBook.Reports == 0 && g.S.Mate.Hand == dormant, "partner change fabricated an award or lost the tray");
        g.TickLocal(default, Y, Dt);
        Check(newBook.Awards.Contains((1, "perfect-pass")) && book.Reports == reports, "award leaked to previous partner");
        g.Exit();
    }

    static void PairReplay()
    {
        var owner = new Seat();
        var unavailable = new Seat();
        var guest = new Seat { IsGuest = true, ReducedMotion = true };
        var accepted = new PairBook();
        var refused = new PairBook { Accept = false };
        void Setup(PierState s) { s.Cash = 1000000; }
        var a = OpenPair(owner, accepted, Setup);
        var b = OpenPair(unavailable, refused, Setup);
        var c = OpenPair(guest, new PairBook { Accept = false }, Setup);
        var random = new Random(459591);
        InputFrame Input(int rate) => new InputFrame {
            A = random.Next(18) == 0, X = random.Next(55) == 0, Y = random.Next(rate) == 0,
            MoveX = random.Next(8) == 0 ? random.Next(-1, 2) : 0,
            MoveY = random.Next(8) == 0 ? random.Next(-1, 2) : 0
        };
        int passes = 0;
        a.Changed += e => { if (e.Kind == ActionKind.Pass) passes++; };
        for (int i = 0; i < 16000; ++i)
        {
            var lead = Input(250); var mate = Input(16);
            if (a.S.Page == Page.Plans)
            {
                if (random.Next(6) == 0) lead.A = true;
                if (random.Next(3) == 0) lead.MoveX = 1;
                if (random.Next(3) == 0) lead.MoveY = -1;
                if (random.Next(10) == 0) lead.Y = true;
            }
            float dt = random.Next(7) switch {
                0 => 0, 1 => Dt, 2 => Dt / 2, 3 => .067f, _ => (float)random.NextDouble() * .07f
            };
            a.TickLocal(lead, mate, dt);
            b.TickLocal(lead, mate, dt);
            c.TickLocal(lead, mate, dt);
            var bytes = a.CaptureCheckpoint();
            var decoded = PierSave.Read(bytes);
            Check(decoded.Relayed <= decoded.Lead.Hand && bytes.SequenceEqual(b.CaptureCheckpoint()) &&
                  bytes.SequenceEqual(c.CaptureCheckpoint()), "passport refusal or Guest changed co-op frame " + i);
            if (i % 113 == 0 && a.S.Page == Page.Deck) b.Restore(bytes);
        }
        Check(passes > 0 && a.S.Served > 0 && a.S.Rank.Sum() > 0 && accepted.Reports > 0 &&
              refused.Reports > 0 && guest.Writes == 0 && owner.Writes > 0 && unavailable.Writes == owner.Writes,
              "co-op replay coverage");
        a.Exit(); b.Exit(); c.Exit();
    }
}
