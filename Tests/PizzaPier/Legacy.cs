using System;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using DotyArcade;
using DotyArcade.Games.PizzaPier;
using DotyArcade.Saves;

internal static partial class Program
{
    // PPR1 is from the solo game. PPR2 comes from cbbbba1 (Pizza Pier 1.1.0).
    // Both sets were captured after controller input using the original writers.
    static byte[] LegacyFixture(int version, string stage) =>
        File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fixtures", $"ppr{version}-{stage}.bin"));

    static byte[] UpgradeFixture(int version, byte[] original)
    {
        var def = Catalog.Games[PierIndex];
        var saved = original.ToArray();
        var next = def.Migrate(version, original);
        Check(original.SequenceEqual(saved) && def.Migrate(version, saved).SequenceEqual(next), "impure schema upgrade");
        Check(def.Schema == 3 && next.Length == 668 && BinaryPrimitives.ReadUInt32LittleEndian(next) == 0x33525050,
              "expected PPR3");

        // The cursor at byte 112 moves only if it selects a race. All other legacy fields
        // must match byte for byte across the two gaps for extra ranks and order tickets.
        int stock = version == 1 ? 172 : 188;
        int seed = version == 1 ? 236 : 268;
        int chosen = BinaryPrimitives.ReadInt32LittleEndian(original.AsSpan(112));
        int firstRace = version == 1 ? 12 : 16;
        const int plans = 32, tickets = 12;
        const int newStock = 124 + plans * 4, newSeed = newStock + 16 + tickets * 16;
        if (chosen >= firstRace) chosen += plans - firstRace;
        Check(original.AsSpan(4,108).SequenceEqual(next.AsSpan(4,108)) &&
              original.AsSpan(116,stock-116).SequenceEqual(next.AsSpan(116,stock-116)) &&
              original.AsSpan(stock,seed-stock).SequenceEqual(next.AsSpan(newStock,seed-stock)) &&
              original.AsSpan(seed,original.Length-seed-4).SequenceEqual(next.AsSpan(newSeed,original.Length-seed-4)),
              "legacy kitchen data changed");
        var s = PierSave.Read(next);
        Check(s.Chosen == chosen && s.Rank.Length == plans && s.Rank.Skip(firstRace).All(level => level == 0) &&
              s.Orders.Length == tickets && s.Orders.Skip(version == 1 ? 3 : 4).All(o =>
                  o.Remaining == 0 && o.Size == 0 && o.Cooldown == 0 && o.Number == 0),
              "wrong cursor or new locations granted by migration");
        Check(s.Runners.Length == 4 && s.Runners.All(r =>
                  r.Position.X == 0 && r.Position.Z == 0 && r.Hand == 0 && r.Delay == 0),
              "migration started a new runner delivery");
        return next;
    }

    static PizzaPierGame RestoreLegacy(byte[] next, string stage, out PairBook book)
    {
        var owner = new Seat();
        book = new PairBook();
        var game = OpenPair(owner, book);
        int events = 0;
        game.Changed += _ => events++;
        game.Restore(next);
        Check(events == 0 && book.Reports == 0 && owner.Writes == 0 && game.CaptureCheckpoint().SequenceEqual(next),
              "legacy restore side effects or lost data " + stage);
        return game;
    }

    static void LegacyChecks()
    {
        var single = LegacyFixture(1, "route");
        var next = UpgradeFixture(1, single);
        var trip = RestoreLegacy(next, "PPR1 route", out _);
        var sample = trip.S;
        Check(sample.Served == 33 && sample.Cash == 19 && sample.Ticks == 2326 && sample.Collected == 2 &&
              sample.Lead.DashLeft == 9 && sample.Lead.RunTo == Stop.Oven && sample.Mate.Hand == 0 &&
              sample.Relayed == 0 && Catalog.Games[PierIndex].Preview(next) == "33 pies · 19 coins",
              "v1 route or economy was lost");
        trip.Exit();
        LegacyJournal(1, single, next);
        foreach (var stage in new[] { "festival", "menu", "race", "miss", "win" })
        {
            var updated = UpgradeFixture(1, LegacyFixture(1, stage));
            var session = RestoreLegacy(updated, "PPR1 " + stage, out var book);
            var s = session.S;
            Check(!s.Boardwalk && s.Won && s.Served >= PizzaPierGame.LightGoal && s.Mate.Hand == 0,
                  "legacy state changed on restore " + stage);
            switch (stage)
            {
                case "festival":
                    Check(s.Page == Page.Festival, "festival lost");
                    Tap(session, A);
                    Check(s.Page == Page.Deck && session.Recommended == (int)Plan.Gelato, "boardwalk locked");
                    break;
                case "menu":
                    Check(s.Page == Page.Plans, "menu lost");
                    Tap(session, A);
                    Check(s.Page == Page.Deck && s.Challenge == Rush.Lunch && s.Score == 0, "wrong menu selection");
                    break;
                case "race":
                    Check(s.Page == Page.Deck && s.Challenge == Rush.Lunch && s.ChallengeLeft == 2697 && s.Score == 1,
                          "legacy clock or score");
                    session.TickLocal(default, default, Dt);
                    Check(s.ChallengeLeft == 2696, "shared clock ran twice");
                    break;
                case "miss":
                    Check(s.Page == Page.Missed && s.Prize == 0, "failed race lost");
                    Tap(session, A);
                    Check(s.Challenge == Rush.Lunch && s.Score == 0 && s.ChallengeLeft > 0, "legacy retry");
                    break;
                case "win":
                    int paid = s.Cash;
                    Check(s.Page == Page.Won && s.Medals == 1 && s.Prize == 180, "prize lost");
                    Tap(session, A);
                    Check(s.Page == Page.Deck && s.Challenge == Rush.None && s.Cash == paid && book.Reports == 0,
                          "paid twice or unlocked on restore");
                    break;
            }
            session.Exit();
        }
        LegacyBoardwalk();
        LegacyLimits();
        Console.WriteLine("PASS Six PPR1 and six PPR2 saves to PPR3, race rows, upgrade caps, idle runners, relay and rollback.");
    }

    static void LegacyBoardwalk()
    {
        foreach (var stage in new[] { "route", "relay", "parade", "complete", "menu", "race" })
        {
            var original = LegacyFixture(2, stage);
            var next = UpgradeFixture(2, original);
            var game = RestoreLegacy(next, "PPR2 " + stage, out var book);
            var s = game.S;
            switch (stage)
            {
                case "route":
                    Check(s.Lead.DashLeft == 9 && s.Lead.RunTo == Stop.Oven && s.Drop == Boost.Turbo, "PPR2 dash lost");
                    Wait(game, 160);
                    Check(s.Lead.Hand > 0 && s.Active(Boost.Turbo) && s.Cash == 24, "PPR2 trip did not finish");
                    break;
                case "relay":
                    Check(s.Relayed == 1 && s.Lead.Hand == 2 && s.Mate.Hand == 2 &&
                          s.Lead.RunTo == Stop.Counter && s.Mate.RunTo == Stop.Counter, "PPR2 pass lost");
                    for (int i = 0; i < 240 && s.Served == 0; ++i) game.TickLocal(default, default, Dt);
                    Check(s.Cash == 32 && s.Relayed == 0 && s.Served == 2, "PPR2 pass was not paid once");
                    LegacyJournal(2, original, next);
                    break;
                case "parade":
                    Check(s.Page == Page.Parade && s.Boardwalk && s.Medals == 4, "PPR2 carnival lost");
                    Tap(game, A);
                    Check(s.Cash == 72 && book.Reports == 0, "PPR2 celebration paid twice");
                    break;
                case "complete":
                    Check(s.Page == Page.Deck && s.Rank.Sum() == 48 && s.Medals == 4 && s.Boardwalk &&
                          s.Desserts == 283 && s.Orders[3].Number == 20 && s.Served == 1071, "PPR2 progress lost");
                    break;
                case "menu":
                    Check(s.Page == Page.Plans && s.Chosen == PizzaPierGame.Plans.Length + 3, "PPR2 Regatta cursor lost");
                    Tap(game, A);
                    Check(s.Page == Page.Deck && s.Challenge == Rush.Regatta && s.Cash == 178, "wrong Regatta action");
                    break;
                case "race":
                    Check(s.Challenge == Rush.Regatta && s.ChallengeLeft == 3695 && s.Score == 1, "PPR2 race reset");
                    game.TickLocal(default, default, Dt);
                    Check(s.ChallengeLeft == 3694 && s.Score == 1, "PPR2 race did not resume");
                    break;
            }
            game.Exit();
        }
    }

    static void LegacyJournal(int version, byte[] original, byte[] next)
    {
        var def = Catalog.Games[PierIndex];
        string folder = Path.Combine(AppContext.BaseDirectory, "legacy-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            SaveKey key;
            using (var shell = Enter(folder, 0)) key = new SaveKey(shell.Player.Id, def.Id);
            using (var store = new SaveStore(folder, Scope))
            {
                var damaged = original.ToArray();
                damaged[112] ^= 8;
                var good = store.Write(key, version, original);
                var bad = store.Write(key, version, damaged);
                Check(good.Success && bad.Success, "legacy seed");
                Check(!store.Migrate(key, def.Schema, def.Migrate).Success, "damaged journal migrated");
                var held = store.Read(key, def.Schema);
                Check(held.State == SaveState.NeedsMigration && held.Current.Digest == bad.Current.Digest &&
                      held.Previous.Digest == good.Current.Digest, "failed migration overwrote a checkpoint");
                Check(store.RestorePrevious(key, def.Schema, held.Current.Digest, held.Previous.Digest).Success,
                      "legacy recovery before cold launch");
            }
            using var fresh = Enter(folder, 0);
            var slot = fresh.Slot(PierIndex);
            Check(slot.CanResume && slot.Current.Schema == def.Schema && slot.Current.Payload.SequenceEqual(next) &&
                  slot.Previous.Schema == version && slot.Previous.Payload.SequenceEqual(original), "journal upgrade and rollback");
            var g = Mount(fresh);
            Check(g.CaptureCheckpoint().SequenceEqual(next), "migration changed at mount");
            Wait(g, 200);
            if (version == 1)
                Check(g.S.Lead.Hand > 0 && g.S.Lead.DashLeft == 0 && g.S.Lead.RunTo == Stop.None, "resume dash from v1");
            else
                Check(!g.Paired && g.S.Cash == 32 && g.S.Relayed == 0 && g.S.Mate.Hand == 2 &&
                      g.S.Mate.RunTo == Stop.Counter, "PPR2 solo resume lost parked helper or pass credit");
            Leave(fresh);
        }
        finally { Directory.Delete(folder, true); }
    }

    // Change one field on a copy so the legacy reader checks its meaning, not just its checksum.
    static byte[] LegacyField(byte[] source, int offset, int value)
    {
        var copy = source.ToArray();
        BinaryPrimitives.WriteInt32LittleEndian(copy.AsSpan(offset), value);
        uint hash = 2166136261;
        foreach (byte b in copy.AsSpan(0, copy.Length - 4)) hash = unchecked((hash ^ b) * 16777619);
        BinaryPrimitives.WriteUInt32LittleEndian(copy.AsSpan(copy.Length - 4), hash);
        return copy;
    }

    static void LegacyLimits()
    {
        void Reject(int version, byte[] bad, string reason = "invalid checkpoint")
        {
            var before = bad?.ToArray();
            try { Catalog.Games[PierIndex].Migrate(version, bad); throw new Exception($"PPR{version} accepted {reason}"); }
            catch (InvalidDataException) { }
            Check(before == null || before.SequenceEqual(bad), "mutated rejected save");
        }
        foreach (int version in new[] { 1, 2 })
        {
            var bytes = LegacyFixture(version, "menu");
            Reject(0, bytes); Reject(3-version, bytes); Reject(3, bytes); Reject(99, bytes);
            Reject(version, null); Reject(version, UpgradeFixture(version, bytes));
            Reject(version, bytes.Take(bytes.Length-1).ToArray());
            for (int i = 0; i < bytes.Length; ++i)
            {
                var bad = bytes.ToArray(); bad[i] ^= 8;
                Reject(version, bad);
            }
            // The old menu ended after the fourth race. All four races must follow the new plans.
            int plans = version == 1 ? 12 : 16;
            for (int row = plans; row < plans + 4; ++row)
                UpgradeFixture(version, LegacyField(bytes, 112, row));
            Reject(version, LegacyField(bytes, 112, plans + 4), "an extra race");

            // Both historical formats capped these plans at three, or five pies per tray or shelf.
            foreach (var plan in new[] { Plan.Oven, Plan.Twin, Plan.Tray, Plan.Wheels })
                Reject(version, LegacyField(bytes, 124 + 4 * (int)plan, 4), plan + " level 4");
            int stock = 124 + plans * 4;
            Reject(version, LegacyField(bytes, stock, 6), "an overfilled oven");
            Reject(version, LegacyField(bytes, stock + 4, 6), "an overfilled twin oven");
            Reject(version, LegacyField(bytes, 64, 6), "an overfilled tray");
            if (version == 2) Reject(version, LegacyField(bytes, 384, 6), "an overfilled partner tray");
        }
    }
}
