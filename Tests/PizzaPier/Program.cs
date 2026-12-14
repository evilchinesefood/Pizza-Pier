using System;
using System.IO;
using System.Linq;
using DotyArcade.Games.PizzaPier;
using DotyArcade.Sdk;

internal static partial class Program
{
    sealed class Seat : IGameSaves, IGameAudio, ISharedSettings
    {
        public bool IsGuest { get; set; }
        public bool ReducedMotion { get; set; }
        public bool Music => true;
        public bool InvertLookY => false;
        public float Volume => 1;
        public int Writes;
        public byte[] Latest;
        public bool Accept = true;
        public bool Checkpoint(byte[] bytes)
        {
            Check(!IsGuest, "Guest tried to save");
            Check(bytes.Length < 384 * 1024, "size");
            Check(PierSave.Write(PierSave.Read(bytes)).SequenceEqual(bytes), "autosave round trip");
            Writes++;
            if (Accept) Latest = bytes;
            return Accept;
        }
        public void Play(Cue cue) { }
        public GameContext Context(string id = "one") => new GameContext(new PlayerSeat(id, "Pat", 3, 17), this, this, this);
    }
    static int checks;
    static void Check(bool ok, string message)
    {
        checks++;
        if (!ok) throw new Exception(message);
    }
    const float Dt = 1f / 60;
    static readonly InputFrame A = new InputFrame { A = true }, X = new InputFrame { X = true }, Y = new InputFrame { Y = true };
    static void Wait(PizzaPierGame g, int ticks)
    {
        for (int i = 0; i < ticks; i++) g.Tick(default, Dt);
    }
    static void Tap(PizzaPierGame g, InputFrame key) { g.Tick(key, Dt); g.Tick(default, Dt); }
    static void Visit(PizzaPierGame g)
    {
        Check(g.S.Page == Page.Deck, "attempted a trip outside the pier");
        Tap(g, A);
        int left = 400;
        while (g.S.Lead.RunTo != Stop.None && g.S.Page == Page.Deck && left-- > 0) g.Tick(default, Dt);
        Check(left > 0, "assist stuck at " + g.S.Lead.RunTo);
    }
    static void Select(PizzaPierGame g, int index)
    {
        long tick = g.S.Ticks;
        if (g.S.Page == Page.Deck) Tap(g, Y);
        Check(g.S.Page == Page.Plans, "open shop");
        for (int i = 0; i < PizzaPierGame.Tabs.Length && g.S.Chosen / 4 != index / 4; i++) Tap(g, new InputFrame { MoveX = 1 });
        for (int i = 0; i < 4 && g.S.Chosen % 4 != index % 4; i++) Tap(g, new InputFrame { MoveY = -1 });
        Check(g.S.Chosen == index, "shop focus");
        Tap(g, A);
        if (index < PizzaPierGame.Plans.Length)
            Check(g.S.Page == Page.Plans && g.S.Chosen == index && g.S.Ticks == tick,
                  "buying changed the page, cursor or simulation clock for " + (Plan)index);
    }
    static void ClosePlans(PizzaPierGame g)
    {
        Check(g.S.Page == Page.Plans, "plans closed before B");
        Tap(g, new InputFrame { B = true });
        Check(g.S.Page == Page.Deck && !g.Paused, "B did not return to the pier");
    }
    static void Main()
    {
        EdgeCases();
        LibraryChecks();
        LegacyChecks();
        PairRules();
        Boardwalk();
        ExpansionChecks();
        foreach (int hz in new[] { 30, 59, 120 }) SharedBoardwalk(hz);
        FamilyShell();
        var seat = new Seat();
        var g = new PizzaPierGame();
        g.Start(seat.Context());
        var first = g.CaptureCheckpoint();
        Check(first.Length == 668 && g.S.Rank.Length == 32 && g.S.Orders.Length == 12 && (int)Plan.Surf == 16,
              "schema 3 checkpoint layout");
        Check(seat.Writes == 0 && g.S.Cash == 0, "auto overwrite");
        Visit(g); Check(g.S.Lead.Hand == 2, "first pickup");
        Visit(g); Check(g.S.Cash == 24 && g.S.Served == 2, "first delivery");
        Select(g, (int)Plan.Tray); Check(g.S.Capacity == 3 && g.S.Cash == 0, "first build");
        Check(seat.Latest.SequenceEqual(g.CaptureCheckpoint()), "first build did not save in Plans");
        ClosePlans(g);
        Visit(g); Check(g.S.Active(Boost.Turbo), "first power-up");
        Console.WriteLine("PASS First order, build and turbo. Save " + first.Length + " bytes");
        for (int i = 0; i < 1200 && !g.S.Won; i++)
        {
            int id = g.Recommended;
            if (g.Requirement(id) == "" && g.Price(id) <= g.S.Cash)
            {
                Select(g, id);
                Console.WriteLine($"{g.S.Ticks / 60}s  {g.S.Served} pies  {g.S.Cash} coins  {(Plan)id}");
                if (!g.S.Won) ClosePlans(g);
            }
            else Visit(g);
        }
        Check(g.Hud.Completed && g.S.Page == Page.Plans && g.S.Chosen == (int)Plan.Light, "game completion");
        ClosePlans(g); Check(g.S.Won && g.S.Page == Page.Deck, "free play");
        Select(g, PizzaPierGame.Plans.Length); Check(g.S.Challenge == Rush.Lunch, "start rush");
        Wait(g, 46 * 60); Check(g.S.Page == Page.Missed, "lose rush");
        Tap(g, A); Check(g.S.Challenge == Rush.Lunch && g.S.Score == 0, "restart rush");
        for (int i = 0; i < 60 && g.S.Page == Page.Deck; i++) Visit(g);
        Check(g.S.Page == Page.Won, "complete rush");
        Console.WriteLine($"PASS Campaign, failure, retry and victory. {checks} checks.");
    }
}
