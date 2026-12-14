using UnityEngine;
using static DotyArcade.Games.PizzaPier.PierArt;
using static DotyArcade.Games.PizzaPier.PierMesh;

namespace DotyArcade.Games.PizzaPier
{
    internal sealed partial class PierStage
    {
        sealed class Flight
        {
            public Transform Item;
            public Vector3 From, To;
            public float Life, Duration, Arc, Scale, Spin;
        }
        readonly Flight[] pies = new Flight[10], coins = new Flight[16], bits = new Flight[48];
        readonly Transform[] guide = new Transform[20], secondGuide = new Transform[20];
        int pieIndex, coinIndex, bitIndex;
        float burstClock;
        int sparkSequence;
        readonly Transform[] notes = new Transform[3];

        Flight Make(string name, System.Action<PierMesh> form)
        {
            var item = Model(name,form,default);
            Show(item,false);
            return new Flight { Item = item };
        }
        void PrepareEffects()
        {
            for (int i = 0; i < pies.Length; i++) pies[i] = Make("Pepperoni",Pizza);
            for (int i = 0; i < coins.Length; i++) coins[i] = Make("Tip",Coin);
            int[] paint = { Milk, Gold, Pink, Marine, Red, Sea };
            for (int i = 0; i < bits.Length; i++)
            {
                int j = i % paint.Length;
                bits[i] = Make("Pop " + j,m => m.Box(paint[j],0,0,0,.178f,.099f,.049f,.013f,default,1));
            }
            for (int i = 0; i < notes.Length; ++i)
            {
                int color = i==0 ? Marine : i==1 ? Plum : Red;
                notes[i] = Model("Note " + i,m => {
                    m.Ball(color,-.041f,0,0,.094f,.068f,.057f,8,Q(0,0,18));
                    m.Rod(color,V(.029f,0,0),V(.029f,.234f,0),.024f,6);
                    m.Rod(color,V(.029f,.234f,0),V(.177f,.174f,0),.034f,6);
                },default);
                notes[i].localRotation = Q(35);
            }
            for (int i = 0; i < guide.Length; i++)
            {
                guide[i] = Mark("Route dot",0x118884,Milk);
                if (game.Paired) secondGuide[i] = Mark("Partner dot",Plum,Pink);
            }
        }
        Transform Mark(string key, int rim, int fill)
        {
            return Model(key,m => {
                m.Can(rim,0,0,0,.098f,.026f,-1,9);
                m.Can(fill,0,.024f,0,.071f,.026f,-1,9);
            },default);
        }
        static void Launch(Flight f, Vector3 origin, Vector3 target, float duration, float height, float size, float swirl)
        {
            f.From = origin; f.To = target; f.Arc = height; f.Duration = f.Life = duration;
            f.Scale = size; f.Spin = swirl;
            Show(f.Item,true);
        }
        static Vector3 Destination(Stop stop)
        {
            switch (stop)
            {
                case Stop.SurfDining: return V(0,-.27f,-1.39f);
                case Stop.SubDining: return V(0,-.27f,1.62f);
                case Stop.PalmDining: return V(1.77f,-.27f,.56f);
                case Stop.SealDining: return V(-1.77f,-.27f,-.22f);
                case Stop.Boat: case Stop.Sub: return V(0,.12f,-2.39f);
                case Stop.Balloon: return V(0,.07f,-2.04f);
                case Stop.Picnic: case Stop.Surf: return V(0,.11f,1.52f);
                case Stop.Palms: return V(-1.64f,.12f,0);
                default: return V(1.646f,.173f,0);
            }
        }
        public void React(PierEvent e)
        {
            if (S.Page == Page.Plans && (e.Kind == ActionKind.Buy || e.Kind == ActionKind.Win))
            {
                Purchased(e.Count,e.Kind == ActionKind.Win);
                return;
            }
            if (game.Reduced) return;
            bool serve = e.Kind == ActionKind.Serve || e.Kind == ActionKind.Combo;
            if (e.Kind == ActionKind.Boost && S.Has(Plan.Gull))
            {
                diveTarget = Place(e.From,.5f);
                diveTime = .48f;
            }
            if (serve || e.Kind == ActionKind.Take || e.Kind == ActionKind.Pass)
            {
                for (int i = 0; i < e.Count; i++)
                {
                    var from = Place(e.From,1.023f) + V(i*.03f,.16f*i,0);
                    var to = Place(e.To,1.07f);
                    if (serve) to += Destination(e.Destination);
                    else if (e.Kind == ActionKind.Take) from = rackPos[e.From.Z > 2 ? 1 : 0];
                    float distance = Vector3.Distance(from,to);
                    Launch(pies[pieIndex++ % pies.Length],from,to,.24f+i*.043f+.021f*distance,.87f+distance*.14f,.76f,0);
                }
            }
            if (serve || e.Kind == ActionKind.Boost)
            {
                int count = serve ? 4 : 8;
                var origin = Place(e.To);
                if (serve) origin += Destination(e.Destination);
                for (int i = 0; i < count; i++)
                    Launch(coins[coinIndex++ % coins.Length],origin+V(0,.799f,0),
                        origin+V(0,2.32f,0)+Polar(i*2.4f,.76f),.612f+.059f*i,.63f,.591f,210+i*29);
            }
            int pops = e.Kind == ActionKind.Win ? 48 : e.Kind == ActionKind.Boost ? 24 :
                e.Kind == ActionKind.Combo ? 11 : e.Kind == ActionKind.Dash ? 5 : 0;
            for (int i = 0; i < pops; i++)
            {
                var pos = Place(e.To,.717f);
                if (pops == 48) pos = V(i%2==0?-5:5,0,0);
                float distance = pops == 48 ? 6 : pops == 5 ? .56f : 2.162f;
                var to = pos+Polar(i*2.41f,distance*(.6f+.1f*(i%5)));
                Launch(bits[bitIndex++ % bits.Length],pos,to,pops == 5 ? .34f : .781f+(i%6)*.095f,
                    pops == 48 ? 7 : pops == 5 ? .42f : 1.48f+(i%6)*.22f,pops == 48 ? 2 : 1,315+i*26);
            }
        }
        void Fly(Flight[] group, float dt)
        {
            foreach (var f in group)
            {
                if (f.Life <= 0) continue;
                f.Life = game.Reduced ? 0 : Mathf.Max(0,f.Life-dt);
                if (f.Life <= 0) { Show(f.Item,false); continue; }
                float p = 1-f.Life/f.Duration;
                f.Item.localPosition = Vector3.Lerp(f.From,f.To,p) + Vector3.up*(p*(1-p)*4*f.Arc);
                f.Item.localRotation = Q(f.Spin==0 ? 0 : 44,p*(f.Spin==0?164:f.Spin),f.Spin==0 ? 0 : p*75);
                f.Item.localScale = Vector3.one*(f.Scale*Mathf.Min(1,4*(1-p)));
            }
        }
        void AnimateEffects(float clock, float dt)
        {
            Fly(pies,dt); Fly(coins,dt); Fly(bits,dt);
            for(int i=0;i<notes.Length;i++)
            {
                float f = Mathf.Repeat(clock*.72f+.33333f*i,1);
                bool singing = !game.Reduced && S.Level(Plan.Band)>i && S.Combos>1;
                Show(notes[i],singing);
                if (!singing) continue;
                notes[i].localPosition = V(-4.14f+.421f*Mathf.Sin(f*4.2f+i*3.25f),1.19f+1.56f*f,-3.33f-S.South);
                notes[i].localScale = Vector3.one*(1.44f*Mathf.Sin(Mathf.PI*f));
            }
            if (game.Reduced) burstClock = 0;
            else if ((burstClock-=dt) <= 0)
            {
                burstClock = .059f;
                sparkSequence = (sparkSequence+1) % 24;
                Trail(S.Lead);
                if (game.Paired) Trail(S.Mate);
            }
            Path(guide,S.Lead,clock);
            if (game.Paired) Path(secondGuide,S.Mate,clock+.3f);
        }
        void Trail(Cook cook)
        {
            if (cook.DashLeft<=0 && !S.Active(Boost.Turbo) && !S.Active(Boost.Soda)) return;
            var center = ChefPoint(cook.Seat);
            var along = Place(cook.Facing);
            float spread = sparkSequence%2 == 0 ? .244f : -.244f;
            var origin = center - .26f*along + V(-spread*along.z,.144f,spread*along.x);
            var target = origin - along * (cook.DashLeft>0 ? 1.21f : .57f);
            if (S.Active(Boost.Soda) && sparkSequence%2==0) target += V(.33f,.68f,0);
            Launch(bits[bitIndex++ % bits.Length],origin,target,.291f,.196f,.79f,227);
        }
        void Path(Transform[] dots, Cook cook, float clock)
        {
            var delta = S.Site(game.Suggest(cook)) - cook.Position;
            float length = delta.Length;
            float spacing = Mathf.Max(.618f,(length-1.15f)/dots.Length);
            for (int i = 0; i < dots.Length; i++)
            {
                float t = 1.178f+(i+Mathf.Repeat(clock*1.89f,1))*spacing;
                bool show = t < length-.62f && (S.Served < 8 || cook.RunTo != Stop.None);
                Show(dots[i],show);
                if (show) dots[i].localPosition = Place(cook.Position+delta.Unit*t,.066f);
            }
        }
    }
}
