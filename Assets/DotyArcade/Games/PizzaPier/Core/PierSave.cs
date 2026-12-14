using System;
using System.IO;
using static DotyArcade.Games.PizzaPier.PierState;

namespace DotyArcade.Games.PizzaPier
{
    // Schema 1 has fixed field counts, no player identity, timestamps, external data or scene IDs.
    // The shell separately verifies the journal envelope and preserves unknown schema versions.
    internal static class PierSave
    {
        const uint Magic = 0x31525050; // PPR1
        static uint Check(byte[] bytes, int length)
        {
            uint hash = 2166136261;
            for (int i = 0; i < length; i++) hash = unchecked((hash ^ bytes[i]) * 16777619);
            return hash;
        }
        public static byte[] Write(PierState s)
        {
            using var stream = new MemoryStream(384);
            using var writer = new BinaryWriter(stream);
            void Point(Spot p) { writer.Write(p.X); writer.Write(p.Z); }
            void Numbers(params int[] fields) { foreach (int value in fields) writer.Write(value); }
            writer.Write(Magic);
            writer.Write(s.Ticks); writer.Write(s.Remainder);
            Point(s.Chef); Point(s.Facing); Point(s.Porter); Point(s.DashDir);
            Numbers((int)s.RunTo, s.DashLeft, s.DashWait, s.Hand, s.Drinks, s.Cash, s.Served,
                    s.StaffPies, s.Combos, s.BestCombo, s.ComboLeft, s.PaidDrinks, s.Collected,
                    s.StaffHand, s.StaffDelay, s.Chosen, s.Hint, (int)s.Page);
            Numbers(s.Rank); Numbers(s.Stock); Numbers(s.OvenTime);
            foreach (var o in s.Orders) Numbers(o.Remaining, o.Size, o.Cooldown, o.Number);
            writer.Write(s.Seed); writer.Write((int)s.Drop); Point(s.DropAt);
            Numbers(s.DropLife, s.NextDrop, s.SpawnCount); Numbers(s.Power);
            Numbers((int)s.Challenge, s.ChallengeLeft, s.Score, s.Prize);
            Numbers(s.BestTime);
            writer.Write(Check(stream.GetBuffer(), (int)stream.Position));
            return stream.ToArray();
        }
        static void Require(bool ok)
        {
            if (!ok) throw new InvalidDataException("Invalid Pizza Pier checkpoint.");
        }

        public static PierState Read(byte[] payload)
        {
            Require(payload != null && payload.Length >= 8 && payload.Length <= 512);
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
                Require(r.ReadUInt32() == Magic);
                var s = new PierState();
                s.Ticks = r.ReadInt64(); s.Remainder = r.ReadDouble();
                Require(s.Ticks >= 0 && s.Ticks < 1000000000000L && s.Remainder >= 0 && s.Remainder < 1);
                s.Chef = Point(); s.Facing = Point(1.001f, 1.001f); s.Porter = Point(); s.DashDir = Point(1.001f, 1.001f);
                s.RunTo = (Stop)Number(6);
                s.DashLeft = Number(DashTime); s.DashWait = Number(DashPeriod);
                Require(Math.Abs(s.Facing.Length - 1) < .002f && s.DashLeft <= s.DashWait &&
                        (s.DashLeft == 0 || Math.Abs(s.DashDir.Length - 1) < .002f));
                s.Hand = Number(5); s.Drinks = Number(s.Hand); s.Cash = Number(); s.Served = Number();
                s.StaffPies = Number(); s.Combos = Number(11); s.BestCombo = Number(11); s.ComboLeft = Number(ComboWindow);
                s.PaidDrinks = Number(s.Served); s.Collected = Number(); s.StaffHand = Number(3);
                s.StaffDelay = Number(24); s.Chosen = Number(15); s.Hint = Number(1); s.Page = (Page)Number(4);
                for (int i = 0; i < s.Rank.Length; i++) s.Rank[i] = Number(3);
                Require(s.Hand <= s.Capacity && s.StaffHand <= s.Level(Plan.Porter) &&
                        (s.Drinks == 0 || s.Has(Plan.Fizz)) && s.Combos <= s.BestCombo && s.BestCombo <= s.ComboCap &&
                        (s.ComboLeft == 0) == (s.Combos == 0));
                for (int i = 0; i < 2; i++) s.Stock[i] = Number(s.Shelves(i));
                // A speed upgrade can lower the next bake limit mid-cycle.
                for (int i = 0; i < 2; i++) s.OvenTime[i] = Number(108);
                Require(s.Has(Plan.Twin) || (s.Stock[1] == 0 && s.OvenTime[1] == 0 && s.RunTo != Stop.Twin));
                for (int i = 0; i < s.Orders.Length; i++)
                {
                    var o = s.Orders[i];
                    o.Remaining = Number(6); o.Size = Number(i == 0 ? 3 : i == 1 ? 5 : 6);
                    o.Cooldown = Number(i == 0 ? 42 : i == 1 ? 4 * Hz : 9 * Hz);
                    o.Number = Number();
                    if (i == 0 || s.Has(i == 1 ? Plan.Picnic : Plan.Boat))
                        Require(o.Size > 0 && o.Remaining <= o.Size && (o.Remaining == 0) == (o.Cooldown > 0));
                    else Require(o.Size == 0 && o.Remaining == 0 && o.Cooldown == 0 && o.Number == 0 &&
                                 s.RunTo != (i == 1 ? Stop.Picnic : Stop.Boat));
                }
                Require(!s.Won || (s.Orders[1].Number >= PizzaPierGame.TableGoal && s.Orders[2].Number >= PizzaPierGame.BoatGoal &&
                                   s.Served >= PizzaPierGame.LightGoal));
                Require(s.RunTo != Stop.Fizz || (s.Has(Plan.Fizz) && s.Hand > s.Drinks));
                Require(s.RunTo < Stop.Counter || s.Hand > 0);
                Require(s.RunTo != Stop.Oven && s.RunTo != Stop.Twin || s.Hand < s.Capacity);
                s.Seed = r.ReadUInt32(); s.Drop = (Boost)Number(6); s.DropAt = Point();
                s.DropLife = Number(15 * Hz); s.NextDrop = Number(14 * Hz); s.SpawnCount = Number(59999999);
                Require(s.Seed != 0 && (s.Drop == Boost.None) == (s.DropLife == 0) && (s.NextDrop == 0 || s.DropLife == 0));
                for (int i = 0; i < s.Power.Length; i++) s.Power[i] = Number(BoostSeconds[i] * Hz);
                s.Challenge = (Rush)Number(4); s.ChallengeLeft = Number(65 * Hz); s.Score = Number(16); s.Prize = Number(700);
                for (int i = 0; i < s.BestTime.Length; i++) s.BestTime[i] = Number(PizzaPierGame.Races[i].Limit);
                Require(stream.Position == bytes.Length - 4);
                if (s.Challenge == Rush.None)
                {
                    Require(s.Page != Page.Won && s.Page != Page.Missed && s.Prize == 0 && s.ChallengeLeft == 0 && s.Score == 0);
                    Require(s.Page != Page.Festival || s.Won);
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
