using System;
using System.Linq;
using DotyArcade;
using DotyArcade.Games.PizzaPier;
using DotyArcade.Sdk;

internal static partial class Program
{
    static bool OriginalPierOnly(PierState s) => s.CoreLevels == 48 &&
        s.Rank.Take((int)Plan.Surf).All(level => level == 3) && s.Rank.Skip((int)Plan.Surf).All(level => level == 0);
    static bool OriginalChoice(PierState s, int id) => (id >= PizzaPierGame.Plans.Length && id < PizzaPierGame.Choices) ||
        (id >= 0 && id < (int)Plan.Surf && s.Rank[id] < 3);
    static readonly string[] OptionalAwards = {
        "landmark", "harbor-master", "dining-room", "dream-team", "fireworks", "empire"
    };

    static void Boardwalk()
    {
        var def = Catalog.Games[PierIndex];
        var guide = def.Controls;
        Check(guide.A.Contains("trip") && guide.Move.Contains("chef") && guide.Y.Contains("pass") &&
              guide.X.Contains("Dash") && guide.Look == "", "controller guide incomplete");
        Check(guide.B.Contains("Back") && guide.Select.Contains("Plans") && guide.Bumpers.Contains("tab"),
              "missing back, plans or tab controls");
        var seat = new Seat();
        var book = new PairBook();
        var g = new PizzaPierGame();
        g.Start(new GameContext(new PlayerSeat("owner","Helper",2,170),seat,seat,seat,book));
        Check(book.Reports == 0 && seat.Writes == 0, "empty start side effects");

        // No minted currency or simulated awards. Drive the same menu, movements, boosts
        // and timed goals a new player can use, all the way to the final standard tier.
        for (int i = 0; i < 8; ++i) { Visit(g); Visit(g); }
        int loops = 0;
        long light = 0, wheel = 0;
        int purchases = 0, celebrations = 0;
        g.Changed += e =>
        {
            if (g.S.Page != Page.Plans || (e.Kind != ActionKind.Win && e.Kind != ActionKind.Buy)) return;
            ++purchases;
            Check(g.S.Chosen == e.Count && g.S.Rank[e.Count] > 0, "purchase event targeted the wrong plan");
            if (e.Kind != ActionKind.Win) return;
            ++celebrations;
            Check(g.S.Rank[e.Count] == 1, "wrong purchase celebrated");
            if (e.Count == (int)Plan.Light) light = g.S.Ticks;
            if (e.Count == (int)Plan.Ferris) wheel = g.S.Ticks;
        };
        while (g.S.CoreLevels < 48 && ++loops < 9000)
        {
            int id = g.Recommended;
            Check(OriginalChoice(g.S, id), "recommended an optional upgrade early");
            if (id < PizzaPierGame.Plans.Length && (g.Price(id) > g.S.Cash || g.Requirement(id) != ""))
            {
                Visit(g);
                continue;
            }
            Select(g, id);
            if (id < PizzaPierGame.Plans.Length)
            {
                Check(purchases == g.S.CoreLevels && seat.Latest.SequenceEqual(g.CaptureCheckpoint()),
                      "purchase event or checkpoint missing in Plans");
                Check(book.Awards.Contains((0, "full-pier")) == (purchases == 48), "early or late full-pier award");
                if (g.S.Rank[id] == 1 && (id == (int)Plan.Light || id == (int)Plan.Ferris))
                {
                    int reports = book.Reports, wins = celebrations, builds = purchases;
                    g.Restore(seat.Latest);
                    Check(book.Reports == reports && celebrations == wins && purchases == builds &&
                          g.CaptureCheckpoint().SequenceEqual(seat.Latest),
                          "replayed finale");
                }
                ClosePlans(g);
            }
            else
            {
                Check(g.S.Challenge != Rush.None, "race did not start from Plans");
                for (int i = 0; i < 150 && g.S.Page == Page.Deck; ++i) Visit(g);
                Check(g.S.Page == Page.Won, "race with expanded pier " + g.S.Challenge);
                Tap(g, A);
            }
            Check(g.S.Page == Page.Deck, "stuck in plans " + id);
        }
        Check(OriginalPierOnly(g.S) && g.S.Boardwalk && g.S.Medals == 4 && g.S.Desserts >= PizzaPierGame.DessertGoal &&
              g.S.Orders[3].Number >= PizzaPierGame.BalloonGoal && g.Goal.Contains("Free play"), "unreachable final build");
        Check(celebrations == 2 && light > 0 && wheel > light && wheel < g.S.Ticks, "both celebrations");
        var original = def.Achievements.Select(x => x.Id).Where(id => !OptionalAwards.Contains(id)).ToArray();
        Check(original.Length == 15 && original.Contains("perfect-pass") && original.Contains("full-pier"),
              "missing original Passport award");
        var solo = original.Where(x => x != "perfect-pass").OrderBy(x => x);
        var awards = book.Awards.Select(x => x.id).OrderBy(x => x);
        Check(awards.SequenceEqual(solo) && book.Awards.All(x => x.seat == 0),
            "unearned or missing solo awards: " + string.Join(",", solo.Except(awards)));
        Check(book.Finds.Count == 12 && book.Finds.Distinct().Count() == 12, "missed a visitor or power-up");
        Check(g.S.BoostTime(2) == 24*PierState.Hz && g.S.AirTime == 10*PierState.Hz &&
              g.S.ScoopValue == 30, "new tiers");
        g.Restore(seat.Latest);
        Check(g.S.Boardwalk && OriginalPierOnly(g.S), "last upgrade not saved");
        Console.WriteLine($"PASS Fresh start to 48 tiers. Lighthouse {light/60}s, wheel {wheel/60}s, max {g.S.Ticks/60}s. " +
            $"{g.S.Served} pizzas, {g.S.Desserts} gelatos, {g.S.Orders[3].Number} flights, {book.Awards.Count} solo awards, {book.Finds.Count} finds.");
        g.Exit();
    }

    // Both seats follow the prompts from an empty slot. A partner can finish a race
    // between host deliveries, even when the display refreshes between two fixed steps.
    static void SharedBoardwalk(int fps)
    {
        var owner = new Seat();
        var book = new PairBook();
        var game = OpenPair(owner, book);
        float frame = 1f / fps;
        int medals = 0, purchases = 0;
        void Press(InputFrame lead, InputFrame mate)
        {
            game.TickLocal(lead, mate, frame);
            game.TickLocal(default, default, frame);
        }
        for (int trip = 0; trip < 3500 && game.S.CoreLevels < 48; ++trip)
        {
            var s = game.S;
            int index = game.Recommended;
            bool race = index >= PizzaPierGame.Plans.Length;
            Check(OriginalChoice(s, index), "crew directed to an optional upgrade early");
            if (s.Challenge == Rush.None && (race || (game.Requirement(index) == "" && s.Cash >= game.Price(index))))
            {
                var time = s.Ticks;
                Press(Y, Y);
                Check(s.Chosen == index && s.Page == Page.Plans && time == s.Ticks, "crew planning pause");
                int level = race ? 0 : s.Rank[index];
                Press(A, X);
                if (race) Check(s.Challenge != Rush.None, "paired race didn't start");
                else
                {
                    ++purchases;
                    Check(s.Page == Page.Plans && s.Chosen == index && s.Rank[index] == level + 1 &&
                          time == s.Ticks && owner.Latest.SequenceEqual(game.CaptureCheckpoint()), "crew purchase or checkpoint");
                    Check(book.Awards.Count(x => x.id == "full-pier") == (purchases == 48 ? 2 : 0),
                          "early or late crew full-pier award");
                    Press(new InputFrame { B = true }, default);
                }
                Check(s.Page == Page.Deck, "paired shop stuck");
                continue;
            }
            Press(A, A);
            int limit = fps * 22;
            while (s.Page == Page.Deck && (s.Lead.RunTo != Stop.None || s.Mate.RunTo != Stop.None) && limit-- > 0)
                game.TickLocal(default, default, frame);
            Check(limit > 0, "paired order stalled " + s.Lead.RunTo + " / " + s.Mate.RunTo);
            if (s.Page == Page.Won)
            {
                Check(s.Medals == ++medals, "duplicate team medal");
                Press(A, Y);
            }
            Check(s.Page == Page.Deck, "paired race missed " + s.Challenge);
        }
        Check(game.S.Boardwalk && OriginalPierOnly(game.S) && medals == 4 && purchases == 48,
              "could not finish the pier together");
        foreach (var key in new[] { "first-slice", "beacon", "race-day", "grand-tour", "carnival", "full-pier" })
            Check(book.Awards.Contains((0, key)) && book.Awards.Contains((1, key)), "missing shared award " + key);
        Check(!book.Awards.Any(x => OptionalAwards.Contains(x.id)), "unearned optional award");
        Check(book.Awards.Distinct().Count() == book.Awards.Count && book.Finds.Distinct().Count() == book.Finds.Count,
              "repeated team events");
        var solo = new PizzaPierGame();
        solo.Start(owner.Context());
        solo.Restore(owner.Latest);
        Check(solo.S.Medals == 4 && OriginalPierOnly(solo.S) && solo.S.Served == game.S.Served, "last team save");
        Console.WriteLine($"PASS New two-chef game at {fps} Hz to 48 upgrades, four medals and solo resume in {game.S.Ticks/60}s.");
        solo.Exit();
        game.Exit();
    }
}
