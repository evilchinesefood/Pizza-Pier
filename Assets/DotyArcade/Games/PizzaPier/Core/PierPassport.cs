using System.Collections.Generic;

namespace DotyArcade.Games.PizzaPier
{
    public sealed partial class PizzaPierGame
    {
        // Keys describe the event, never the profile. Scope the cache to this launch so a
        // different helper can earn their own discoveries in the very same kitchen.
        readonly HashSet<(int seat, string id)> reported = new HashSet<(int, string)>();
        static readonly string[] PrizeIds = { "hot-wheels", "double-coins", "endless-pies", "soda-splash", "sky-toss", "treasure" };
        static readonly string[] Faces = { "penguin", "bunny", "bear", "panda", "fox", "seal" };
        static readonly string[] Visitors = { "Poppy the penguin", "Bean the bunny", "Coco the bear",
            "Bao the panda", "Rusty the fox", "Sunny the seal" };

        void Award(string id, int seat)
        {
            if (reported.Add((seat, id))) context.Passport.Unlock(id, seat);
        }
        void TeamAward(string id)
        {
            Award(id, 0);
            if (Paired) Award(id, 1);
        }
        void Discover(Cook cook, string id, string name)
        {
            if (reported.Add((cook.Seat, id))) context.Passport.Discover(id, name, cook.Seat);
        }
        void RewardDelivery(Cook cook, Stop stop, Ticket order, int scoops)
        {
            Award("first-slice", cook.Seat);
            if (S.Combos >= 5) Award("five-in-a-row", cook.Seat);
            if (scoops > 0) Award("sweet-tooth", cook.Seat);
            if (stop == Stop.Counter)
            {
                int index = (order.Number - (order.Remaining == 0 ? 1 : 0)) % Faces.Length;
                Discover(cook, Faces[index], Visitors[index]);
            }
            else if (order.Remaining == 0)
            {
                if (stop == Stop.Boat) Award("all-aboard", cook.Seat);
                else if (stop == Stop.Balloon) Award("air-mail", cook.Seat);
                else if (stop == Stop.Picnic) Award("picnic-party", cook.Seat);
                else if (stop == Stop.Surf) Discover(cook, "surf-shop", "Surf shop");
                else if (stop == Stop.Sub) Discover(cook, "yellow-sub", "Yellow submarine");
                else if (stop == Stop.Palms) Discover(cook, "palm-cafe", "Palm cafe");
                else if (stop == Stop.Seal) Discover(cook, "seal-pool", "Seal pool");
                else if (stop >= Stop.SurfDining) Discover(cook, "patio-"+(stop-Stop.SurfDining+1), Plans[(int)PierState.HarborPlan(stop)].Name);
            }
        }
        void RewardBuild(Plan plan)
        {
            Award("first-build", 0);
            if (plan == Plan.Porter || plan == Plan.Gull) Award("hiring-day", 0);
            if (plan == Plan.Light) TeamAward("beacon");
            if (plan == Plan.Ferris) TeamAward("carnival");
            if (plan >= Plan.Surf && plan <= Plan.Seal)
            {
                TeamAward("landmark");
                if (S.ExpansionLevels == PierState.Extensions*3) TeamAward("harbor-master");
            }
            if (plan>=Plan.SurfDining && plan<=Plan.SealDining) TeamAward("dining-room");
            if (plan>=Plan.SurfTeam && plan<=Plan.SealTeam && S.Hired==4) TeamAward("dream-team");
            if (plan==Plan.Fireworks) TeamAward("fireworks");
            if (plan<Plan.Surf && S.CoreLevels==PierState.StandardPlans*3) TeamAward("full-pier");
            if (S.Built==TotalUpgrades) TeamAward("empire");
        }
    }
}
