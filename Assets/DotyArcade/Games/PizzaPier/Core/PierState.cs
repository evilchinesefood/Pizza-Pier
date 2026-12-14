using System;

namespace DotyArcade.Games.PizzaPier
{
    // Coordinates are in deck metres. The two axes match the left stick and the screen.
    internal readonly struct Spot
    {
        public readonly float X, Z;
        public Spot(float x, float z) { X = x; Z = z; }
        public static Spot operator +(Spot p, Spot q) => new Spot(p.X + q.X, p.Z + q.Z);
        public static Spot operator -(Spot p, Spot q) => new Spot(p.X - q.X, p.Z - q.Z);
        public static Spot operator *(Spot p, float f) => new Spot(p.X * f, p.Z * f);
        public float Length => MathF.Sqrt(X * X + Z * Z);
        public Spot Unit => Length < .001f ? default : this * (1 / Length);

    }

    // Values in these enums are part of checkpoint format 1. Append only with a migration.
    internal enum Stop { None, Oven, Twin, Fizz, Counter, Picnic, Boat, Balloon, Scoop, Surf, Sub, Palms, Seal,
        SurfDining, SubDining, PalmDining, SealDining }
    internal enum Plan { Oven, Twin, Basil, Fizz, Tray, Wheels, Porter, Gull, Picnic, Boat, Band, Light, Gelato, Balloon, Prize, Ferris,
        Surf, Sub, Palms, Seal, SurfDining, SubDining, PalmDining, SealDining,
        SurfTeam, SubTeam, PalmTeam, SealTeam, BakeCart, Tips, Ads, Fireworks }
    internal enum Boost { Turbo, Double, Infinite, Soda, Toss, Gold, None }
    internal enum Page { Deck, Plans, Won, Missed, Festival, Parade }
    internal enum Rush { Lunch, Drinks, Picnic, Regatta, None }
    internal enum ActionKind { Take, Serve, Pour, Boost, Drop, Buy, Dash, Miss, Win, Combo, Notice, Pass }

    internal readonly struct PierEvent
    {
        public readonly ActionKind Kind;
        public readonly Spot From, To;
        public readonly string Label;
        public readonly int Count;
        public readonly Stop Destination;
        public PierEvent(ActionKind kind, Spot from, Spot to, string label, int count, Stop destination = Stop.None)
        {
            Kind = kind; From = from; To = to; Label = label; Count = count; Destination = destination;
        }
    }

    internal sealed class Ticket
    {
        public int Remaining, Size, Cooldown, Number;
        public bool Ready => Cooldown == 0 && Remaining > 0;
        public void Open(int size)
        {
            Remaining = Size = size;
            Cooldown = 0;
        }
    }

    // Kitchen stations own their trays. No profile or device identity is saved in the game.
    internal sealed class Cook
    {
        public readonly int Seat;
        public Spot Position, Facing = new Spot(.8f, -.6f), DashDir;
        public Stop RunTo;
        public int DashLeft, DashWait, Hand, Drinks, Scoops;
        public Cook(int seat, Spot start) { Seat = seat; Position = start; }
    }

    internal sealed partial class PierState
    {
        public const int Hz = 60, Ceiling = 99999999, ComboWindow = 6 * Hz;
        public const float EdgeX = 5.28f, EdgeZ = 2.78f;
        public const int DashTime = 11, DashPeriod = 112;
        public static readonly Spot[] Places = {
            default, new Spot(-5, 0), new Spot(-4.18f, 2.57f), new Spot(0, 2.57f),
            new Spot(5, 0), new Spot(4.18f, 2.57f), new Spot(1.75f, -2.57f),
            new Spot(-1.53f, -2.57f), new Spot(4.96f, -2.57f)
        };
        public static Spot At(Stop stop) => Places[(int)stop];
        public static int Add(int n, int extra) => Math.Min(Ceiling, n + extra);
        public static int MinSec(int time) => (time + Hz - 1) / Hz;
        public static readonly int[] BoostSeconds = { 14, 16, 12, 16, 14, 0 };
        public static readonly string[] BoostName = { "Hot wheels", "Double coins", "Endless pies", "Soda splash", "Sky toss", "Treasure" };

        public long Ticks;
        public double Remainder;
        public readonly Cook Lead = new Cook(0, new Spot(-4.08f, 0)), Mate = new Cook(1, new Spot(-3.7f, 1.66f));
        public Spot Porter = new Spot(-3.9f, -1.48f);
        public int Relayed, Cash, Served, StaffPies, Combos, BestCombo, ComboLeft;
        public int PaidDrinks, Desserts, Collected, StaffHand, StaffDelay, Chosen, Hint;
        public Page Page;
        public const int StandardPlans = (int)Plan.Surf, Extensions = 4;
        public readonly int[] Rank = new int[(int)Plan.Fireworks+1];
        public readonly int[] Stock = { 2, 0 }, OvenTime = new int[2];
        public readonly Ticket[] Orders = {
            new Ticket(), new Ticket(), new Ticket(), new Ticket(),
            new Ticket(), new Ticket(), new Ticket(), new Ticket(),
            new Ticket(), new Ticket(), new Ticket(), new Ticket()
        };
        public Ticket Order(Stop stop) => Orders[stop >= Stop.Surf ? 4 + (stop - Stop.Surf) : stop - Stop.Counter];
        public int Level(Plan plan) => Rank[(int)plan];
        public bool Has(Plan plan) => Level(plan) > 0;
        public int Capacity => 2 + Level(Plan.Tray);
        public int Shelves(int oven) => 2 + Rank[oven] + Math.Max(0,Rank[oven]-3);
        public int BakeTime(int oven) => (oven == 0 ? 98 : 108) - 18*Math.Min(Rank[oven],3) - 8*Math.Max(0,Rank[oven]-3);
        public int ComboCap => 5 + 2 * Level(Plan.Band);
        public float Speed => (4.75f + .7f * Level(Plan.Wheels)) * (Active(Boost.Turbo) ? 1.68f : 1);
        public int CoinValue => 12 + Level(Plan.Basil) * 3 + 2 * Level(Plan.Light);
        public bool Won => Has(Plan.Light);
        public bool Boardwalk => Has(Plan.Ferris);
        public int BoostTime(int index) => (BoostSeconds[index] + 4 * Level(Plan.Prize)) * Hz;
        public int ScoopValue => 12 + 6 * Level(Plan.Gelato);
        public int AirTime => (19 - 3 * Level(Plan.Balloon)) * Hz;

        public uint Seed = 0x71BEEF31;
        public Boost Drop = Boost.None;
        public Spot DropAt;
        public int DropLife, NextDrop, SpawnCount;
        public readonly int[] Power = new int[5];
        public bool Active(Boost kind) => kind < Boost.Gold && Power[(int)kind] > 0;

        public Rush Challenge = Rush.None;
        public int ChallengeLeft, Score, Prize;
        public readonly int[] BestTime = new int[4];
        public int Medals
        {
            get { int n = 0; foreach (var t in BestTime) if (t > 0) n++; return n; }
        }

        public PierState() { Orders[0].Open(2); }
        public uint Roll(uint count)
        {
            uint x = Seed;
            x ^= x << 13; x ^= x >> 17; x ^= x << 5;
            Seed = x;
            return x % count;
        }
    }
}
