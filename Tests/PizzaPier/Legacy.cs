using System;
using System.IO;
using System.Linq;
using DotyArcade;
using DotyArcade.Games.PizzaPier;
using DotyArcade.Saves;

internal static partial class Program
{
    static void LegacyChecks()
    {
        // Genuine output from the original, solo program during a dash back to the oven.
        var bytes = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fixtures", "ppr1-route.bin"));
        var saved = bytes.ToArray();
        var def = Catalog.Games[PierIndex];
        var next = def.Migrate(1, bytes);
        var sample = PierSave.Read(next);
        Check(saved.SequenceEqual(bytes) && def.Migrate(1, saved).SequenceEqual(next), "impure schema upgrade");
        Check(sample.Served == 33 && sample.Cash == 19 && sample.Ticks == 2326 && sample.Collected == 2 &&
              sample.Lead.DashLeft == 9 && sample.Lead.RunTo == Stop.Oven && sample.Mate.Hand == 0 &&
              sample.Relayed == 0 && def.Preview(next) == "33 pies · 19 coins", "v1 route or economy was lost");
        Check(saved.Skip(4).Take(168).SequenceEqual(next.Skip(4).Take(168)) &&
              saved.Skip(172).Take(64).SequenceEqual(next.Skip(188).Take(64)) &&
              saved.Skip(236).Take(80).SequenceEqual(next.Skip(268).Take(80)), "v1 kitchen data changed");
        void Reject(int version, byte[] bad)
        {
            try { def.Migrate(version, bad); throw new Exception("invalid migration accepted"); }
            catch (InvalidDataException) { }
            Check(saved.SequenceEqual(bytes), "mutated the original version");
        }
        Reject(0, bytes); Reject(2, bytes); Reject(99, bytes);
        Reject(1, null); Reject(1, next); Reject(1, bytes.Take(319).ToArray());
        for (int i = 0; i < bytes.Length; ++i)
        {
            var bad = bytes.ToArray(); bad[i] ^= 8;
            Reject(1, bad);
        }
        foreach (var stage in new[] { "festival", "menu", "race", "miss", "win" })
        {
            var original = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fixtures", "ppr1-" + stage + ".bin"));
            var updated = def.Migrate(1, original);
            var seat = new Seat();
            var book = new PairBook();
            var session = OpenPair(seat, book);
            session.Restore(updated);
            var s = session.S;
            Check(!s.Boardwalk && s.Won && s.Served >= PizzaPierGame.LightGoal && s.Mate.Hand == 0 &&
                  book.Reports == 0 && seat.Writes == 0 && session.CaptureCheckpoint().SequenceEqual(updated),
                  "legacy state changed on restore " + stage);
            Check(s.Chosen == (stage == "festival" ? (int)Plan.Light : PizzaPierGame.Plans.Length), "old tab mapping");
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
                    Check(s.Challenge == Rush.None && s.Page == Page.Deck && s.Cash == paid && book.Reports == 0,
                          "paid twice or unlocked on restore");
                    break;
            }
            session.Exit();
        }
        string folder = Path.Combine(AppContext.BaseDirectory, "v1-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            SaveKey key;
            using (var shell = Enter(folder, 0)) key = new SaveKey(shell.Player.Id, def.Id);
            using (var store = new SaveStore(folder, Scope)) Check(store.Write(key, 1, bytes).Success, "legacy seed");
            using var fresh = Enter(folder, 0);
            var slot = fresh.Slot(PierIndex);
            Check(slot.CanResume && slot.Current.Schema == 2 && slot.Current.Payload.SequenceEqual(next) &&
                  slot.Previous.Schema == 1 && slot.Previous.Payload.SequenceEqual(saved), "journal upgrade and rollback");
            var g = Mount(fresh);
            Check(g.CaptureCheckpoint().SequenceEqual(next), "migration changed at mount");
            Wait(g, 200);
            Check(g.S.Lead.Hand > 0 && g.S.Lead.DashLeft == 0 && g.S.Lead.RunTo == Stop.None, "resume dash from v1");
            Leave(fresh);
        }
        finally { Directory.Delete(folder, true); }
        Console.WriteLine("PASS Six original v1 snapshots, moved race cursor, victory and retry, cold resume and retained original.");
    }
}
