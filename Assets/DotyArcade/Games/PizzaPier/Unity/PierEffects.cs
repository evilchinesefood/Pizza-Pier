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
        readonly Transform[] guide = new Transform[9];
        int pieIndex, coinIndex, bitIndex;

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
            for (int i = 0; i < guide.Length; i++)
                guide[i] = Model("Route dot",m => {
                    m.Can(0x118884,0,0,0,.092f,.026f,-1,9);
                    m.Can(Milk,0,.024f,0,.067f,.026f,-1,9);
                },default);
        }
        static void Launch(Flight f, Vector3 origin, Vector3 target, float duration, float height, float size, float swirl)
        {
            f.From = origin; f.To = target; f.Arc = height; f.Duration = f.Life = duration;
            f.Scale = size; f.Spin = swirl;
            Show(f.Item,true);
        }
        public void React(PierEvent e)
        {
            if (game.Reduced) return;
            bool serve = e.Kind == ActionKind.Serve || e.Kind == ActionKind.Combo;
            if (serve || e.Kind == ActionKind.Take)
            {
                for (int i = 0; i < e.Count; i++)
                {
                    var from = Place(e.From,1.023f) + V(i*.03f,.16f*i,0);
                    var to = Place(e.To,1.07f);
                    if (serve)
                    {
                        to += e.To.Z < -2 ? V(0,.12f,-2.39f) : e.To.Z > 2 ? V(0,.11f,1.52f) : V(1.646f,.173f,0);
                    }
                    else from = rackPos[e.From.Z > 2 ? 1 : 0];
                    Launch(pies[pieIndex++ % pies.Length],from,to,.301f+i*.044f,1.14f,.73f,0);
                }
            }
            if (serve || e.Kind == ActionKind.Boost)
            {
                int count = serve ? 4 : 8;
                for (int i = 0; i < count; i++)
                    Launch(coins[coinIndex++ % coins.Length],Place(e.To,.799f),
                        Place(e.To,2.32f)+Polar(i*2.4f,.76f),.612f+.059f*i,.63f,.591f,210+i*29);
            }
            int pops = e.Kind == ActionKind.Win ? 48 : e.Kind == ActionKind.Buy || e.Kind == ActionKind.Boost ? 24 :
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
            var delta = PierState.At(game.Suggest()) - S.Chef;
            float length = delta.Length;
            for (int i = 0; i < guide.Length; i++)
            {
                float t = 1.178f+(i+Mathf.Repeat(clock*1.89f,1))*.618f;
                bool show = t < length-.62f && (S.Served < 8 || S.RunTo != Stop.None);
                Show(guide[i],show);
                if (show) guide[i].localPosition = Place(S.Chef+delta.Unit*t,.066f);
            }
        }
    }
}
