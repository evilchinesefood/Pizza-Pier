using System;
using static DotyArcade.Games.PizzaPier.PierState;

namespace DotyArcade.Games.PizzaPier
{
    internal sealed class Server
    {
        public Spot Position;
        public int Hand, Delay;
    }
    internal sealed partial class PierState
    {
        public readonly Server[] Runners = { new Server(), new Server(), new Server(), new Server() };
        public int Seating
        {
            get { int n=0; for (int j=0;j<4;j++) n+=2*Level(Plan.SurfDining+j); return n; }
        }
        public int Hired
        {
            get { int n=0; for (int j=0;j<4;j++) if (Has(Plan.SurfTeam+j)) n++; return n; }
        }
        public int Built
        {
            get { int n=0; foreach (var level in Rank) n+=level; return n; }
        }
        // The left and right galley lanes supply staff separately from player racks.
        // Compare round trips from the table. A new cart or twin oven must never
        // pull a server away from a shorter lane on an asymmetric pier.
        public Spot Pantry(int j)
        {
            var table = Site(Stop.SurfDining+j);
            var source = Site(Stop.Oven) + new Spot(.13f, table.Z < 0 ? -1.31f : 1.31f);
            if (Has(Plan.Twin))
            {
                var twin = Site(Stop.Twin) + new Spot(.87f, -.6f);
                if ((twin-table).Length < (source-table).Length) source = twin;
            }
            if (Has(Plan.BakeCart))
            {
                var cart = CartPoint + new Spot(table.X < 0 ? -.57f : .57f, -.64f);
                if ((cart-table).Length < (source-table).Length) source = cart;
            }
            return source;
        }
        public Spot CartPoint => new Spot(Center.X,1.65f+North*.58f);
        public int Batch(int j) => Math.Min(6,Level(Plan.SurfTeam+j)+Level(Plan.BakeCart));
    }

    public sealed partial class PizzaPierGame
    {
        string BusinessRequirement(int choice)
        {
            var plan=(Plan)choice;
            if (plan<Plan.SurfDining) return "";
            if (plan<Plan.BakeCart)
            {
                int needs=choice-4;
                return S.Has((Plan)needs) ? "" : "Build the "+Plans[needs].Name;
            }
            if (plan==Plan.BakeCart) return S.Hired==0 ? "Hire a patio server" : "";
            if (plan!=Plan.Fireworks) return S.Seating==0 ? "Open a dining patio" : "";
            if (!S.Boardwalk) return "Open the carnival";
            if (S.Hired<4) return $"Staff all patios   ·   {S.Hired}/4";
            for (var need=Plan.BakeCart;need<Plan.Fireworks;need++)
                if (!S.Has(need)) return "Build the "+Plans[(int)need].Name;
            return "";
        }

        void StaffRoutes()
        {
            for (int j=0;j<S.Runners.Length;j++)
            {
                int level=S.Level(Plan.SurfTeam+j);
                if (level==0) continue;
                var runner=S.Runners[j];
                if (runner.Delay>0) { runner.Delay--; continue; }
                var table=Stop.SurfDining+j;
                var order=S.Order(table);
                // A chef can beat us to the table. Keep the spare pies and
                // top up the tray while guests eat, ready for the next party.
                int capacity = S.Batch(j);
                bool restock = runner.Hand==0 || !order.Ready;
                if (restock && runner.Hand==capacity) continue;
                Spot target=restock ? S.Pantry(j) : S.Site(table);
                Spot delta=target-runner.Position;
                if (delta.Length>.18f)
                {
                    runner.Position += delta.Unit*((2.6f+level*.82f)/Hz);
                    continue;
                }
                if (restock)
                {
                    runner.Hand=capacity;
                    runner.Delay=90-18*S.Level(Plan.BakeCart)-7*level;
                }
                else
                {
                    Deliver(table,Math.Min(order.Remaining,runner.Hand),null,runner);
                    runner.Delay=22;
                }
            }
        }
    }
}
