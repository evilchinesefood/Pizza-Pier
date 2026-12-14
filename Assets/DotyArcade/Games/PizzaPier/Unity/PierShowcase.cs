using System.Collections.Generic;
using UnityEngine;
using static DotyArcade.Games.PizzaPier.PierArt;
using static DotyArcade.Games.PizzaPier.PierMesh;

namespace DotyArcade.Games.PizzaPier
{
    // The same meshes as the playable pier, on a turntable out in the bay.
    // Only the display clock advances in Plans. No presentation state enters a save.
    internal sealed partial class PierStage
    {
        static readonly Vector3 Stand = V(45,0,0);
        readonly Transform[] samples = new Transform[PizzaPierGame.Plans.Length];
        readonly Transform[] lamps = new Transform[8], sockets = new Transform[8];
        readonly Transform[,] chairSamples = new Transform[4,3];
        readonly bool[] purchases = new bool[PizzaPierGame.Plans.Length];
        Transform showcase, sample, cabinWheel;
        readonly Transform[] gondolas = new Transform[8];
        Tray sampleTray;
        int selected = -1;
        float displayClock, reveal, bounce;
        public float Receipt { get; private set; }
        public bool Milestone { get; private set; }

        void PrepareShowcase()
        {
            showcase = Node("Pier plans",Stand);
            Model("Display float",m => {
                m.Can(Marine,0,-.485f,0,1.925f,.77f,2.034f,56);
                m.Ring(Milk,0,-.482f,0,1.996f,.059f,56);
                m.Can(Tomato,0,-.21f,0,2.065f,.261f,2.061f,56);
                m.Ring(Toast,0,-.047f,0,2.013f,.081f,56);
                m.Can(0xffce88,0,-.034f,0,2,.109f,1.967f,56);
                m.Ring(Milk,0,.028f,0,1.791f,.043f,56);
                m.Ring(0xde9049,0,.028f,0,1.69f,.013f,56);
                for (int i=0;i<32;i++)
                {
                    var at = Polar(i*Mathf.PI/16,2.061f);
                    m.Box(i%2==0 ? Milk : Red,at.x,-.21f,at.z,.414f,.259f,.04f,.013f,Q(0,-i*11.25f));
                    m.Bead(Honey,at*.922f+V(0,.044f,0),.049f,7);
                }
            },default,parent:showcase);
            Shadow(showcase,V(0,-.685f,0),2.73f,2.73f);
            Shadow(showcase,V(.044f,.044f,0),1.61f,1.28f);
            for (int j=0;j<lamps.Length;j++)
            {
                sockets[j]=Model("Stud socket",m=>m.Can(Navy,0,0,0,.182f,.122f,-1,15,Q(90)),default,parent:showcase);
                lamps[j]=Model("Tip",Coin,V(0,0,-.069f),.511f,parent:sockets[j]);
            }
            Show(showcase,false);
        }

        // Cache on first selection. A player can browse every page repeatedly without
        // allocating another model or loading any external assets.
        Transform Sample(Plan plan)
        {
            int id = (int)plan;
            if (samples[id]) return samples[id];
            var node = samples[id] = Node(plan+" preview",default,showcase);
            switch (plan)
            {
                case Plan.Oven:
                    Model("Brick oven",Oven,default,.776f,-14,node);
                    break;
                case Plan.Twin:
                    Model("Twin oven",Oven,V(-.742f,0,.13f),.639f,-8,node);
                    Model("Brick oven",Oven,V(.732f,0,-.142f),.604f,11,node);
                    break;
                case Plan.Basil:
                    for (int j=-1;j<2;j++)
                        Model("Basil",m=>Plant(m,true),V(j*.899f,0,j==0?.43f:-.42f),j==0?1.59f:1.12f,j*24,node);
                    break;
                case Plan.Tray:
                    Model("Pizza paddle",m => {
                        m.Can(Wood,0,.094f,0,1.044f,.17f,1.11f,28);
                        m.Ring(Toast,0,.154f,0,1.074f,.061f,28);
                        m.Box(Wood,1.246f,.094f,0,.937f,.174f,.31f,.066f);
                        m.Bead(Honey,V(1.552f,.172f,0),.091f,10);
                    },V(-.227f,0,0),1,18,node);
                    sampleTray = Stack(node,V(-.227f,.19f,0),1.69f,10);
                    break;
                case Plan.Wheels:
                    for (int side=-1;side<=1;side+=2)
                        Model("Roller skates",m=>Foot(m,true),V(side*.714f,.083f,side*.286f),3.16f,-27+side*9,node);
                    break;
                case Plan.SurfDining: case Plan.SubDining: case Plan.PalmDining: case Plan.SealDining:
                    int theme=plan-Plan.SurfDining;
                    for (int i=0;i<3;i++)
                    {
                        var seats=chairSamples[theme,i]=Model("Seats "+theme,m=>Seating(m,theme),default,parent:node);
                        for (int j=0;j<2;j++)
                        {
                            int kind=1+(theme+2*i+j)%6;
                            Model("Diner "+kind,m=>Diner(m,kind),V(0,.238f,j==0?.72f:-.72f),.526f,j==0?3:124,seats);
                            Model("Pepperoni",Pizza,V(0,.552f,j==0?.21f:-.21f),.269f,19*i,seats);
                        }
                    }
                    break;
                case Plan.Porter: case Plan.SurfTeam: case Plan.SubTeam: case Plan.PalmTeam: case Plan.SealTeam:
                    int staffKind=plan==Plan.Porter ? 1 : 2+(plan-Plan.SurfTeam);
                    Model("Shirt "+staffKind,m=>Body(m,staffKind,false),default,1.16f,0,node);
                    var head = Model("Guest "+staffKind,m=>Head(m,staffKind,false),V(0,1.52f,-.043f),1.16f,0,node);
                    head.localRotation = Q(13);
                    if (staffKind>1) Cap(staffKind-2,head);
                    for (int side=-1;side<=1;side+=2)
                        Model("Paws",m=>Foot(m,false),V(side*.21f,0,0),1.16f,0,node);
                    Stack(node,V(.87f,.741f,-.322f),.95f,2).Set(2);
                    break;
                case Plan.Gull:
                    Model("Gull buddy",Bird,V(0,1.08f,0),2.36f,-13,node);
                    break;
                case Plan.Boat:
                    Model("Pizza express",Boat,V(0,.552f,0),.926f,-13,node);
                    Stack(node,V(-.563f,1.292f,0),.811f,3).Set(3);
                    break;
                case Plan.Balloon:
                    Model("Balloon post",Post,default,1.11f,0,node);
                    Model("Flying post",AirMail,V(0,.328f,0),.992f,0,node);
                    break;
                case Plan.Ferris:
                    var fair = Model("Fairground",Funfair,default,.677f,0,node);
                    var axle = Node("Display axle",V(0,2.15f,.16f),fair);
                    axle.localRotation = Q(15);
                    cabinWheel = Model("Wheel",Wheel,default,parent:axle);
                    for (int i=0;i<8;i++)
                    {
                        int k=i;
                        gondolas[i]=Model("Gondola "+k,m=>Cabin(m,k),default,parent:axle);
                    }
                    break;
                case Plan.Sub:
                    Model("Yellow submarine",YellowSub,V(0,.393f,0),1.164f,-10,node);
                    break;
                case Plan.Seal:
                    Model("Seal pool",SealPool,default,1.146f,0,node);
                    Model("Sunny",SealStar,V(0,.464f,0),1.146f,0,node);
                    break;
                default:
                    // These are single-mesh buildings. Share their original, immutable mesh.
                    var source = builds[id];
                    float scale = plan switch {
                        Plan.Light => .502f, Plan.Band => 1.36f, Plan.Gelato => 1.04f, Plan.Prize => 1.07f,
                        Plan.Picnic => .793f, Plan.Tips => 1.74f, Plan.BakeCart => 1.394f, Plan.Fireworks => .942f,
                        Plan.Ads => .947f, Plan.Palms => .947f, _ => 1
                    };
                    Model(source.name,null,plan==Plan.Fireworks ? V(0,.194f,0) : default,scale,-9,node);
                    break;
            }
            return node;
        }
        static Plan Exhibition(int choice)
        {
            if (choice < PizzaPierGame.Plans.Length) return (Plan)choice;
            return (Rush)(choice-PizzaPierGame.Plans.Length) switch {
                Rush.Drinks => Plan.Fizz, Rush.Picnic => Plan.Picnic, Rush.Regatta => Plan.Boat,
                _ => Plan.Tray
            };
        }

        void Purchased(int id, bool milestone)
        {
            Receipt = milestone ? 3.5f : 1.82f;
            Milestone = milestone;
            selected = id;
            if (game.Reduced) return;
            purchases[id] = true;
            bounce = .91f;
            Confetti(Stand+V(0,1.01f,0),milestone?48:28,1.05f);
        }
        void Confetti(Vector3 pt, int count, float scale)
        {
            for (int i=0;i<count;i++)
                Launch(bits[bitIndex++ % bits.Length],pt+Polar(i*2.41f,.59f),pt+Polar(i*2.41f,(1.75f+(i%5)*.263f)*scale)-Vector3.up,
                       .679f+i%8*.053f,(1.17f+(i%5)*.281f)*scale,scale,201+i*37);
        }
        void DisplayPlan(float fit, float dt)
        {
            Show(showcase,true);
            const float size = 4.614f;
            Camera.orthographicSize = size*fit;
            var camera = Camera.transform;
            camera.localRotation = Q(26);
            // Project the top of the float to (1416, 483) in the same 1920x1080 space as the HUD.
            camera.localPosition = Stand-camera.forward*26 - (camera.right*456+camera.up*57)*(size/540f);
            var plan = Exhibition(S.Chosen);
            if (selected != S.Chosen || !sample || sample != samples[(int)plan])
            {
                if (sample) Show(sample,false);
                if (selected != S.Chosen) Receipt = bounce = 0;
                selected = S.Chosen;
                sample = Sample(plan);
                Show(sample,true);
                reveal = game.Reduced ? 0 : .21f;
            }
            if (!game.Reduced) displayClock += dt;
            Receipt = Mathf.Max(0,Receipt-dt);
            bounce = game.Reduced ? 0 : Mathf.Max(0,bounce-dt);
            reveal = game.Reduced ? 0 : Mathf.Max(0,reveal-dt);
            float t = 1-bounce/.91f;
            float pop = Mathf.Sin(t*Mathf.PI);
            float lift = Mathf.Sin(Mathf.PI*Mathf.Clamp01(t*1.57f));
            float squash = Mathf.Sin(4*t*Mathf.PI)*pop;
            float yaw = game.Reduced ? 0 : 13*Mathf.Sin(displayClock*.93f);
            float scale = 1-.15f*reveal/.21f+.084f*pop;
            sample.localScale = V(1-.085f*squash,1+.11f*squash,1-.085f*squash)*scale;
            sample.localRotation = Q(0,yaw+34*Mathf.Sin(2*t*Mathf.PI)*pop,7*squash);
            sample.localPosition = V(0,.055f+.27f*lift+.035f*Mathf.Sin(displayClock*3)+reveal*.76f,0);
            bool race = S.Chosen >= PizzaPierGame.Plans.Length;
            if (plan==Plan.Tray)
            {
                int count=race ? 5 : Mathf.Max(3,S.Capacity);
                sampleTray.Set(count);
                sampleTray.Root.localScale=V(1.69f,1.69f*Mathf.Min(1,5.3f/count),1.69f);
            }
            if (plan>=Plan.SurfDining && plan<=Plan.SealDining)
            {
                int n=Mathf.Max(1,S.Level(plan));
                for (int k=0;k<3;k++)
                {
                    var seats=chairSamples[plan-Plan.SurfDining,k];
                    Show(seats,k<n);
                    // Angle a small party across the display so the front diner
                    // leaves both faces and the pizzas on the table in view.
                    float zoom=n==1 ? 1.44f : n==2 ? 1.28f : 1.06f;
                    seats.localRotation=Q(0,n==1 ? -62 : n==2 ? -20 : -9);
                    seats.localPosition=V((k-(n-1)*.5f)*zoom*.96f,0,0);
                    seats.localScale=Vector3.one*zoom;
                }
            }
            int cap=race ? 1 : PizzaPierGame.Plans[S.Chosen].Costs.Length;
            for (int i=0;i<lamps.Length;i++)
            {
                Show(sockets[i],i<cap);
                if (i>=cap) continue;
                float angle=(i-(cap-1)*.5f)*(cap<=3 ? .23f : .191f);
                sockets[i].localPosition=Polar(angle,2.078f)+V(0,-.191f,0);
                sockets[i].localRotation=Q(0,-angle*Mathf.Rad2Deg);
                Show(lamps[i],race ? S.BestTime[S.Chosen%4]>0 : i<S.Level(plan));
            }
            if (plan == Plan.Ferris) SpinWheel(cabinWheel,gondolas,displayClock);
        }
        readonly struct BuiltItem
        {
            public readonly Transform Item;
            public readonly Vector3 Scale;
            public BuiltItem(Transform item) { Item = item; Scale = item.localScale; }
        }
        readonly List<BuiltItem> celebrating = new List<BuiltItem>(28);
        float settle;

        void CloseShowcase()
        {
            Show(showcase,false);
            if (sample) Show(sample,false);
            sample = null;
            selected = -1;
            Receipt = bounce = reveal = 0;
            foreach (var part in celebrating) part.Item.localScale = part.Scale;
            celebrating.Clear();
            for (int i=0;i<purchases.Length;i++)
            {
                if (!purchases[i]) continue;
                purchases[i] = false;
                switch ((Plan)i)
                {
                    case Plan.Oven: Highlight(oven); break;
                    case Plan.Basil:
                        for (int j=0;j<S.Level(Plan.Basil);j++) Highlight(basil[j]);
                        break;
                    case Plan.Tray:
                        Highlight(chef.Root);
                        if (game.Paired) Highlight(mate.Root);
                        break;
                    case Plan.Wheels:
                        Highlight(chef.Left); Highlight(chef.Right);
                        if (game.Paired) { Highlight(mate.Left); Highlight(mate.Right); }
                        break;
                    case Plan.Porter: Highlight(waiter.Root); break;
                    case Plan.Sub: Highlight(sub); Highlight(builds[i]); break;
                    case Plan.Boat: Highlight(boat); Highlight(builds[i]); break;
                    case Plan.Balloon: Highlight(balloon); Highlight(builds[i]); break;
                    default: Highlight(builds[i]); break;
                }
            }
            settle = 0;
        }
        void Highlight(Transform item)
        {
            if (!game.Reduced) celebrating.Add(new BuiltItem(item));
        }
        void CelebrateOnPier(float dt)
        {
            if (celebrating.Count==0) return;
            if (settle==0 && !game.Reduced && dt>0)
            {
                int count = Mathf.Clamp(bits.Length/celebrating.Count,3,18);
                foreach (var part in celebrating)
                    if (part.Item.gameObject.activeInHierarchy)
                        Confetti(root.InverseTransformPoint(part.Item.position)+Vector3.up*.83f,count,1.26f);
            }
            settle = game.Reduced ? 1 : Mathf.Min(1,settle+dt*.91f);
            float wave = Mathf.Sin(settle*4*Mathf.PI)*Mathf.Sin(settle*Mathf.PI);
            float pop = .28f*Mathf.Sin(settle*Mathf.PI);
            foreach (var part in celebrating)
                part.Item.localScale = settle>=1 ? part.Scale : Vector3.Scale(part.Scale,
                    V(1+pop-.13f*wave,1+pop+.21f*wave,1+pop-.13f*wave));
            if (settle>=1) celebrating.Clear();
        }
    }
}
