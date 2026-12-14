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
            Panel(194,104,1532,871,55,Blue,14);
            p.Box(207,117,1506,845,44,Cream);
            p.Box(207,117,1506,143,44,Coral); p.Box(207,203,1506,60,0,Coral);
            for (int j = 0; j < 22; j++)
                p.Box(207+68.45f*j,211,68.55f,79,34,j%2 == 0 ? Coral : Cream);
            Text(game.Paired ? "Pier plans   ·   1P chooses" : "Pier plans",279,130,942,95,71,Cream,Align.Left);
            p.Box(1304,146,338,75,36,Blue); Coin(1354,181,26);
            Text(S.Cash.ToString("N0"),1398,147,217,68,42,Lemon,Align.Left);
            for(int j = 0; j < Tabs.Length; j++)
            {
                float x = 269+j*278;
                bool hot = j == tab;
                p.Box(x,312,266,78,31,hot ? Blue : C(0xf1dfbe));
                Text(Tabs[j],x+10,312,246,73,39,hot ? White : Blue);
            }
            for(int j = 0; j < 4; j++)
            {
                int i = tab * 4 + j;
                float y = 416+j*103;
                bool selected = i==chosen;
                var color = selected ? Blue : Teal;
                if (selected)
                {
                    p.Box(260,y-6,772,99,29,Blue);
                    p.Box(266,y,760,87,23,Lemon);
                    p.Triangle(302,y+43,31,26,Blue,90);
                }
                else p.Box(267,y,758,87,23,C(0xf6eacf));
                Text(races ? Races[j].Name : Plans[i].Name,337,y+1,348,80,38,color,Align.Left);
                if (races)
                {
                    bool done = S.BestTime[j] > 0;
                    if (done) p.Star(737,y+44,46,Coral);
                    Text(done ? (S.BestTime[j]/60f).ToString("0.0") + "s best" : MinSec(Races[j].Limit)+"s",
                         787,y,210,82,32,Blue,Align.Right);
                }
                else
                {
                    for(int k = 0; k < 3; k++)
                        p.Star(710+k*38,y+44,34,S.Rank[i]>k ? Coral : C(0xc4ae84));
                    if (game.Price(i)>0) Coin(858,y+43,18);
                    Text(game.Price(i)>0 ? game.Price(i).ToString() : "Max",880,y,111,83,34,Blue,Align.Right);
                }
            }
            p.Box(1059,415,591,399,35,Blue);
            string need = game.Requirement(chosen);
            bool max = !races && game.Price(chosen) == 0;
            bool enough = races || S.Cash >= game.Price(chosen);
            string title, body, action;
            if (races)
            {
                var race = Races[chosen%4];
                title = race.Reward + " bonus coins";
                body = race.Task + " in " + MinSec(race.Limit) + " seconds. Keep what you earn, even if time runs out.";
                action = "Start race";
            }
            else
            {
                title = max ? "Fully upgraded" : S.Rank[chosen] == 0 ? "New on the pier" : "Level " + (S.Rank[chosen]+1);
                body = Plans[chosen].Description;
                action = max ? "All done!" : !enough ? "Need "+(game.Price(chosen)-S.Cash)+" more coins" :
                         S.Rank[chosen]==0 ? "Build for "+game.Price(chosen) : "Upgrade for "+game.Price(chosen);
            }
            Text(title,1100,445,509,65,44,Lemon);
            p.Label(body,1114,521,480,165,35,Cream,Align.Center,false,wrap:true);
            bool can = need=="" && enough && !max;
            p.Box(1099,706,510,75,31,can ? Mint : S.Hint>0 ? C(0xf39777) : C(0xbbd4d3));
            if (can) Key(1160,745,A,White);
            Text(need==""?action:need,can?1210:1115,707,can?374:476,71,34,Blue);
            Key(342,889,"Y",Lemon); Text("Back to pier",393,845,264,82,33,Blue,Align.Left);
            Text("Left / right    Change tab",682,845,460,82,32,Blue);
            Text("Up / down    Choose",1216,845,374,82,32,Blue);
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
                Key(1005,767,"Y",Lemon); Text("Back to pier",1062,722,292,81,41,Blue);
            }
        }
    }
}
