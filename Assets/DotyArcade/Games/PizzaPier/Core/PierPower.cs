using static DotyArcade.Games.PizzaPier.PierState;

namespace DotyArcade.Games.PizzaPier
{
    public sealed partial class PizzaPierGame
    {
        // Spread pickups along several playable routes. The first one teaches collection
        // on the way back from the counter. Subsequent groups contain all six prizes.
        static readonly Spot[] Drops = {
            new Spot(.6f, 0), new Spot(-2.5f, -1.68f), new Spot(2.85f, 1.33f),
            new Spot(-2.55f, 1.41f), new Spot(3.45f, -1.55f), new Spot(-.2f, -1.48f),
            new Spot(-1.7f, .27f), new Spot(1.3f, 1.33f)
        };
        void PowerUps()
        {
            if (S.Served == 0) return;
            int gull = S.Level(Plan.Gull);
            if (S.Drop == Boost.None)
            {
                if (S.NextDrop > 0) { S.NextDrop--; return; }
                Spot spot = S.SpawnCount == 0 ? Drops[0] : Drops[S.Roll((uint)Drops.Length)];
                // Stretch the pickup pattern with each rail. Keep the first boost on the oven route.
                S.DropAt = S.ExpansionLevels == 0 ? spot : new Spot(
                    S.Center.X + spot.X * S.Width / (2 * EdgeX),
                    S.SpawnCount == 0 ? 0 : S.Center.Z + spot.Z * S.Depth / (2 * EdgeZ));
                S.Drop = (Boost)(S.SpawnCount % 6);
                S.SpawnCount = (S.SpawnCount + 1) % 60000000;
                S.DropLife = 15 * Hz;
                Emit(ActionKind.Drop, S.DropAt, S.DropAt, BoostName[(int)S.Drop]);
            }
            var near = S.Lead;
            if (Paired && (S.Mate.Position - S.DropAt).Length < (S.Lead.Position - S.DropAt).Length)
                near = S.Mate;
            if ((near.Position - S.DropAt).Length <= .93f + gull * .65f)
            {
                int index = (int)S.Drop;
                string label = BoostName[index];
                if (S.Drop == Boost.Gold)
                {
                    int prize = 100 + 3 * S.CoinValue + 50 * S.Level(Plan.Prize);
                    S.Cash = Add(S.Cash, prize);
                    label += "  +" + prize;
                }
                else S.Power[index] = S.BoostTime(index);
                S.Collected = Add(S.Collected, 1);
                Discover(near, PrizeIds[index], BoostName[index]);
                Award("power-up", near.Seat);
                Emit(ActionKind.Boost, S.DropAt, near.Position, label, index);
                S.DropLife = 0;
                saveDue = true;
            }
            else S.DropLife--;
            if (S.DropLife == 0)
            {
                S.Drop = Boost.None;
                S.NextDrop = (12 - 2 * gull) * Hz + (int)S.Roll(2 * Hz);
            }
        }
    }
}
