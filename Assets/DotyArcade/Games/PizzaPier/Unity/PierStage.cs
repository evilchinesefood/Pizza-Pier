using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static DotyArcade.Games.PizzaPier.PierArt;
using static DotyArcade.Games.PizzaPier.PierMesh;
using Object = UnityEngine.Object;

namespace DotyArcade.Games.PizzaPier
{
    internal sealed partial class PierStage : IDisposable
    {
        readonly List<Object> created = new List<Object>();
        readonly Dictionary<string,Mesh> parts = new Dictionary<string,Mesh>();
        readonly Transform root;
        readonly Material clay, timber, sea, shade;
        readonly PizzaPierGame game;
        PierState S => game.S;
        public readonly Camera Camera;
        public float Time { get; private set; }
        public float Sun { get; private set; }
        public static Vector3 Place(Spot p, float height = 0) => V(p.X,height,p.Z);

        // Construction is separate from populating the scene so a partial mount can be disposed.
        public PierStage(Transform owner, PizzaPierGame source)
        {
            game = source;
            root = Node("Pizza Pier",default,owner);
            try
            {
                Camera = Node("Tabletop camera",default).gameObject.AddComponent<Camera>();
                Camera.orthographic = true;
                Camera.nearClipPlane = .2f; Camera.farClipPlane = 66;
                Camera.allowHDR = false; Camera.allowMSAA = true;
                Camera.clearFlags = CameraClearFlags.SolidColor;
                Camera.backgroundColor = Hue(0x269dd6);
                Camera.transform.localRotation = Q(51.5f);
                Camera.transform.localPosition = V(0,.55f,.12f) - Camera.transform.forward * 26;
                clay = Paint("Clay"); shade = Paint("Shade"); sea = Paint("Sea");
                timber = Paint("Clay"); timber.SetFloat("_Planks",1);
            }
            catch { Dispose(); throw; }
        }
        Material Paint(string key)
        {
            var shader = Resources.Load<Shader>("PizzaPier/" + key);
            if (!shader || !shader.isSupported) throw new InvalidOperationException("Missing Pizza Pier shader " + key);
            var paint = new Material(shader) { name = "Pizza Pier · " + key };
            created.Add(paint);
            return paint;
        }
        Transform Node(string name, Vector3 pos, Transform parent = null)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent ? parent : root, false);
            t.localPosition = pos;
            return t;
        }
        Transform Model(string name, Action<PierMesh> sculpt, Vector3 position, float scale = 1,
                        float yaw = 0, Transform parent = null, Material paint = null)
        {
            if (!parts.TryGetValue(name, out var mesh))
            {
                var m = new PierMesh();
                sculpt(m);
                mesh = m.Finish(name);
                parts.Add(name,mesh); created.Add(mesh);
            }
            var t = Node(name,position,parent);
            t.localScale = Vector3.one * scale;
            t.localRotation = Q(0,yaw);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = t.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = paint ? paint : clay;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return t;
        }
        void Shadow(Transform parent, Vector3 pos, float w, float d)
        {
            var patch = Model("Contact",m => m.Shade(0,0,0,1,1,130),pos,parent:parent,paint:shade);
            patch.localScale = V(w,1,d);
        }
        static void Show(Transform t, bool show)
        {
            if (t.gameObject.activeSelf != show) t.gameObject.SetActive(show);
        }
        public void Dispose()
        {
            if (root) { root.gameObject.SetActive(false); Object.Destroy(root.gameObject); }
            foreach (var asset in created) if (asset) Object.Destroy(asset);
            created.Clear(); parts.Clear();
        }

        readonly Transform[] plots = new Transform[3], builds = new Transform[PizzaPierGame.Plans.Length];
        readonly Transform[,] awards = new Transform[PizzaPierGame.Plans.Length,3];
        readonly Transform[] basil = new Transform[3];
        readonly Transform[] steam = new Transform[5];
        readonly Transform[] sails = new Transform[4];
        readonly Vector3[] moored = { V(-10.04f,-.657f,5.41f), V(9.87f,-.69f,-4.69f),
            V(7.23f,-.65f,7.34f), V(-9.929f,-.64f,-3.511f) };
        Transform boat, gull, spinner, halo;
        Vector3 diveTarget;
        float diveTime;
        bool flying;
        readonly Tray[] racks = new Tray[2];
        Tray freight;
        readonly Vector3[] rackPos = { V(-5.985f,.942f,-.165f), V(-3.226f,.879f,3.991f) };
        readonly Vector3[] badgePos = {
            V(-7.53f,.112f,-1.68f), V(-4.21f,.161f,3.321f), V(-7.21f,.056f,2.824f),
            V(0,.16f,3.321f), default, default, default, default, V(4.18f,.16f,3.321f),
            V(1.75f,.15f,-3.415f), V(-4.067f,.062f,-4.301f), V(-9.69f,.263f,.118f),
            V(4.371f,.093f,-4.55f), V(-1.518f,.23f,-3.445f), V(7.601f,.07f,2.746f), V(9.47f,.146f,-5.267f),
            V(-4.42f,.104f,3.32f), V(4.42f,.18f,-3.35f), V(-5.94f,.116f,1.82f), V(5.98f,.116f,-1.82f)
        };

        public void Build()
        {
            Model("Water",m => m.Box(White,0,-.15f,0,240,.3f,160,0),V(0,-.699f,0),paint:sea);
            floor = Model("Timber pier",m => Deck(m,S),default,paint:timber);
            overhang = Model("Overhang shade",Overhang,default,paint:shade);
            layout = Shape;
            kitchen = Node("Oven station",default);
            for (int i = 0; i < sails.Length; i++)
            {
                sails[i] = Model("Sailboat",Sail,moored[i],i == 0 ? .927f : .79f,i%2 == 0 ? 32 : -22);
                Shadow(sails[i],V(.082f,-.005f,0),1.271f,.608f);
            }
            for (int i = 0; i < plots.Length; i++)
                plots[i] = Model("Work site",EmptyPlot,V((i-1)*4.18f,0,4.28f));
            oven = Model("Brick oven",Oven,V(-7.434f,.087f,.235f),1.06f,-32,kitchen);
            Model("Rack",Rack,V(-5.985f,.073f,-.165f),.886f,parent:kitchen);
            counter = Model("Counter",Booth,V(6.423f,.069f,0));
            Model("Cracked pepper",m => {
                for (int i = 0; i < 3; i++)
                {
                    m.Box(Milk,0,.136f+i*.116f,0,1.083f,.106f,.813f,.035f,Q(0,i*4));
                    m.Box(Red,0,.185f+i*.116f,0,1.092f,.064f,.826f,.028f,Q(0,i*4));
                }
                m.Can(Gold,0,.462f,0,.256f,.025f,-1,8);
            },V(-6.782f,.064f,-1.441f),parent:kitchen);
            racks[0] = Stack(root,rackPos[0],.97f,11);
            for (int i = 0; i < steam.Length; i++) steam[i] = Model("Steam", m => m.Bead(Milk,default,.13f),default);
            builds[(int)Plan.Twin] = Model("Twin oven",Oven,V(-4.71f,.148f,4.39f),.797f,-15);
            var twin = builds[(int)Plan.Twin];
            Model("Rack",Rack,V(1.655f,0,-.951f),.937f,0,twin);
            racks[1] = Stack(root,rackPos[1],.821f,11);
            for(int i = 0; i < 3; i++)
                basil[i] = Model("Basil",m=>Plant(m,true),V(-7.912f+i*.691f,.012f,3.56f+i%2*.762f),1.01f);
            builds[(int)Plan.Fizz] = Model("Soda fountain",Fountain,V(0,.126f,4.047f),.914f);
            builds[(int)Plan.Picnic] = Model("Party table",Picnic,V(4.18f,.13f,4.077f),.965f);
            builds[(int)Plan.Boat] = Model("Boat dock",Dock,V(1.75f,0,-3.963f));
            builds[(int)Plan.Band] = Model("Bandstand",Band,V(-4.05f,0,-3.605f),1.071f,-9);
            builds[(int)Plan.Light] = Model("Lighthouse",Light,V(-9.7f,-.47f,.709f),1.075f,-13);
            halo = Model("Lantern glow",m => {
                m.Shade(0,0,0,1.39f,1.39f,92,0xffbe46);
                m.Shade(0,.01f,0,.776f,.776f,123,0xffee8d);
                m.Shade(0,.02f,0,1.817f,.181f,82,0xfff6bc);
            },V(0,3.8f,-.417f),parent:builds[(int)Plan.Light],paint:shade);
            halo.localRotation = Q(-38);
            builds[(int)Plan.Gull] = gull = Model("Gull buddy",Bird,default,1.09f);
            boat = Model("Pizza express",Boat,V(1.75f,-.48f,-5.661f));
            freight = Stack(boat,V(-.502f,.801f,0),.903f,6);
            Boardwalk();
            Harbor();
            for (int i = 0; i < badgePos.Length; i++)
            {
                var pt = badgePos[i];
                if (pt == default) continue;
                for (int j = 0; j < 3; j++)
                    awards[i,j] = Model("Brass studs",m => {
                        m.Can(0xcf6b0f,0,0,0,.142f,.054f,-1,10);
                        m.Can(Gold,0,.037f,0,.124f,.029f,-1,10);
                        m.Bead(Milk,V(-.037f,.061f,-.032f),.031f,6);
                    },pt+V((j-1)*.329f,0,0));
            }
            foreach (var plan in new[] { Plan.Twin, Plan.Fizz, Plan.Picnic })
                Shadow(builds[(int)plan],V(.038f,.022f,-.041f),1.865f,1.241f);
            spinner = Model("Prize base",m => {
                m.Ring(Gold,0,0,0,.592f,.049f,26);
                m.Ring(Milk,0,0,0,.47f,.033f,24);
                for(int i = 0; i < 4; i++) m.Bead(White,Polar(i*1.571f,.7f),.075f);
            },default);
            Actors();
            DiningRoom();
            PrepareEffects();
            PrepareShowcase();
            PositionShops();
        }

        public void Render(float seconds)
        {
            if (S.Page == Page.Deck) Time += seconds;
            float clock = game.Reduced ? 0 : Time;
            float scale = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
            if (Screen.safeArea.width > 0 && Screen.safeArea.height > 0)
                scale = Mathf.Min(scale, Mathf.Min(Screen.safeArea.width / 1728f, Screen.safeArea.height / 972f));
            float fit = Screen.height / (1080 * Mathf.Max(.01f,scale));
            bool shopping = S.Page == Page.Plans;
            if (shopping) DisplayPlan(fit,seconds);
            else FramePier(fit,seconds);
            Sun = S.Boardwalk ? .92f : S.Won ? .45f + (game.Reduced ? 0 : .39f * Mathf.Cos(Time * .08f)) : 0;
            sea.SetFloat("_Clock",shopping ? clock+displayClock : clock); sea.SetFloat("_Sun",Sun);
            clay.SetFloat("_Sun",Sun); timber.SetFloat("_Sun",Sun);
            if (shopping)
            {
                Fly(bits,seconds);
                return;
            }
            float pulse = 1+.197f*Mathf.Cos(clock*1.811f)+S.Level(Plan.Light)*.084f;
            halo.localScale = V(pulse,1,pulse);
            for (int i = 0; i < sails.Length; i++)
                sails[i].localPosition = moored[i] + Mooring(i) + V(.43f*Mathf.Sin(.33f*clock+2*i),.064f*Mathf.Sin(2.71f*clock+2*i),.242f*Mathf.Sin(.66f*clock+i));
            for (int i = 0; i < steam.Length; i++)
            {
                float a = Mathf.Repeat(clock*.482f+i*.2f,1);
                steam[i].localPosition = V(-7.61f-S.West+a*a*.846f,3.148f+a*1.977f,.464f+.109f*Mathf.Sin(a*7));
                steam[i].localScale = Vector3.one * (.271f+Mathf.Sin(a*Mathf.PI)*1.191f);
            }
            Show(plots[0],!S.Has(Plan.Twin)); Show(plots[1],!S.Has(Plan.Fizz)); Show(plots[2],!S.Has(Plan.Picnic));
            for (int i = 0; i < builds.Length; i++)
            {
                if (builds[i]) Show(builds[i],S.Rank[i] > 0);
                if (awards[i,0])
                    for (int j = 0; j < 3; j++) Show(awards[i,j],S.Rank[i] > j);
            }
            for (int i = 0; i < 3; i++) Show(basil[i],S.Level(Plan.Basil)>i);
            for (int i=0;i<2;i++)
            {
                racks[i].Set(S.Stock[i]);
                float scaleRack=i==0?.97f:.821f;
                racks[i].Root.localScale=V(scaleRack,scaleRack*Mathf.Min(1,6f/Mathf.Max(S.Stock[i],1)),scaleRack);
            }
            Show(spinner,S.Drop != Boost.None);
            spinner.localPosition = Place(S.DropAt,.071f);
            spinner.localRotation = Q(0,clock*68);
            if (S.Has(Plan.Gull))
            {
                float side = Mathf.Clamp(-.62f*S.Lead.Position.X,-1,1);
                var perch = Place(S.Lead.Position,1.67f) + V(1.71f*side,.168f*Mathf.Sin(clock*4),1.84f-.87f*side*side);
                if (game.Paired) perch += Separate(perch,Place(S.Mate.Position),1.42f,1);
                diveTime = game.Reduced ? 0 : Mathf.Max(0,diveTime-seconds);
                var target = Vector3.Lerp(perch,diveTarget,Mathf.Sin(diveTime*6.545f));
                gull.localPosition = !flying || game.Reduced ? target :
                    Vector3.Lerp(gull.localPosition,target,1-Mathf.Exp(-seconds*15));
                gull.localRotation = Q(diveTime*51,-37*side,-8*Mathf.Sin(clock*7));
                flying = true;
            }
            else flying = false;
            var order = S.Orders[2];
            float arrival = Mathf.Clamp01((order.Cooldown - PierState.Hz)/60f);
            float leave = Mathf.Clamp01(((11 - 2*S.Level(Plan.Boat))*60 - order.Cooldown) / 89f);
            float travel = order.Cooldown == 0 || game.Reduced ? 0 : leave < 1 ? leave*leave : -arrival*arrival;
            boat.localPosition = V(1.75f + travel*(18+S.East+S.West),-.44f+.054f*Mathf.Sin(clock*2.65f),-5.543f-S.South);
            Show(boat,S.Has(Plan.Boat) && (!game.Reduced || order.Ready));
            freight.Set(order.Ready || leave < 1 ? order.Size - order.Remaining : 0);
            TurnWheel(clock);
            HarborLife(clock);
            AnimateActors(clock,seconds);
            Service(clock,seconds);
            AnimateEffects(clock,seconds);
            CelebrateOnPier(seconds);
        }
    }
}
