using System;
using DotyArcade.Runtime.UI;
using UnityEngine;
using static DotyArcade.Games.PizzaPier.PierState;
using static DotyArcade.Games.PizzaPier.PizzaPierGame;
using static DotyArcade.Runtime.UI.Ink;

namespace DotyArcade.Games.PizzaPier
{
    internal sealed partial class PierHud : IDisposable
    {
        readonly Ink p;
        readonly PizzaPierGame game;
        readonly PierStage stage;
        PierState S => game.S;
        static readonly Color32 Blue = C(0x102e48), Depth = C(0x051d36,128), Cream = C(0xfffae5),
            Teal = C(0x037575), Water = C(0x48e2d2), Coral = C(0xe84135), Lemon = C(0xffd34e);
        static readonly Color32[] Pop = { C(0xff5937), C(0xffc12e), C(0xa25cec), C(0xff6995), C(0x41bfff), C(0xff9327) };
        static readonly Color32 Partner = C(0xfdb0e1);
        string A => game.Keyboard ? "Enter" : "A";
        string B => game.Keyboard ? "Esc" : "B";
        string notice = "";
        float noticeTime;
        string earnings;
        float earningsTime;
        static readonly string[] Help = {
            "Hot wheels!  Faster feet and ovens",
            "Double coins on every order!",
            "Endless pies!  Your tray stays full",
            "Free soda tips on every pizza!",
            "Sky toss!  Serve from far away",
            "Treasure!"
        };

        public PierHud(Transform owner, PierStage stage, PizzaPierGame game)
        {
            this.game = game; this.stage = stage;
            p = new Ink(owner,2);
        }
        public void Dispose() => p.Dispose();
        public void React(PierEvent evt)
        {
            switch (evt.Kind)
            {
                case ActionKind.Serve:
                case ActionKind.Combo:
                    earnings = evt.Label; earningsTime = 1.15f;
                    break;
                case ActionKind.Pass:
                case ActionKind.Notice:
                case ActionKind.Pour:
                case ActionKind.Buy:
                case ActionKind.Boost:
                    notice = evt.Kind == ActionKind.Boost && evt.Count < (int)Boost.Gold ? Help[evt.Count] : evt.Label;
                    noticeTime = evt.Kind == ActionKind.Boost ? 2.1f : 1.59f;
                    break;
            }
        }
        Vector2 ScreenPoint(Vector3 position)
        {
            var v = stage.Camera.WorldToViewportPoint(position);
            return new Vector2(p.Left + v.x*p.Width,p.Top+(1-v.y)*p.Height);
        }
        void Text(string label, float x, float y, float width, float height, int size, Color32 color, Align align = Align.Center) =>
            p.Label(label,x,y,width,height,size,color,align,true);
        void Panel(float x, float y, float w, float h, float r, Color32 color, float drop = 6)
        {
            p.Box(x,y+drop,w,h,r,Depth);
            p.Box(x,y,w,h,r,color);
        }
        void Coin(float x, float y, float r)
        {
            p.Circle(x,y+2,r,C(0xe08117)); p.Circle(x,y,r,Lemon); p.Arc(x,y,r*.81f,r*.1f,C(0xf9a332));
            p.Box(x-.141f*r,y-.54f*r,.38f*r,1.08f*r,.13f*r,C(0xfff6ab),18);
        }
        void Pizza(float x, float y, float r)
        {
            p.Circle(x,y+2,r,C(0xaa491e)); p.Circle(x,y,r,C(0xfc983c)); p.Circle(x,y,.84f*r,Lemon);
            for (int i = 0; i < 5; i++)
                p.Circle(x+Mathf.Sin(i*1.257f)*r*.505f,y+Mathf.Cos(i*1.257f)*r*.505f,r*.176f,Coral);
            p.Circle(x,y,r*.163f,Coral);
        }
        void Key(float x, float y, string label, Color32 color)
        {
            float width = label.Length == 1 || label == "Menu" ? 52 : 86;
            p.Box(x-width*.5f,y-24,width,52,25,C(0x001627));
            p.Box(x-width*.5f,y-27,width,51,25,color);
            if (label == "Menu")
            {
                for (int i=-1; i<=1; i++) p.Box(x-14,y-4+8*i,28,4,2,Blue);
            }
            else Text(label,x-width*.5f+4,y-26,width-8,46,33,Blue);
        }
        void BayShow()
        {
            if (!S.Has(Plan.Fireworks) || game.Reduced) return;
            int tier=S.Level(Plan.Fireworks);
            for (int k=0;k<=tier;k++)
            {
                float age=Mathf.Repeat(stage.Time+k*1.51f,6.2f);
                if (age>1.7f) continue;
                float t=age/1.7f;
                float x=k%2==0 ? 173 : 1748, y=k<2 ? 651 : 368;
                int count=10+tier;
                float d=107*(1-Mathf.Pow(1-t,3));
                var color=k==0?Lemon:k==1?Mint:k==2?Partner:Cream;
                p.Opacity=Mathf.Clamp01((1-t)*2);
                for (int j=0;j<count;j++)
                {
                    float a=2*Mathf.PI*j/count+.22f*k;
                    float r=j%2==0 ? d : d*.624f;
                    p.Spark(x+r*Mathf.Cos(a),y+r*Mathf.Sin(a)+38*t*t,19-9*t,j%2==0?color:White);
                }
                p.Opacity=1;
            }
        }
        void Header()
        {
            Panel(101,56,257,79,38,Blue);
            Coin(147,94,27); Text(S.Cash.ToString("N0"),187,57,150,71,46,Lemon,Align.Left);
            bool race = S.Challenge != Rush.None;
            bool ready = !race && game.ReadyGoal;
            Panel(635,56,650,74,36,ready ? Lemon : Blue);
            if (ready && game.ShowButtonHints) Key(683,94,game.Keyboard ? "Tab" : "Y",White);
            else p.Star(681,93,46,ready ? Blue : race && S.ChallengeLeft<10*Hz ? C(0xff745a) : Lemon,-8);
            Text(game.Goal,719,57,533,68,37,ready ? Blue : Cream);
            float width = (game.Paired ? 334 : 220) + (game.ShowButtonHints ? 158 : 0);
            float x = 1818-width;
            Panel(x,56,width,79,38,Blue);
            Pizza(x+46,94,25);
            if (game.Paired)
            {
                Text($"1P  {S.Lead.Hand}/{S.Capacity}",x+80,57,110,71,34,Mint);
                Text($"2P  {S.Mate.Hand}/{S.Capacity}",x+197,57,110,71,34,Partner);
            }
            else Text($"{S.Lead.Hand} / {S.Capacity}",x+83,57,107,71,39,White);
            if (!game.ShowButtonHints) return;
            p.Box(1645,74,3,43,1,C(0x6e8a9e));
            Key(1686,96,game.Keyboard ? "P" : "Menu",Cream);
            Text("Pause",1724,60,78,66,29,White);
        }
        void PairControls(Cook cook, float x, Color32 color, string command)
        {
            Panel(x,928,581,86,43,Blue);
            Text(cook.Seat == 0 ? "1P" : "2P",x+20,932,60,76,38,color);
            Key(x+120,973,cook.Seat == 0 ? A : "A",Mint);
            Text(game.PromptFor(cook),x+171,932,231,76,34,Cream,Align.Left);
            Key(x+429,973,cook.Seat==0 ? game.Keyboard ? "Tab" : "View" : "Y",Lemon);
            Text(command,x+482,932,88,76,33,White,Align.Left);
        }
        void ChefStatus(Cook cook, Color32 color)
        {
            var pt = ScreenPoint(stage.ChefPoint(cook.Seat));
            float y = pt.y+35;
            if (game.Paired)
            {
                p.Circle(pt.x,y,29,Blue);
                p.Circle(pt.x,y,24,color);
                Text(cook.Seat == 0 ? "1" : "2",pt.x-23,y-26,46,48,33,Blue);
            }
            if (cook.DashWait > 0) p.Arc(pt.x,y,32,5,Water,0,360*(1-(float)cook.DashWait/DashPeriod));
        }
        void Controls()
        {
            if (game.Paired)
            {
                PairControls(S.Lead,101,Mint,S.Challenge == Rush.None ? "Plans" : "Goal");
                PairControls(S.Mate,1237,Partner,"Pass");
                Panel(711,928,206,86,43,Blue);
                Key(762,973,"X",C(0x74c4ff)); Text("Dash",802,932,94,76,35,White);
                return;
            }
            Panel(101,928,724,86,43,Blue);
            Key(164,973,A,Mint); Text(game.Prompt,222,932,299,76,39,Cream,Align.Left);
            p.Box(545,949,3,45,1,C(0x6e8a9e));
            Key(611,973,"X",C(0x74c4ff));
            Text("Dash",656,932,133,76,37,White,Align.Left);
            if (S.Lead.DashWait > 0) p.Arc(611,973,33,4,Water,0,360*(1-(float)S.Lead.DashWait/DashPeriod));
            Panel(1326,928,492,86,43,Blue);
            Key(1380,973,game.Keyboard ? "Tab" : "View",Lemon);
            Text(S.Challenge == Rush.None ? "Plans" : "Goal",1437,932,100,76,37,White,Align.Left);
            p.Box(1547,949,3,45,1,C(0x6e8a9e));
            Text(game.Keyboard ? "Arrows   Move" : "Stick   Move",1568,932,222,76,33,White);
        }
        void Ticket(Stop stop, Vector3 pin, int count, float progress)
        {
            var pt = ScreenPoint(pin);
            float x = pt.x, y = Mathf.Max(190,pt.y);
            bool selected = game.Suggest() == stop;
            var color = selected ? (game.Paired ? Mint : Lemon) : game.Paired && game.Suggest(S.Mate) == stop ? Partner : Cream;
            if (S.ExpansionLevels>0)
            {
                y=Mathf.Clamp(y,178,866);
                bool patio=stop>=Stop.SurfDining;
                float w=count>=10 ? 104 : 86;
                var edge=patio ? Teal : Blue;
                p.Triangle(x,y+29,21,16,edge,180);
                Panel(x-w/2,y-26,w,51,22,edge,4);
                p.Box(x-w/2+4,y-22,w-8,43,18,color);
                Pizza(x-w/2+23,y-1,14);
                Text(count.ToString(),x-w/2+41,y-25,w-47,45,32,Blue);
                if (progress>0) p.Box(x-28,y+18,Mathf.Clamp(progress*56,5,56),6,3,Water);
                return;
            }
            p.Triangle(x,y+42,27,21,Blue,180);
            Panel(x-62,y-38,124,75,28,Blue,4);
            p.Box(x-57,y-33,114,65,24,color);
            Pizza(x-23,y-1,21);
            Text(count.ToString(),x+2,y-31,47,58,39,Blue);
            if (progress > 0)
            {
                p.Box(x-40,y+19,80,8,4,C(0x855b37,125));
                p.Box(x-40,y+19,Mathf.Clamp(progress*80,6,80),8,4,Teal);
            }
        }
        void Guide(Cook cook, Stop stop, Color32 color, float offset)
        {
            if ((cook.Position - S.Site(stop)).Length <= 1.4f) return;
            var aim = ScreenPoint(PierStage.Place(S.Site(stop),.14f));
            float bob = game.Reduced ? 0 : 6*Mathf.Sin(stage.Time*5);
            p.Triangle(aim.x+offset,aim.y+bob-9,64,51,Blue,180);
            p.Triangle(aim.x+offset,aim.y+bob-11,45,35,color,180);
        }
        void DockLabel(Vector3 point, string label, float width, Color32 color)
        {
            var pt=ScreenPoint(point);
            float left=pt.x-width/2;
            Panel(left,pt.y-24,width,48,24,Blue,3);
            Text(label,left+6,pt.y-24,width-12,45,S.ExpansionLevels>0 ? 26 : 28,color);
        }
        void Stations()
        {
            // With all four rails extended, adjacent docks project only about
            // 150 HUD units apart. Keep their countdowns separate at full zoom.
            bool compact=S.ExpansionLevels>0;
            Ticket(Stop.Oven,new Vector3(-6.23f-S.West,2.4f,.42f),S.Stock[0],S.Stock[0]<S.Shelves(0)?(float)S.OvenTime[0]/S.BakeTime(0):0);
            if (S.Has(Plan.Twin)) Ticket(Stop.Twin,new Vector3(-3.33f,1.96f,4.63f+S.North),S.Stock[1],S.Stock[1]<S.Shelves(1)?(float)S.OvenTime[1]/S.BakeTime(1):0);
            if (S.Orders[0].Ready) Ticket(Stop.Counter,new Vector3(7.84f+S.East,2.39f,.36f),S.Orders[0].Remaining,0);
            if (S.Orders[1].Ready) Ticket(Stop.Picnic,new Vector3(4.18f,1.592f,4.22f+S.North),S.Orders[1].Remaining,0);
            if (S.Orders[2].Ready) Ticket(Stop.Boat,new Vector3(1.75f,1.138f,-4.33f-S.South),S.Orders[2].Remaining,0);
            if (S.Orders[3].Ready)
                Ticket(Stop.Balloon,new Vector3(compact ? -.96f : -.54f,.795f,-3.717f-S.South),S.Orders[3].Remaining,0);
            else if (S.Has(Plan.Balloon))
                DockLabel(new Vector3(compact ? -1.43f : -.961f,.715f,-3.864f-S.South),
                          "Flight "+MinSec(S.Orders[3].Cooldown)+"s",compact ? 146 : 192,Cream);
            if (S.Has(Plan.Gelato) && (S.Lead.Scoops < S.Lead.Hand || game.Paired && S.Mate.Scoops < S.Mate.Hand))
                DockLabel(new Vector3(5.01f,.574f,-4.698f-S.South),"Gelato +"+S.ScoopValue,compact ? 152 : 208,Partner);
            HarborTicket(Stop.Surf,new Vector3(0,2.17f,1.62f));
            HarborTicket(Stop.Sub,new Vector3(0,.895f,-1.62f));
            HarborTicket(Stop.Palms,new Vector3(-.41f,2.36f,.11f));
            HarborTicket(Stop.Seal,new Vector3(.34f,2.28f,-.62f));
            for (int j=0;j<4;j++)
            {
                if (!S.Has(Plan.SurfDining+j)) continue;
                var stop=Stop.SurfDining+j;
                // Plates show the server's progress. Keep player order numbers in the
                // foreground unless a hired server is already looking after the table.
                if (S.Has(Plan.SurfTeam+j) && game.Suggest()!=stop && (!game.Paired || game.Suggest(S.Mate)!=stop)) continue;
                var offset=j==0 ? new Vector3(0,1.767f,-1.36f) : j==1 ? new Vector3(0,1.72f,1.65f) :
                           j==2 ? new Vector3(.72f,1.52f,0) : new Vector3(-.72f,1.52f,0);
                HarborTicket(stop,offset);
            }
            var one = game.Suggest();
            var two = game.Paired ? game.Suggest(S.Mate) : Stop.None;
            Guide(S.Lead,one,game.Paired ? Mint : Lemon,one==two ? -27 : 0);
            if (game.Paired) Guide(S.Mate,two,Partner,one==two ? 27 : 0);
            if (S.Has(Plan.Fizz) && !S.Active(Boost.Soda) &&
                (S.Lead.Drinks < S.Lead.Hand || game.Paired && S.Mate.Drinks < S.Mate.Hand))
            {
                var pt = ScreenPoint(new Vector3(0,.24f,3.49f+S.North));
                Panel(pt.x-89,pt.y-23,178,48,24,Blue,3);
                Text("Soda  +" + (7+S.Level(Plan.Fizz)*3),pt.x-81,pt.y-25,162,48,29,Mint);
            }
            if (S.Orders[2].Cooldown > 0)
                DockLabel(new Vector3(1.75f,.51f,-3.998f-S.South),
                          "Boat "+MinSec(S.Orders[2].Cooldown)+"s",compact ? 128 : 172,Cream);
        }
        void HarborTicket(Stop stop, Vector3 offset)
        {
            var order = S.Order(stop);
            var pin = PierStage.Place(S.Site(stop))+offset;
            if (order.Ready) Ticket(stop,pin,order.Remaining,0);
            else if (order.Cooldown>0)
            {
                var pt = ScreenPoint(pin);
                float y = Mathf.Max(188,pt.y);
                Panel(pt.x-46,y-24,92,48,24,Blue,3);
                Text(MinSec(order.Cooldown)+"s",pt.x-40,y-24,80,45,28,Cream);
            }
        }
        void BoostIcon(Boost kind, float x, float y)
        {
            switch (kind)
            {
                case Boost.Turbo:
                    p.Triangle(x-4,y-10,29,39,Lemon,20);
                    p.Triangle(x+4,y+9,29,39,Cream,200);
                    break;
                case Boost.Double:
                    Text("2x",x-30,y-33,60,64,40,Blue);
                    break;
                case Boost.Infinite:
                    Pizza(x-5,y+8,18); Pizza(x+4,y-7,18);
                    break;
                case Boost.Soda:
                    p.Box(x-14,y-12,28,33,6,White);
                    p.Box(x-14,y-4,28,13,0,Coral);
                    p.Box(x+3,y-25,6,15,3,Blue,19);
                    p.Box(x-18,y-14,36,7,3,Lemon);
                    break;
                case Boost.Toss:
                    p.Box(x-24,y+10,26,6,3,White,-21);
                    p.Box(x-27,y-1,18,6,3,White,-21);
                    Pizza(x+7,y-4,17);
                    break;
                case Boost.Gold:
                    Coin(x,y,23); p.Spark(x+11,y-13,24,White);
                    break;
            }
        }
        void Powers()
        {
            if (S.Drop != Boost.None)
            {
                int i = (int)S.Drop;
                var pt = ScreenPoint(PierStage.Place(S.DropAt,.88f));
                float x = pt.x, y = pt.y + (game.Reduced?0:6*Mathf.Sin(stage.Time*4));
                p.Circle(x,y,44,Blue); p.Circle(x,y,39,Pop[i]);
                p.Arc(x,y,38,5,White,0,360f*S.DropLife/(15*Hz));
                BoostIcon((Boost)i,x,y);
                Panel(x-117,y-96,234,48,23,Blue,3);
                Text(BoostName[i],x-106,y-96,212,46,29,Cream);
            }
            int n = 0;
            for (int i=0;i<S.Power.Length;i++)
            {
                if (S.Power[i]<=0) continue;
                if (S.ExpansionLevels>0)
                {
                    float top=189+n++*94;
                    p.Circle(139,top,33,Blue);
                    p.Circle(139,top,29,Pop[i]);
                    BoostIcon((Boost)i,139,top);
                    Panel(103,top+26,72,36,18,Blue,2);
                    Text(MinSec(S.Power[i])+"s",107,top+24,64,35,23,Cream);
                    continue;
                }
                float y = 151 + n++*62;
                Panel(103,y,304,54,27,Blue,4);
                p.Star(135,y+26,36,Pop[i]);
                Text(BoostName[i],164,y,166,51,28,White,Align.Left);
                Text(MinSec(S.Power[i])+"s",332,y,58,51,29,Lemon);
            }
            if (S.Combos >= 2)
            {
                float x = S.Has(Plan.Prize) || S.ExpansionLevels>0 ? 1678 : 1543;
                float w = S.Has(Plan.Prize) || S.ExpansionLevels>0 ? 138 : 273;
                Panel(x,165,w,61,27,Blue,4);
                Text((w<150?"x":"Streak   x")+S.Combos,x+15,164,w-30,52,32,Lemon);
                p.Box(x+23,212,Mathf.Max(4,(w-46)*S.ComboLeft/ComboWindow),7,3,Water);
            }
        }
        void Feedback(float dt)
        {
            if (noticeTime > 0)
            {
                noticeTime -= dt;
                float width = Mathf.Clamp(54+notice.Length*18,192,S.Has(Plan.Balloon)?591:675);
                bool wide=S.ExpansionLevels>0;
                if (wide && game.ShowButtonHints) width=Mathf.Min(width,game.Paired ? 291 : 461);
                float x=!wide ? 103 : !game.ShowButtonHints ? 960-width/2 : 1074-width/2;
                float y=wide ? 937 : 838;
                Panel(x,y,width,68,33,Blue);
                Text(notice,x+20,y,width-40,64,34,Lemon);
            }
            if (earningsTime > 0)
            {
                earningsTime -= dt;
                p.Opacity = Mathf.Clamp01(earningsTime*4);
                float y = 65 + (game.Reduced ? 0 : 8*Mathf.Sin(Mathf.Clamp01((earningsTime-.85f)*4)*Mathf.PI));
                Panel(371,y,134,60,29,Mint,4);
                Text(earnings,377,y,122,58,37,Blue);
                p.Opacity = 1;
            }
        }
        public void Paint(float dt)
        {
            p.Begin();
            if (S.Page == Page.Deck)
            {
                BayShow(); Stations(); Powers(); Feedback(dt); Header();
                if (game.ShowButtonHints) Controls();
                if (game.Paired || (!game.ShowButtonHints && S.Lead.DashWait > 0)) ChefStatus(S.Lead,Mint);
                if (game.Paired) ChefStatus(S.Mate,Partner);
            }
            else if (S.Page == Page.Plans) PlansBoard();
            else
            {
                p.Box(p.Left,p.Top,p.Width,p.Height,0,C(0x0a233b,165));
                Result();
            }
            p.End();
        }
    }
}
