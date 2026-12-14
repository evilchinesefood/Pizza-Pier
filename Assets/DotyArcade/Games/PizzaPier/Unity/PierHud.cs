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
        string A => game.Keyboard ? "Enter" : "A";
        string notice = "";
        float noticeTime;
        readonly FloatText[] bubbles = new FloatText[5];
        int cursor;
        struct FloatText { public Spot Spot; public string Text; public float Life; }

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
                    bubbles[cursor++ % bubbles.Length] = new FloatText { Spot = evt.To, Text = evt.Label, Life = 1.14f }; break;
                case ActionKind.Notice:
                case ActionKind.Pour:
                case ActionKind.Buy:
                case ActionKind.Boost:
                    notice = evt.Label; noticeTime = 1.73f; break;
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
            float width = label.Length == 1 ? 52 : 86;
            p.Box(x-width*.5f,y-24,width,52,25,C(0x001627));
            p.Box(x-width*.5f,y-27,width,51,25,color);
            Text(label,x-width*.5f+4,y-26,width-8,46,33,Blue);
        }
        void Header()
        {
            Panel(102,62,274,86,39,Blue);
            Coin(151,104,29); Text(S.Cash.ToString("N0"),195,65,153,76,49,Lemon,Align.Left);
            Panel(528,62,864,86,41,Blue);
            p.Star(582,105,55,Lemon,-8);
            Text(game.Goal,625,63,718,78,42,Cream);
            Panel(1474,62,344,86,39,Blue);
            Pizza(1524,103,27);
            Text($"{S.Hand} / {S.Capacity}",1565,65,122,76,42,White);
            p.Box(1701,82,3,45,1,C(0x6e8a9e));
            Key(1761,106,game.Keyboard ? "P" : "B",C(0xff8276));
        }
        void Controls()
        {
            Panel(232,928,1456,86,43,Blue);
            Key(306,971,A,Mint); Text(game.Prompt,367,930,341,76,40,Cream,Align.Left);
            Key(768,971,"X",C(0x74c4ff));
            Text(S.DashWait == 0 ? "Dash" : "Dash  " + MinSec(S.DashWait) + "s",815,930,205,76,37,White,Align.Left);
            Key(1087,971,"Y",Lemon); Text("Build",1135,930,176,76,37,White,Align.Left);
            p.Box(1299,947,3,48,1,C(0x6e8a9e));
            Text(game.Keyboard ? "Arrows   Move" : "Stick   Move",1328,930,316,76,35,White);
        }
        void Ticket(Stop stop, Vector3 pin, int count, float progress)
        {
            var pt = ScreenPoint(pin);
            float x = pt.x, y = Mathf.Max(205,pt.y);
            bool selected = game.Suggest() == stop;
            var color = selected ? Lemon : Cream;
            p.Triangle(x,y+42,27,21,Blue,180);
            Panel(x-62,y-38,124,75,28,Blue,4);
            p.Box(x-57,y-33,114,65,24,color);
            Pizza(x-23,y-1,21);
            Text(count.ToString(),x+2,y-31,47,58,39,Blue);
            if (progress > 0)
            {
                p.Box(x-40,y+19,80,8,4,C(0x855b37,125));
                p.Box(x-40,y+19,Mathf.Max(6,progress*80),8,4,Teal);
            }
        }
        void Stations()
        {
            Ticket(Stop.Oven,new Vector3(-6.23f,2.4f,.42f),S.Stock[0],S.Stock[0]<S.Shelves(0)?(float)S.OvenTime[0]/S.BakeTime(0):0);
            if (S.Has(Plan.Twin)) Ticket(Stop.Twin,new Vector3(-3.26f,1.997f,4.29f),S.Stock[1],S.Stock[1]<S.Shelves(1)?(float)S.OvenTime[1]/S.BakeTime(1):0);
            if (S.Orders[0].Ready) Ticket(Stop.Counter,new Vector3(7.84f,2.39f,.36f),S.Orders[0].Remaining,0);
            if (S.Orders[1].Ready) Ticket(Stop.Picnic,new Vector3(4.18f,1.892f,4.72f),S.Orders[1].Remaining,0);
            if (S.Orders[2].Ready) Ticket(Stop.Boat,new Vector3(1.75f,1.138f,-4.33f),S.Orders[2].Remaining,0);
            var aim = ScreenPoint(PierStage.Place(At(game.Suggest()),.14f));
            float bob = game.Reduced ? 0 : 6*Mathf.Sin(stage.Time*5);
            p.Triangle(aim.x,aim.y+bob-6,54,38,Blue,180);
            p.Triangle(aim.x,aim.y+bob-9,41,29,Lemon,180);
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
                if (i==1) Text("2x",x-30,y-33,60,64,40,Blue);
                else p.Star(x,y,52,Cream,-9);
                Panel(x-117,y-96,234,48,23,Blue,3);
                Text(BoostName[i],x-106,y-96,212,46,29,Cream);
            }
            int n = 0;
            for (int i=0;i<S.Power.Length;i++)
            {
                if (S.Power[i]<=0) continue;
                float y = 166 + n++*66;
                Panel(103,y,314,58,28,Blue,4);
                p.Star(138,y+28,38,Pop[i]);
                Text(BoostName[i],164,y,171,54,28,White,Align.Left);
                Text(MinSec(S.Power[i])+"s",339,y,61,54,29,Lemon);
            }
            if (S.Combos >= 2)
            {
                Panel(1543,165,273,61,27,Blue,4);
                Text("Streak   x"+S.Combos,1559,164,242,52,32,Lemon);
                p.Box(1589,212,Mathf.Max(4,181f*S.ComboLeft/ComboWindow),7,3,Water);
            }
        }
        void Feedback(float dt)
        {
            if (noticeTime > 0)
            {
                noticeTime -= dt;
                Panel(697,809,526,72,35,Blue);
                Text(notice,715,810,490,67,37,Lemon);
            }
            for (int i = 0; i < bubbles.Length; i++)
            {
                if (bubbles[i].Life <= 0) continue;
                var b = bubbles[i]; bubbles[i].Life -= dt;
                var pt = ScreenPoint(PierStage.Place(b.Spot,2.54f));
                float x = pt.x, y = Mathf.Max(188,pt.y - (game.Reduced?0:69*(1.14f-b.Life)));
                p.Opacity = Mathf.Clamp01(b.Life*4);
                Text(b.Text,x-69,y+4,138,53,49,Blue);
                Text(b.Text,x-69,y,138,53,49,Lemon);
                p.Opacity = 1;
            }
        }
        public void Paint(float dt)
        {
            p.Begin();
            if (S.Page == Page.Deck)
            {
                Stations(); Powers(); Feedback(dt); Header(); Controls();
            }
            else
            {
                p.Box(p.Left,p.Top,p.Width,p.Height,0,C(0x0a233b,165));
                if (S.Page == Page.Plans) PlansBoard(); else Result();
            }
            p.End();
        }
    }
}
