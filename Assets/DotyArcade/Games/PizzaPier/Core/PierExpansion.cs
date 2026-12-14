using System;

namespace DotyArcade.Games.PizzaPier
{
    // All distances are in deck metres. Each extension moves an outside rail.
    // Interior stations and actors keep their world position while the new boards go in.
    internal sealed partial class PierState
    {
        public static float Extension(Plan plan, int level) => level == 0 ? 0 :
            (plan == Plan.Surf || plan == Plan.Sub ? 3.84f : 3.20f) + .64f * (level - 1);
        public float West => Extension(Plan.Surf, Level(Plan.Surf));
        public float East => Extension(Plan.Sub, Level(Plan.Sub));
        public float North => Extension(Plan.Palms, Level(Plan.Palms));
        public float South => Extension(Plan.Seal, Level(Plan.Seal));
        public float Width => 2 * EdgeX + East + West;
        public float Depth => 2 * EdgeZ + North + South;
        public Spot Center => new Spot((East-West)*.5f, (North-South)*.5f);
        public Spot OnDeck(Spot point) => new Spot(Math.Clamp(point.X, -EdgeX-West, EdgeX+East),
                                                  Math.Clamp(point.Z, -EdgeZ-South, EdgeZ+North));
        public bool Contains(Spot p) => p.X >= -EdgeX-West && p.X <= EdgeX+East &&
                                       p.Z >= -EdgeZ-South && p.Z <= EdgeZ+North;
        public int ExpansionLevels => Level(Plan.Surf)+Level(Plan.Sub)+Level(Plan.Palms)+Level(Plan.Seal);
        public int CoreLevels
        {
            get { int n=0; for(int i=0;i<StandardPlans;i++) n+=Math.Min(3,Rank[i]); return n; }
        }
        public Spot Site(Stop stop)
        {
            switch (stop)
            {
                case Stop.Oven: return At(stop) + new Spot(-West,0);
                case Stop.Counter: return At(stop) + new Spot(East,0);
                case Stop.Twin: case Stop.Fizz: case Stop.Picnic: return At(stop) + new Spot(0,North);
                case Stop.Boat: case Stop.Balloon: case Stop.Scoop: return At(stop) + new Spot(0,-South);
                case Stop.Surf: return new Spot(-4.42f-West, 2.57f+North);
                case Stop.Sub: return new Spot(4.42f+East, -2.57f-South);
                case Stop.Palms: return new Spot(-5-West, 1.82f+North/2);
                case Stop.Seal: return new Spot(5+East, -1.82f-South/2);
                case Stop.SurfDining: return new Spot(-4.52f-.72f*West,-2.57f-South);
                case Stop.SubDining: return new Spot(4.52f+.72f*East,2.57f+North);
                case Stop.PalmDining: return new Spot(5.19f+East,2.2f+North/2);
                case Stop.SealDining: return new Spot(-5.19f-West,-2.2f-South/2);
                default: return default;
            }
        }

        public static Plan HarborPlan(Stop stop) => Plan.Surf + (stop - Stop.Surf);
        public static Stop HarborStop(int order) => Stop.Surf + (order-4);
        public int PartySize(Stop stop) => stop>=Stop.SurfDining ? 2*Level(HarborPlan(stop)) :
            (stop == Stop.Sub || stop == Stop.Seal ? 2 : 1) + Level(HarborPlan(stop));
        public static int MaxWait(Stop stop) => (stop >= Stop.SurfDining ? 9 : stop == Stop.Sub ? 16 : stop == Stop.Seal ? 14 : 12) * Hz;
        public int HarborWait(Stop stop) => MaxWait(stop) * (10-Level(Plan.Ads)) / 10;
        public int HarborTip(Stop stop) => stop>=Stop.SurfDining ? 22+Level(HarborPlan(stop))*8 :
            10 + (stop-Stop.Surf)*4 + Level(HarborPlan(stop))*6;
    }

    public sealed partial class PizzaPierGame
    {
        // Finish a partly served party first. After the first order, service follows
        // the chef's side of the pier so both players can work different sections.
        Stop HarborChoice(Cook cook, bool firstVisit)
        {
            if (S.ExpansionLevels == 0) return Stop.None;
            var other = cook == S.Lead ? S.Mate : S.Lead;
            float best = float.PositiveInfinity;
            Stop choice = Stop.None;
            for (int i = 4; i < S.Orders.Length; ++i)
            {
                Ticket order = S.Orders[i];
                if (!order.Ready) continue;
                var stop = PierState.HarborStop(i);
                if (Paired && other.RunTo == stop) continue;
                // Let a hired server finish a seated party. Manually steering to
                // the table still works and earns the chef's streak and side bonuses.
                if (stop >= Stop.SurfDining && S.Has(Plan.SurfTeam+(stop-Stop.SurfDining))) continue;
                bool partial = order.Remaining < order.Size;
                if (firstVisit && !partial && order.Number > 0) continue;
                float distance = (S.Site(stop)-cook.Position).Length;
                if (partial) distance -= 40;
                else if (order.Number == 0) distance -= 20;
                if (distance < best) { choice = stop; best = distance; }
            }
            return choice;
        }
    }
}
