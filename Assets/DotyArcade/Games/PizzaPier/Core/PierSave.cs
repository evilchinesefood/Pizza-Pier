using System;
using System.IO;
using static DotyArcade.Games.PizzaPier.PierState;

namespace DotyArcade.Games.PizzaPier
{
    // Version 2 adds four boardwalk ranks, one balloon ticket, the helper, pass and gelato counts.
    // The kitchen checkpoint contains no profile or controller identities.
    // The shell separately verifies the journal envelope and preserves unknown schema versions.
    internal static class PierSave
    {
        const uint Version1 = 0x31525050, Magic = 0x32525050; // PPR1 / PPR2
        static uint Check(byte[] bytes, int length)
        {
            uint hash = 2166136261;
            for (int i = 0; i < length; i++) hash = unchecked((hash ^ bytes[i]) * 16777619);
            return hash;
        }
        public static byte[] Write(PierState s)
        {
            using var stream = new MemoryStream(448);
            using var writer = new BinaryWriter(stream);
            void Point(Spot p) { writer.Write(p.X); writer.Write(p.Z); }
            void Numbers(params int[] fields) { foreach (int value in fields) writer.Write(value); }
            writer.Write(Magic);
            writer.Write(s.Ticks); writer.Write(s.Remainder);
            Point(s.Lead.Position); Point(s.Lead.Facing); Point(s.Porter); Point(s.Lead.DashDir);
            Numbers((int)s.Lead.RunTo, s.Lead.DashLeft, s.Lead.DashWait, s.Lead.Hand, s.Lead.Drinks, s.Cash, s.Served,
                    s.StaffPies, s.Combos, s.BestCombo, s.ComboLeft, s.PaidDrinks, s.Collected,
                    s.StaffHand, s.StaffDelay, s.Chosen, s.Hint, (int)s.Page);
            Numbers(s.Rank); Numbers(s.Stock); Numbers(s.OvenTime);
            foreach (var o in s.Orders) Numbers(o.Remaining, o.Size, o.Cooldown, o.Number);
            writer.Write(s.Seed); writer.Write((int)s.Drop); Point(s.DropAt);
            Numbers(s.DropLife, s.NextDrop, s.SpawnCount); Numbers(s.Power);
            Numbers((int)s.Challenge, s.ChallengeLeft, s.Score, s.Prize);
            Numbers(s.BestTime);
            Point(s.Mate.Position); Point(s.Mate.Facing); Point(s.Mate.DashDir);
            Numbers((int)s.Mate.RunTo, s.Mate.DashLeft, s.Mate.DashWait, s.Mate.Hand, s.Mate.Drinks, s.Relayed);
            Numbers(s.Lead.Scoops, s.Mate.Scoops, s.Desserts);
            writer.Write(Check(stream.GetBuffer(), (int)stream.Position));
            return stream.ToArray();
        }
        static void Require(bool ok)
        {
            if (!ok) throw new InvalidDataException("Invalid Pizza Pier checkpoint.");
        }

        public static byte[] Upgrade(int oldSchema, byte[] copy)
        {
            Require(oldSchema == 1);
            return Write(Parse(copy, true));
        }
        static void Validate(Cook cook, PierState s)
        {
            Require(Math.Abs(cook.Facing.Length - 1) < .002f && cook.DashLeft <= cook.DashWait &&
                    (cook.DashLeft == 0 || Math.Abs(cook.DashDir.Length - 1) < .002f));
            Require(cook.Hand <= s.Capacity && (cook.Drinks == 0 || s.Has(Plan.Fizz)));
            switch (cook.RunTo)
            {
                case Stop.Oven: Require(cook.Hand < s.Capacity); break;
                case Stop.Twin: Require(cook.Hand < s.Capacity && s.Has(Plan.Twin)); break;
                case Stop.Fizz: Require(s.Has(Plan.Fizz) && cook.Hand > cook.Drinks); break;
                case Stop.Counter: Require(cook.Hand > 0); break;
                case Stop.Picnic: Require(cook.Hand > 0 && s.Has(Plan.Picnic)); break;
                case Stop.Boat: Require(cook.Hand > 0 && s.Has(Plan.Boat)); break;
                case Stop.Balloon: Require(cook.Hand > 0 && s.Has(Plan.Balloon)); break;
                case Stop.Scoop: Require(s.Has(Plan.Gelato) && cook.Hand > cook.Scoops); break;
            }
        }
        public static PierState Read(byte[] payload) => Parse(payload, false);
        static PierState Parse(byte[] payload, bool old)
        {
            Require(payload != null && payload.Length == (old ? 320 : 412));
            byte[] bytes = (byte[])payload.Clone();
            using var stream = new MemoryStream(bytes, false);
            using var r = new BinaryReader(stream);
            int Number(int max = Ceiling)
            {
                int n = r.ReadInt32();
                Require(n >= 0 && n <= max);
                return n;
            }
            Spot Point(float limitX = EdgeX, float limitZ = EdgeZ)
            {
                var p = new Spot(r.ReadSingle(), r.ReadSingle());
                Require(Math.Abs(p.X) <= limitX && Math.Abs(p.Z) <= limitZ);
                return p;
            }
            try
            {
                stream.Position = bytes.Length - 4;
                Require(r.ReadUInt32() == Check(bytes, bytes.Length - 4));
                stream.Position = 0;
                Require(r.ReadUInt32() == (old ? Version1 : Magic));
                var s = new PierState();
                s.Ticks = r.ReadInt64(); s.Remainder = r.ReadDouble();
                Require(s.Ticks >= 0 && s.Ticks < 1000000000000L && s.Remainder >= 0 && s.Remainder < 1);
                s.Lead.Position = Point(); s.Lead.Facing = Point(1.001f, 1.001f); s.Porter = Point(); s.Lead.DashDir = Point(1.001f, 1.001f);
                s.Lead.RunTo = (Stop)Number(old ? 6 : 8);
                s.Lead.DashLeft = Number(DashTime); s.Lead.DashWait = Number(DashPeriod);
                s.Lead.Hand = Number(5); s.Lead.Drinks = Number(s.Lead.Hand); s.Cash = Number(); s.Served = Number();
                s.StaffPies = Number(); s.Combos = Number(11); s.BestCombo = Number(11); s.ComboLeft = Number(ComboWindow);
                s.PaidDrinks = Number(s.Served); s.Collected = Number(); s.StaffHand = Number(3);
                s.StaffDelay = Number(24); s.Chosen = Number(old ? 15 : PizzaPierGame.Choices - 1);
                if (old && s.Chosen >= 12) s.Chosen += 4; // Races moved one tab to the right.
                s.Hint = Number(1); s.Page = (Page)Number(old ? 4 : 5);
                for (int i = 0; i < (old ? 12 : s.Rank.Length); i++) s.Rank[i] = Number(3);
                Require(s.StaffHand <= s.Level(Plan.Porter) && s.Combos <= s.BestCombo && s.BestCombo <= s.ComboCap &&
                        (s.ComboLeft == 0) == (s.Combos == 0));
                for (int i = 0; i < 2; i++) s.Stock[i] = Number(s.Shelves(i));
                // A speed upgrade can lower the next bake limit mid-cycle.
                for (int i = 0; i < 2; i++) s.OvenTime[i] = Number(108);
                Require(s.Has(Plan.Twin) || (s.Stock[1] == 0 && s.OvenTime[1] == 0));
                for (int i = 0; i < (old ? 3 : s.Orders.Length); i++)
                {
                    var o = s.Orders[i];
                    o.Remaining = Number(6); o.Size = Number(i == 0 ? 3 : i == 1 ? 5 : i == 2 ? 6 : 4);
                    o.Cooldown = Number(i == 0 ? 42 : i == 1 ? 4 * Hz : i == 2 ? 9 * Hz : 16 * Hz);
                    o.Number = Number();
                    if (i == 0 || s.Has(i == 1 ? Plan.Picnic : i == 2 ? Plan.Boat : Plan.Balloon))
                        Require(o.Size > 0 && o.Remaining <= o.Size && (o.Remaining == 0) == (o.Cooldown > 0));
                    else Require(o.Size == 0 && o.Remaining == 0 && o.Cooldown == 0 && o.Number == 0);
                }
                Require(!s.Won || (s.Orders[1].Number >= PizzaPierGame.TableGoal && s.Orders[2].Number >= PizzaPierGame.BoatGoal &&
                                   s.Served >= PizzaPierGame.LightGoal));
                s.Seed = r.ReadUInt32(); s.Drop = (Boost)Number(6); s.DropAt = Point();
                s.DropLife = Number(15 * Hz); s.NextDrop = Number(14 * Hz); s.SpawnCount = Number(59999999);
                Require(s.Seed != 0 && (s.Drop == Boost.None) == (s.DropLife == 0) && (s.NextDrop == 0 || s.DropLife == 0));
                for (int i = 0; i < s.Power.Length; i++) s.Power[i] = Number(s.BoostTime(i));
                s.Challenge = (Rush)Number(4); s.ChallengeLeft = Number(65 * Hz); s.Score = Number(16); s.Prize = Number(700);
                for (int i = 0; i < s.BestTime.Length; i++) s.BestTime[i] = Number(PizzaPierGame.Races[i].Limit);
                if (!old)
                {
                    s.Mate.Position = Point(); s.Mate.Facing = Point(1.001f, 1.001f); s.Mate.DashDir = Point(1.001f, 1.001f);
                    s.Mate.RunTo = (Stop)Number(8);
                    s.Mate.DashLeft = Number(DashTime); s.Mate.DashWait = Number(DashPeriod);
                    s.Mate.Hand = Number(5); s.Mate.Drinks = Number(s.Mate.Hand);
                    s.Relayed = Number(s.Lead.Hand);
                    s.Lead.Scoops = Number(s.Lead.Hand); s.Mate.Scoops = Number(s.Mate.Hand);
                    s.Desserts = Number(s.Served);
                    Require(s.Has(Plan.Gelato) || (s.Lead.Scoops == 0 && s.Mate.Scoops == 0 && s.Desserts == 0));
                    Require(s.Won || !(s.Has(Plan.Gelato) || s.Has(Plan.Balloon) || s.Has(Plan.Prize) || s.Boardwalk));
                    Require(!s.Boardwalk || (s.Has(Plan.Prize) && s.Orders[3].Number >= PizzaPierGame.BalloonGoal &&
                            s.Desserts >= PizzaPierGame.DessertGoal && s.Medals == 4));
                    Validate(s.Mate, s);
                }
                Validate(s.Lead, s);
                Require(stream.Position == bytes.Length - 4);
                if (s.Challenge == Rush.None)
                {
                    Require(s.Page != Page.Won && s.Page != Page.Missed && s.Prize == 0 && s.ChallengeLeft == 0 && s.Score == 0);
                    Require(s.Page != Page.Festival || s.Won);
                    Require(s.Page != Page.Parade || s.Boardwalk);
                }
                else
                {
                    var race = PizzaPierGame.Races[(int)s.Challenge];
                    Require((race.Needs == Plan.Oven || s.Has(race.Needs)) && s.ChallengeLeft <= race.Limit);
                    if (s.Page == Page.Won) Require(s.Prize == race.Reward && s.Score >= race.Target);
                    else Require(s.Score < race.Target && s.Prize == 0 &&
                                 (s.Page == Page.Deck && s.ChallengeLeft > 0 || s.Page == Page.Missed && s.ChallengeLeft == 0));
                }
                return s;
            }
            catch (EndOfStreamException error) { throw new InvalidDataException("Short Pizza Pier checkpoint.", error); }
        }
    }
}
