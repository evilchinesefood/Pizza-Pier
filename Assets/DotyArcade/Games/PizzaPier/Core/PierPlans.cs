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
        internal static readonly string[] Tabs = { "Kitchen", "Crew", "Pier", "Races" };
        internal static readonly Blueprint[] Plans = {
            new Blueprint("Brick oven", "Bake faster and keep one more pizza ready on the rack.", 44, 240, 850),
            new Blueprint("Twin oven", "Add another pizza pickup spot in the back left. Upgrade for speed and space.", 125, 430, 1250),
            new Blueprint("Basil garden", "Grow fresh basil. Each level adds 3 coins to every pizza you sell.", 90, 450, 1600),
            new Blueprint("Soda bar", "Visit the fountain with pizzas to add a drink to each one. Upgrade for bigger tips.", 160, 560, 1750),
            new Blueprint("Bigger tray", "Carry one extra pizza per level. A taller stack means fewer trips.", 24, 180, 700),
            new Blueprint("Roller skates", "Glide between the oven and your guests. Each level makes you faster.", 60, 290, 960),
            new Blueprint("Pip the waiter", "Pip brings pizzas to the counter, even while you explore. Upgrade his speed and tray.", 310, 940, 2350),
            new Blueprint("Gull buddy", "A flying friend gathers nearby power-ups. Upgrade its reach and shorten the wait between drops.", 215, 760, 1700),
            new Blueprint("Picnic deck", "Serve bigger orders at a seaside table. Upgrade for bigger parties and more coins.", 100, 460, 1550),
            new Blueprint("Boat dock", "Load pizza boats at the front of the pier. Upgrade to sail faster and earn more.", 350, 1120, 2600),
            new Blueprint("Bandstand", "Add live music. Each level lets your delivery streak grow two steps higher.", 280, 880, 1900),
            new Blueprint("Lighthouse", "Light the bay and throw a pizza festival! Each level adds 2 coins per pizza.", 4200, 6800, 9500)
        };
        internal static readonly Challenge[] Races = {
            new Challenge("Lunch rush", "Serve 12 pizzas yourself", 12, 45, 180),
            new Challenge("Soda sprint", "Serve 12 drinks with pizza", 12, 45, 290, Plan.Fizz),
            new Challenge("Picnic party", "Finish 4 picnic orders", 4, 50, 425, Plan.Picnic),
            new Challenge("Regatta", "Send off 4 pizza boats", 4, 65, 700, Plan.Boat)
        };
        internal const int LightGoal = 120, TableGoal = 5, BoatGoal = 3;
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
                for (int i = 0; i < Plans.Length; i++) if (Price(i) > 0) return i;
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
                if (S.Served == 0) return S.Hand == 0 ? "Grab pizzas from the oven" : "Serve the first guest";
                int goal = ShopTarget;
                if (goal >= 0) return S.Cash >= Price(goal) ? "Build   " + Plans[goal].Name : Plans[goal].Name + "   ·   " + Price(goal) + " coins";
                if (S.Orders[1].Number < TableGoal) return $"Finish picnic orders   {S.Orders[1].Number} / {TableGoal}";
                if (S.Orders[2].Number < BoatGoal) return $"Load pizza boats   {S.Orders[2].Number} / {BoatGoal}";
                if (S.Served < LightGoal) return $"Serve pizzas   {S.Served} / {LightGoal}";
                if (S.Medals < 4) return $"Win races   {S.Medals} / 4";
                int built = 0;
                foreach (int level in S.Rank) built += level;
                return built == 36 ? "Pier complete!   Free play" : $"Upgrade the pier   {built} / 36";
            }
        }

        void Menu(InputFrame input, float seconds)
        {
            if (S.Page != Page.Plans)
            {
                if (!input.A && !input.Y) return;
                if (S.Page == Page.Missed && input.A) StartRace(S.Challenge);
                else
                {
                    S.Challenge = Rush.None;
                    S.Score = S.ChallengeLeft = S.Prize = 0;
                    S.Page = Page.Deck;
                    Checkpoint();
                }
                return;
            }
            if (input.Y) { S.Page = Page.Deck; context.Audio.Play(Cue.Cancel); return; }
            int dx = Math.Abs(input.MoveX) >= .55f ? Math.Sign(input.MoveX) : 0;
            int dy = Math.Abs(input.MoveY) >= .55f ? -Math.Sign(input.MoveY) : 0;
            if (Math.Abs(input.MoveX) >= Math.Abs(input.MoveY)) dy = 0;
            else dx = 0;
            int move = dx * 4 + dy;
            if (move != held || (move != 0 && (repeat -= seconds) <= 0))
            {
                repeat = move == held ? .19f : .4f;
                held = move;
                if (move != 0)
                {
                    S.Chosen = ((S.Chosen / 4 + dx + 4) % 4) * 4 + (S.Chosen + dy + 4) % 4;
                    S.Hint = 0;
                    context.Audio.Play(Cue.Move);
                }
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
            S.Page = Page.Deck;
            S.RunTo = Stop.None;
            var plan = (Plan)i;
            if (plan == Plan.Twin && S.Level(plan) == 1) S.Stock[1] = 3;
            if (plan == Plan.Picnic && S.Level(plan) == 1) S.Orders[1].Open(3);
            if (plan == Plan.Boat && S.Level(plan) == 1) S.Orders[2].Open(4);
            if (plan == Plan.Light && S.Level(plan) == 1) S.Page = Page.Festival;
            Emit(S.Page == Page.Festival ? ActionKind.Win : ActionKind.Buy, S.Chef, S.Chef, Plans[i].Name + "  +" + S.Rank[i], i);
            Checkpoint();
        }

        void StartRace(Rush race)
        {
            S.Challenge = race; S.Score = S.Prize = 0;
            S.ChallengeLeft = Races[(int)race].Limit;
            S.Page = Page.Deck;
            S.RunTo = Stop.None;
            Emit(ActionKind.Notice, S.Chef, S.Chef, Races[(int)race].Task);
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
                S.Prize = race.Reward;
                if (S.BestTime[id] == 0 || time < S.BestTime[id]) S.BestTime[id] = time;
                S.Cash = Add(S.Cash, S.Prize);
                S.Page = Page.Won;
                Emit(ActionKind.Win, S.Chef, S.Chef, "+" + S.Prize);
                saveDue = true;
            }
            else if (S.ChallengeLeft == 0)
            {
                S.Page = Page.Missed;
                Emit(ActionKind.Miss, S.Chef, S.Chef);
                saveDue = true;
            }
        }
    }
}
