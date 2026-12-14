using DotyArcade.Runtime.UI;
using UnityEngine;
using static DotyArcade.Games.PizzaPier.PizzaPierGame;
using static DotyArcade.Games.PizzaPier.PierState;
using static DotyArcade.Runtime.UI.Ink;

namespace DotyArcade.Games.PizzaPier
{
    internal sealed partial class PierHud
    {
        void PlansBoard()
        {
            int chosen = S.Chosen, tab = chosen / 4;
            bool races = chosen >= Plans.Length;
            Panel(103,82,900,907,53,Blue,12);
            p.Box(114,93,878,885,44,Cream);
            p.Box(114,93,878,113,43,Coral); p.Box(114,151,878,59,0,Coral);
            for (int j=0;j<15;j++)
                p.Box(114+58.53f*j,187,58.7f,68,29,j%2==0 ? Coral : Cream);
            Text("Pier plans",157,95,422,93,70,Cream,Align.Left);
            p.Box(626,111,326,67,34,Blue);
            Coin(670,144,24);
            Text(S.Cash.ToString("N0"),710,111,212,63,41,Lemon,Align.Left);
            for(int j=0;j<Tabs.Length;j++)
            {
                float x = 152+(j%3)*271, y = 271+(j/3)*60;
                bool hot = j == tab;
                p.Box(x,y,258,54,24,hot ? Blue : C(0xf1dfbe));
                Text(Tabs[j],x+10,y,238,51,34,hot ? White : Blue);
            }
            for (int j=0;j<4;j++)
            {
                int i = tab*4+j;
                float y = 464+j*100;
                bool focus = i == chosen;
                if (focus)
                {
                    p.Box(144,y-6,817,97,29,Blue);
                    p.Box(150,y,805,85,24,Lemon);
                    p.Triangle(184,y+43,29,23,Blue,90);
                }
                else p.Box(150,y,805,85,24,C(0xf6eacf));
                Text(races ? Races[j].Name : Plans[i].Name,220,y+2,369,81,40,focus ? Blue : Teal,Align.Left);
                if (races)
                {
                    bool done = S.BestTime[j]>0;
                    if (done) p.Star(664,y+46,46,Coral);
                    Text(done ? (S.BestTime[j]/60f).ToString("0.0")+"s best" : MinSec(Races[j].Limit)+"s",
                         716,y+1,204,82,35,Blue,Align.Right);
                    continue;
                }
                int cap = Plans[i].Costs.Length;
                if (cap>3)
                {
                    bool complete=S.Rank[i]==cap;
                    p.Box(577,y+17,148,52,24,complete ? Coral : C(0xfff9e7));
                    p.Star(607,y+43,34,complete ? Lemon : Coral);
                    Text(S.Rank[i]+" / "+cap,632,y+17,78,50,29,complete ? Cream : Blue);
                }
                else for (int k=0;k<cap;k++)
                {
                    bool justBought = focus && stage.Receipt>0 && !game.Reduced && S.Rank[i]==k+1;
                    float pulse = justBought ? 10*Mathf.Abs(Mathf.Sin(stage.Receipt*6)) : 0;
                    p.Star(613+k*42,y+43,36+pulse,S.Rank[i]>k ? Coral : C(0xc4ae84));
                }
                int price = game.Price(i);
                if (price>0) Coin(775,y+45,19);
                Text(price>0 ? price.ToString("N0") : "Max",804,y+1,118,82,35,Blue,Align.Right);
            }
            Key(201,915,B,C(0xffa1a5));
            Text("Back to pier",259,874,218,77,32,Blue,Align.Left);
            if (game.ShowButtonHints)
                Text(game.Keyboard ? "Q / E    Tabs        Up / down    Choose" : "LB / RB    Tabs        Up / down    Choose",
                     478,874,455,77,30,Teal,Align.Right);
            else
                Text(game.Paired ? "1P chooses" : S.Built+" / "+TotalUpgrades+" upgrades",
                     534,874,383,77,32,Teal,Align.Right);
            PlanDetails(chosen,races);
        }

        static readonly string[] Directions = { "West", "East", "Back", "Front" };
        string ExpansionSize(int chosen, bool max)
        {
            var plan = (Plan)chosen;
            int level = S.Level(plan);
            float add = max ? 0 : Extension(plan,level+1) - Extension(plan,level);
            float width = S.Width + (plan<=Plan.Sub ? add : 0);
            float depth = S.Depth + (plan>Plan.Sub ? add : 0);
            return Directions[chosen-StandardPlans]+"   ·   "+width.ToString("0.0")+" × "+depth.ToString("0.0")+" m";
        }
        void PlanDetails(int chosen, bool race)
        {
            string need = game.Requirement(chosen);
            int price = race ? 0 : game.Price(chosen);
            bool max = !race && price == 0, enough = S.Cash>=price;
            string title, body, action, banner;
            if (race)
            {
                var target = Races[chosen%4];
                title = target.Name;
                banner = target.Reward+" bonus coins";
                body = target.Task + " in " + MinSec(target.Limit) + " seconds. Keep what you earn, even if time runs out.";
                action = "Start race";
            }
            else
            {
                var plan=(Plan)chosen;
                bool expand = plan>=Plan.Surf && plan<=Plan.Seal;
                int level = S.Rank[chosen];
                title = Plans[chosen].Name;
                banner = expand ? ExpansionSize(chosen,max) : max ? "Fully upgraded" : level==0 ? "New on the pier" : "Next up   ·   Level "+(level+1);
                body = Plans[chosen].Description;
                int next=max ? level : level+1;
                if (plan==Plan.Tray) banner="Carry "+(2+next)+" pizzas";
                if (plan==Plan.Wheels) banner="Speed   ·   "+(4.75f+.7f*next).ToString("0.0")+" m/s";
                if (plan==Plan.Oven || plan==Plan.Twin) banner="Rack for "+(2+next+Mathf.Max(0,next-3))+" pizzas";
                if (plan>=Plan.SurfDining && plan<=Plan.SealDining)
                    banner=(2*next)+" seats   ·   "+(S.Seating+2*(next-level))+" across patios";
                if (plan>=Plan.SurfTeam && plan<=Plan.SealTeam)
                {
                    banner=(max ? "Tray" : "Next tray")+"   ·   "+(next+S.Level(Plan.BakeCart))+" per trip";
                    if (level>0)
                    {
                        int j=plan-Plan.SurfTeam;
                        var patio=Plans[(int)Plan.SurfDining+j].Name;
                        int parties=S.Order(Stop.SurfDining+j).Number;
                        body=$"{title} serves the {patio}. " + (max ? "Top speed!" : "Upgrade for faster trips.") +
                             $"\nParties served here   ·   {parties:N0}";
                    }
                }
                if (plan==Plan.BakeCart) banner=S.Hired+" / 4 patio servers";
                if (plan==Plan.Tips)
                {
                    banner="+"+(15*next)+" per order";
                    if (S.StaffPies>0)
                        body=$"Earn 15 more per level on every finished order.\nPizzas sold by staff   ·   {S.StaffPies:N0}";
                }
                if (plan==Plan.Ads) banner=(10*next)+"% faster returns";
                if (plan==Plan.Fireworks) banner="+"+(10*next)+"% on every sale";
                action = max ? "Fully upgraded" : !enough ? "Need "+(price-S.Cash).ToString("N0")+" more coins" :
                         (expand ? "Expand for " : level==0 && plan>=Plan.SurfTeam && plan<=Plan.SealTeam ? "Hire for " :
                             level==0 ? "Build for " : "Upgrade for ")+price.ToString("N0");
                if (stage.Receipt>0 && S.Hint==0)
                {
                    bool hired=plan>=Plan.SurfTeam && plan<=Plan.SealTeam && level==1;
                    banner = (expand ? "Pier expanded!" : hired ? "Hired!" : level==1 ? "Built!" : "Upgraded!")+"   ·   Level "+level;
                    if (stage.Milestone)
                    {
                        banner = plan==Plan.Light ? "The bay is glowing!" : plan==Plan.Ferris ? "Carnival night!" : "Showtime!";
                        body = plan==Plan.Light ? "The Boardwalk is open! Try gelato and send pizzas by balloon." :
                            plan==Plan.Ferris ? "The wheel is spinning! Every sale now earns 25% more." :
                            "Your crew is celebrating! Look for the party float beside the lighthouse.";
                    }
                    if (S.Built==TotalUpgrades) banner="All "+TotalUpgrades+" upgrades!";
                }
            }
            bool purchased = stage.Receipt>0 && S.Hint==0;
            Panel(1149,62,534,77,38,purchased ? Mint : Blue);
            if (purchased)
            {
                p.Star(1150,99,63,Lemon,-16);
                p.Star(1682,99,63,Lemon,16);
            }
            Text(banner,1180,63,472,71,40,purchased ? Blue : Lemon);
            Panel(1044,664,752,325,42,Blue,11);
            Text(title,1080,676,680,68,49,Lemon);
            p.Label(body,1091,752,658,113,34,Cream,Align.Center,false,wrap:true);
            bool can = need=="" && enough && !max;
            p.Box(1112,883,616,76,35,can ? Mint : max ? Lemon : S.Hint>0 ? C(0xffad8a) : C(0xd1e3df));
            if (can) Key(1194,923,A,White);
            Text(need==""?action:need,can?1247:1140,884,can?421:560,71,37,Blue);
        }

        void Result()
        {
            bool final = S.Page == Page.Festival, carnival = S.Page == Page.Parade, won = S.Page != Page.Missed;
            string heading = carnival ? "Carnival night!" : final ? "The bay is glowing!" : won ? "Race won!" : "Time's up!";
            string display = carnival ? $"{S.Desserts} gelatos   ·   {S.Orders[3].Number} balloons" :
                final ? S.Served + " pizzas served" :
                S.Score + " / " + Races[(int)S.Challenge].Target + "   ·   " + Races[(int)S.Challenge].Name;
            string extra = carnival ? "All four medals and a spinning wheel! Your visitors now pay 25% more." :
                final ? "Your lighthouse is lit. Open the Boardwalk tab for gelato and balloon deliveries!" :
                won ? $"+{S.Prize} coins    ·    {(Races[(int)S.Challenge].Limit-S.ChallengeLeft)/60f:0.0}s" :
                "You keep your coins and upgrades. Try another round!";
            Panel(406,199,1108,679,63,Blue,16);
            p.Box(418,211,1084,655,51,Cream);
            if (won)
            {
                for(int i = -1; i <= 1; i++)
                {
                    p.Star(960+i*104,310+Mathf.Abs(i)*17,i==0?119:83,C(0xfba326),i*15);
                    p.Star(960+i*104,304+Mathf.Abs(i)*17,i==0?109:73,Lemon,i*15);
                }
            }
            else
            {
                p.Box(945,254,30,29,8,Blue);
                p.Circle(960,319,57,Blue);
                p.Circle(960,319,47,White);
                p.Arc(960,319,39,6,Coral,0,292);
                p.Box(960,303,7,36,3,Blue);
                p.Box(972,325,8,28,4,Blue,119);
                p.Circle(960,319,7,Blue);
            }
            Text(heading,462,380,996,113,79,Blue);
            Text(display,471,497,978,70,48,Teal);
            p.Label(extra,551,573,818,105,38,Blue,Align.Center,wrap:true);
            if (won)
            {
                p.Box(687,713,546,99,46,Teal);
                Key(771,765,A,Mint); Text(carnival ? "Free play" : "Keep playing",851,718,317,83,42,White);
            }
            else
            {
                Key(642,767,A,Mint); Text("Retry",711,722,189,81,41,Blue);
                Key(1005,767,B,C(0xffa1a5)); Text("Back to pier",1062,722,292,81,41,Blue);
            }
        }
    }
}
