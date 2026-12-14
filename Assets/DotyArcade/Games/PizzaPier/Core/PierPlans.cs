using System;
using DotyArcade.Sdk;
using static DotyArcade.Games.PizzaPier.PierState;

namespace DotyArcade.Games.PizzaPier
{
    internal sealed class Blueprint
    {
        public readonly string Name, Description;
        public readonly int[] Costs;
        public Blueprint(string name, string description, params int[] costs)
        {
            Name = name; Description = description; Costs = costs;
        }
    }

    internal sealed class Challenge
    {
        public readonly string Name, Task;
        public readonly int Target, Limit, Reward;
        public readonly Plan Needs;
        public Challenge(string name, string task, int count, int seconds, int reward, Plan needs = Plan.Oven)
        {
            Name = name; Task = task; Target = count; Limit = seconds * Hz; Reward = reward; Needs = needs;
        }
    }

    public sealed partial class PizzaPierGame
    {
        internal static readonly string[] Tabs = { "Kitchen", "Crew", "Pier", "Boardwalk", "Expand", "Dining", "Staff", "Business", "Races" };
        internal static readonly Blueprint[] Plans = {
            new Blueprint("Brick oven", "Bake faster and store more pizzas on the rack.", 44, 240, 850, 2450, 6200, 12500),
            new Blueprint("Twin oven", "Add another pizza pickup spot in the back left. Upgrade for speed and space.", 125, 430, 1250, 2850, 6800, 13400),
            new Blueprint("Basil garden", "Grow fresh basil. Each level adds 3 coins to every pizza you sell.", 90, 450, 1600),
            new Blueprint("Soda bar", "Visit the fountain with pizzas to add a drink to each one. Upgrade for bigger tips.", 160, 560, 1750),
            new Blueprint("Bigger tray", "Carry one extra pizza per level. A taller stack means fewer trips.", 24, 180, 700, 1450, 2800, 4600, 7900, 13000),
            new Blueprint("Roller skates", "Glide between the oven and your guests. Each level makes you faster.", 60, 290, 960, 1650, 3300, 5500, 8700, 15800),
            new Blueprint("Pip the waiter", "Pip brings pizzas to the counter, even while you explore. Upgrade his speed and tray.", 310, 940, 2350),
            new Blueprint("Gull buddy", "A flying friend gathers nearby power-ups. Upgrade its reach and shorten the wait between drops.", 215, 760, 1700),
            new Blueprint("Picnic deck", "Serve bigger orders at a seaside table. Upgrade for bigger parties and more coins.", 100, 460, 1550),
            new Blueprint("Boat dock", "Load pizza boats at the front of the pier. Upgrade to sail faster and earn more.", 350, 1120, 2600),
            new Blueprint("Bandstand", "Add live music. Each level lets your delivery streak grow two steps higher.", 280, 880, 1900),
            new Blueprint("Lighthouse", "Light the bay and throw a pizza festival! Each level adds 2 coins per pizza.", 4200, 6800, 9500),
            new Blueprint("Gelato cart", "Visit the pink cart with pizzas for extra tips. Upgrade for 6 more coins per scoop.", 950, 2400, 4900),
            new Blueprint("Balloon post", "Send pizza by air from the front left. Drinks boost the tips. Upgrade for bigger, faster flights.", 1400, 3200, 5800),
            new Blueprint("Prize machine", "Add 4 seconds to every power-up and 50 coins to each treasure chest per level.", 1150, 2850, 5100),
            new Blueprint("Ferris wheel", "Open the carnival! The wheel adds 25% to all sales per level and lights up the night.", 5800, 8900, 12200),
            new Blueprint("Surf shop", "Widen the west side for surfers. Earn 20 more per pizza with Hot wheels.", 140, 640, 2100),
            new Blueprint("Submarine", "Widen the east side. Pack pizza for the yellow submarine and watch it dive.", 270, 970, 3150),
            new Blueprint("Palm cafe", "Extend the back rail. Serve a tropical lunch with 25 extra coins per soda.", 410, 1650, 4100),
            new Blueprint("Seal pool", "Extend the front rail. The seal pays 32 extra coins for every scoop of gelato.", 550, 1980, 4900),
            new Blueprint("Surf patio", "Seat surfers opposite the shop. Each level adds two seats and pays more per pizza.", 730, 2250, 5700),
            new Blueprint("Dock patio", "Seat the submarine crew at the back. Add two seats and bigger tips per level.", 920, 2650, 6300),
            new Blueprint("Palm patio", "Open a tropical dining terrace opposite the cafe. Add two seats per level.", 1100, 3050, 6900),
            new Blueprint("Pool patio", "Host seal fans opposite the pool. Add two seats and bigger tips per level.", 1250, 3550, 7500),
            new Blueprint("Bean", "Hire Bean to serve the Surf patio. Upgrade for faster trips and an extra pizza per trip.", 1350, 4150, 9100),
            new Blueprint("Coco", "Hire Coco to serve the Dock patio. Upgrade for faster trips and a bigger tray.", 1450, 4800, 9800),
            new Blueprint("Bao", "Hire Bao to serve the Palm patio. Upgrade for faster trips and a bigger tray.", 1650, 5250, 10500),
            new Blueprint("Rusty", "Hire Rusty to serve the Pool patio. Upgrade for faster trips and a bigger tray.", 1850, 5700, 11200),
            new Blueprint("Catering cart", "Servers use the closest oven or cart. Each level cooks faster and adds one pizza per trip.", 2700, 7600, 16900),
            new Blueprint("Tip jar", "Earn 15 extra coins per level whenever you or a helper finish an order.", 2150, 7200, 14500),
            new Blueprint("Billboard", "Attract more customers. Harbor and patio parties return 10% sooner per level.", 2950, 8800, 20200),
            new Blueprint("Fireworks", "Throw a show across the bay. Each level adds 10% to every sale, including staff sales.", 17000, 32500, 55000)
        };
        internal static readonly Challenge[] Races = {
            new Challenge("Lunch rush", "Serve 12 pizzas yourself", 12, 45, 180),
            new Challenge("Soda sprint", "Serve 12 drinks with pizza", 12, 45, 290, Plan.Fizz),
            new Challenge("Picnic party", "Finish 4 picnic orders", 4, 50, 425, Plan.Picnic),
            new Challenge("Regatta", "Send off 4 pizza boats", 4, 65, 700, Plan.Boat)
        };
        internal const int LightGoal = 120, TableGoal = 5, BoatGoal = 3, DessertGoal = 12, BalloonGoal = 4;
        internal static int Choices => Plans.Length + Races.Length;
        internal static int TotalUpgrades
        {
            get { int total=0; foreach (var p in Plans) total+=p.Costs.Length; return total; }
        }

        internal int Price(int choice)
        {
            var list = Plans[choice].Costs;
            int level = S.Rank[choice];
            return level == list.Length ? 0 : list[level];
        }
        internal string Requirement(int choice)
        {
            if (choice >= Plans.Length)
            {
                var race = Races[choice - Plans.Length];
                return race.Needs != Plan.Oven && !S.Has(race.Needs) ? "Build the " + Plans[(int)race.Needs].Name : "";
            }
            if (choice >= StandardPlans) return BusinessRequirement(choice);
            if (choice >= (int)Plan.Gelato && !S.Won) return "Light the lighthouse";
            if (choice == (int)Plan.Ferris)
            {
                if (!S.Has(Plan.Gelato)) return "Build the Gelato cart";
                if (S.Desserts < DessertGoal) return $"Serve gelato  ·  {S.Desserts}/{DessertGoal}";
                if (!S.Has(Plan.Balloon)) return "Build the Balloon post";
                if (S.Orders[3].Number < BalloonGoal) return $"Send balloons  ·  {S.Orders[3].Number}/{BalloonGoal}";
                if (!S.Has(Plan.Prize)) return "Build the Prize machine";
                if (S.Medals < 4) return $"Win each race  ·  {S.Medals}/4";
            }
            if (choice != (int)Plan.Light) return "";
            if (!S.Has(Plan.Picnic)) return "Build the Picnic deck";
            if (S.Orders[1].Number < TableGoal) return $"Finish {TableGoal} picnics  ·  {S.Orders[1].Number}/{TableGoal}";
            if (!S.Has(Plan.Boat)) return "Build the Boat dock";
            if (S.Orders[2].Number < BoatGoal) return $"Send {BoatGoal} boats  ·  {S.Orders[2].Number}/{BoatGoal}";
            if (S.Served < LightGoal) return $"Serve {LightGoal} pies  ·  {S.Served}/{LightGoal}";
            return "";
        }

        int ShopTarget
        {
            get
            {
                if (S.Served == 0 || S.Challenge != Rush.None) return -1;
                if (S.Won)
                {
                    if (!S.Has(Plan.Gelato)) return (int)Plan.Gelato;
                    if (!S.Has(Plan.Balloon)) return (int)Plan.Balloon;
                    if (!S.Has(Plan.Prize)) return (int)Plan.Prize;
                    if (!S.Has(Plan.Fizz)) return (int)Plan.Fizz;
                    if (!S.Boardwalk && Requirement((int)Plan.Ferris) == "") return (int)Plan.Ferris;
                    return -1;
                }
                if (!S.Has(Plan.Tray)) return (int)Plan.Tray;
                if (!S.Has(Plan.Oven)) return (int)Plan.Oven;
                if (!S.Has(Plan.Picnic)) return (int)Plan.Picnic;
                if (S.Orders[1].Number >= TableGoal && !S.Has(Plan.Boat)) return (int)Plan.Boat;
                if (!S.Won && S.Served >= LightGoal && Requirement((int)Plan.Light) == "") return (int)Plan.Light;
                return -1;
            }
        }
        internal bool ReadyGoal => ShopTarget >= 0 && S.Cash >= Price(ShopTarget);

        internal int Recommended
        {
            get
            {
                if (ReadyGoal) return ShopTarget;
                if (S.Won)
                {
                    if (ShopTarget >= 0) return ShopTarget;
                    for (int i = 0; i < Races.Length; i++)
                        if (S.BestTime[i] == 0 && Requirement(Plans.Length + i) == "") return Plans.Length + i;
                }
                if (!S.Has(Plan.Tray)) return (int)Plan.Tray;
                if (!S.Has(Plan.Oven)) return (int)Plan.Oven;
                if (!S.Has(Plan.Picnic)) return (int)Plan.Picnic;
                if (!S.Has(Plan.Basil)) return (int)Plan.Basil;
                if (!S.Has(Plan.Fizz)) return (int)Plan.Fizz;
                if (!S.Has(Plan.Boat)) return (int)Plan.Boat;
                if (S.Served >= LightGoal && !S.Won && Requirement((int)Plan.Light) == "") return (int)Plan.Light;
                if (!S.Has(Plan.Porter)) return (int)Plan.Porter;
                if (!S.Has(Plan.Wheels)) return (int)Plan.Wheels;
                if (!S.Has(Plan.Twin)) return (int)Plan.Twin;
                if (!S.Has(Plan.Gull)) return (int)Plan.Gull;
                if (!S.Has(Plan.Band)) return (int)Plan.Band;
                if (!S.Won) return (int)Plan.Light;
                // Give each new district and crew member a turn before recommending
                // another costly tier. None is required for the original carnival.
                for (int i=0;i<StandardPlans;i++) if (S.Rank[i]<3) return i;
                int next=-1;
                for (int i=0;i<Plans.Length;i++)
                {
                    if (Price(i)==0 || Requirement(i)!="") continue;
                    if (next<0 || Price(i)<Price(next)) next=i;
                }
                if (next>=0) return next;
                return Plans.Length;
            }
        }

        internal string Goal
        {
            get
            {
                if (S.Challenge != Rush.None)
                {
                    var race = Races[(int)S.Challenge];
                    return $"{race.Name}   {S.Score}/{race.Target}   ·   {MinSec(S.ChallengeLeft)}s";
                }
                if (S.Served == 0) return S.Lead.Hand == 0 && (!Paired || S.Mate.Hand == 0) ? "Grab pizzas from the oven" : "Serve the first guest";
                int goal = ShopTarget;
                if (goal >= 0) return S.Cash >= Price(goal) ? "Build   " + Plans[goal].Name : Plans[goal].Name + "   ·   " + Price(goal) + " coins";
                if (S.Orders[1].Number < TableGoal) return $"Finish picnic orders   {S.Orders[1].Number} / {TableGoal}";
                if (S.Orders[2].Number < BoatGoal) return $"Load pizza boats   {S.Orders[2].Number} / {BoatGoal}";
                if (S.Served < LightGoal) return $"Serve pizzas   {S.Served} / {LightGoal}";
                if (!S.Won) return "Light the lighthouse";
                if (S.Desserts < DessertGoal) return $"Serve gelato   {S.Desserts} / {DessertGoal}";
                if (S.Orders[3].Number < BalloonGoal) return $"Launch balloons   {S.Orders[3].Number} / {BalloonGoal}";
                if (S.Medals < 4) return $"Win races   {S.Medals} / 4";
                if (S.CoreLevels < StandardPlans*3) return $"Upgrade the pier   {S.CoreLevels} / {StandardPlans*3}";
                if (S.Built==TotalUpgrades) return "Pier complete!   Free play";
                if (S.ExpansionLevels==0 && S.CoreLevels==S.Built) return "Free play   ·   Try Expand";
                int next=Recommended;
                if (next<Plans.Length && Price(next)<=S.Cash) return "Build   "+Plans[next].Name;
                return $"Grow the business   {S.Built} / {TotalUpgrades}";
            }
        }

        void MovePlan(int dx, int dy)
        {
            S.Chosen = ((S.Chosen / 4 + dx + Tabs.Length) % Tabs.Length) * 4 + (S.Chosen + dy + 4) % 4;
            S.Hint = 0;
            context.Audio.Play(Cue.Move);
        }

        void Menu(InputFrame input, float seconds)
        {
            if (S.Page != Page.Plans)
            {
                if (!input.A && !input.Y && !input.B) return;
                if (S.Page == Page.Missed && input.A && !input.B) StartRace(S.Challenge);
                else
                {
                    S.Challenge = Rush.None;
                    S.Score = S.ChallengeLeft = S.Prize = 0;
                    S.Page = Page.Deck;
                    Checkpoint();
                }
                return;
            }
            if (input.B || input.Y || input.Select) { S.Page = Page.Deck; context.Audio.Play(Cue.Cancel); return; }
            int dx = Math.Abs(input.MoveX) >= .55f ? Math.Sign(input.MoveX) : 0;
            int dy = Math.Abs(input.MoveY) >= .55f ? -Math.Sign(input.MoveY) : 0;
            if (Math.Abs(input.MoveX) >= Math.Abs(input.MoveY)) dy = 0;
            else dx = 0;
            int move = dx * 4 + dy;
            // A bumper takes priority over confirm and restarts the repeat delay on a held stick.
            if (input.LeftBumper || input.RightBumper)
            {
                held = move; repeat = .4f;
                if (input.LeftBumper != input.RightBumper) MovePlan(input.LeftBumper ? -1 : 1, 0);
                return;
            }
            if (move != held || (move != 0 && (repeat -= seconds) <= 0))
            {
                repeat = move == held ? .19f : .4f;
                held = move;
                if (move != 0) MovePlan(dx, dy);
            }
            if (!input.A) return;
            int i = S.Chosen;
            if (Requirement(i) != "" || (i < Plans.Length && (Price(i) == 0 || S.Cash < Price(i))))
            {
                S.Hint = 1;
                context.Audio.Play(Cue.Notice);
                return;
            }
            if (i >= Plans.Length) { StartRace((Rush)(i - Plans.Length)); return; }
            S.Cash -= Price(i);
            S.Rank[i]++;
            // Keep the exact tab and row open, including on the last tier. Only
            // starting a race or explicitly going back leaves the shop.
            S.Hint = 0;
            var plan = (Plan)i;
            if (plan == Plan.Twin && S.Level(plan) == 1) S.Stock[1] = 3;
            if (plan == Plan.Picnic && S.Level(plan) == 1) S.Orders[1].Open(3);
            if (plan == Plan.Boat && S.Level(plan) == 1) S.Orders[2].Open(4);
            if (plan == Plan.Balloon && S.Level(plan) == 1) S.Orders[3].Open(2);
            if (i >= StandardPlans && plan < Plan.SurfTeam)
            {
                Stop stop = Stop.Surf + (i - StandardPlans);
                var party = S.Order(stop);
                // A shopping spree can grow a new group. Preserve every pizza already served
                // and leave departed visitors on their original return timer.
                if (party.Cooldown == 0 && party.Remaining == party.Size)
                    party.Open(S.PartySize(stop));
            }
            if (plan>=Plan.SurfTeam && plan<=Plan.SealTeam && S.Rank[i]==1)
            {
                int j=plan-Plan.SurfTeam;
                S.Runners[j].Position=S.Pantry(j);
            }
            bool milestone = (plan == Plan.Light || plan == Plan.Ferris || plan == Plan.Fireworks) && S.Rank[i] == 1;
            RewardBuild(plan);
            Emit(milestone ? ActionKind.Win : ActionKind.Buy, S.Lead.Position, S.Lead.Position,
                 Plans[i].Name + "  ·  Level " + S.Rank[i], i);
            Checkpoint();
        }

        void StartRace(Rush race)
        {
            S.Challenge = race; S.Score = S.Prize = 0;
            S.ChallengeLeft = Races[(int)race].Limit;
            S.Page = Page.Deck;
            S.Lead.RunTo = Stop.None;
            if (Paired) S.Mate.RunTo = Stop.None;
            Emit(ActionKind.Notice, S.Lead.Position, S.Lead.Position, Races[(int)race].Task);
            Checkpoint();
        }
        void RaceClock(bool advance = true)
        {
            if (S.Challenge == Rush.None) return;
            int id = (int)S.Challenge;
            var race = Races[id];
            if (advance) S.ChallengeLeft--;
            if (S.Score >= race.Target)
            {
                int time = Math.Max(1, race.Limit - S.ChallengeLeft);
                S.Score = race.Target;
                S.Prize = race.Reward;
                if (S.BestTime[id] == 0 || time < S.BestTime[id]) S.BestTime[id] = time;
                S.Cash = Add(S.Cash, S.Prize);
                S.Page = Page.Won;
                TeamAward("race-day");
                if (S.Medals == Races.Length) TeamAward("grand-tour");
                Emit(ActionKind.Win, S.Lead.Position, S.Lead.Position, "+" + S.Prize);
                saveDue = true;
            }
            else if (S.ChallengeLeft == 0)
            {
                S.Page = Page.Missed;
                Emit(ActionKind.Miss, S.Lead.Position, S.Lead.Position);
                saveDue = true;
            }
        }
    }
}
