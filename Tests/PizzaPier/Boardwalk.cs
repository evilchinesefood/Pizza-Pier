using System;
using System.Linq;
using DotyArcade;
using DotyArcade.Games.PizzaPier;
using DotyArcade.Sdk;

internal static partial class Program
{
    static void Boardwalk()
    {
        var def = Catalog.Games[PierIndex];
        var guide = def.Controls;
        Check(guide.A.Contains("trip") && guide.Move.Contains("chef") && guide.Y.Contains("pass") &&
              guide.X.Contains("Dash") && guide.Look == "", "controller guide incomplete");
        var seat = new Seat();
        var book = new PairBook();
        var g = new PizzaPierGame();
        g.Start(new GameContext(new PlayerSeat("owner","Helper",2,170),seat,seat,seat,book));
        Check(book.Reports == 0 && seat.Writes == 0, "empty start side effects");

        // No minted currency or simulated awards. Drive the same menu, movements, boosts
        // and timed goals a new player can use, all the way to the final tier.
        for (int i = 0; i < 8; ++i) { Visit(g); Visit(g); }
        int loops = 0;
        long light = 0, wheel = 0;
        while (g.S.Rank.Any(level => level < 3) && ++loops < 9000)
        {
            int id = g.Recommended;
            if (id < PizzaPierGame.Plans.Length && (g.Price(id) > g.S.Cash || g.Requirement(id) != ""))
            {
                Visit(g);
                continue;
            }
            Select(g, id);
            if (g.S.Page == Page.Festival || g.S.Page == Page.Parade)
            {
                if (g.S.Page == Page.Festival) light = g.S.Ticks;
                else wheel = g.S.Ticks;
                var copy = g.CaptureCheckpoint();
                int reports = book.Reports;
                g.Restore(copy);
                Check(book.Reports == reports && g.CaptureCheckpoint().SequenceEqual(copy), "replayed finale");
                Tap(g, A);
            }
            else if (g.S.Challenge != Rush.None)
            {
                for (int i = 0; i < 150 && g.S.Page == Page.Deck; ++i) Visit(g);
                Check(g.S.Page == Page.Won, "race with expanded pier " + g.S.Challenge);
                Tap(g, A);
            }
            Check(g.S.Page == Page.Deck, "stuck in plans " + id);
        }
        Check(g.S.Rank.Sum() == 48 && g.S.Boardwalk && g.S.Medals == 4 && g.S.Desserts >= PizzaPierGame.DessertGoal &&
              g.S.Orders[3].Number >= PizzaPierGame.BalloonGoal && g.Goal.Contains("Free play"), "unreachable final build");
        Check(light > 0 && wheel > light && wheel < g.S.Ticks, "both celebrations");
        var solo = def.Achievements.Select(x => x.Id).Where(x => x != "perfect-pass").OrderBy(x => x);
        var awards = book.Awards.Select(x => x.id).OrderBy(x => x);
        Check(awards.SequenceEqual(solo) && book.Awards.All(x => x.seat == 0),
            "unearned or missing solo awards: " + string.Join(",", solo.Except(awards)));
        Check(book.Finds.Count == 12 && book.Finds.Distinct().Count() == 12, "missed a visitor or power-up");
        Check(g.S.BoostTime(2) == 24*PierState.Hz && g.S.AirTime == 10*PierState.Hz &&
              g.S.ScoopValue == 30, "new tiers");
        g.Restore(seat.Latest);
        Check(g.S.Boardwalk && g.S.Rank.All(n => n == 3), "last upgrade not saved");
        Console.WriteLine($"PASS Fresh start to 48 tiers. Lighthouse {light/60}s, wheel {wheel/60}s, max {g.S.Ticks/60}s. " +
            $"{g.S.Served} pizzas, {g.S.Desserts} gelatos, {g.S.Orders[3].Number} flights, {book.Awards.Count} solo awards, {book.Finds.Count} finds.");
        g.Exit();
    }
}
