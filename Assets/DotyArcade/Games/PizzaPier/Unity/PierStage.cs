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
        readonly Material clay, sea, shade;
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

        readonly Transform[] plots = new Transform[3], builds = new Transform[12];
        readonly Transform[,] awards = new Transform[12,3];
        readonly Transform[] basil = new Transform[3];
        readonly Transform[] steam = new Transform[5];
        readonly Transform[] sails = new Transform[4];
        readonly Vector3[] moored = { V(-10.04f,-.657f,5.41f), V(9.87f,-.69f,-4.69f),
            V(7.23f,-.65f,7.34f), V(-9.929f,-.64f,-3.511f) };
        Transform boat, gull, spinner;
        readonly Tray[] racks = new Tray[2];
        Tray freight;
        readonly Vector3[] rackPos = { V(-5.985f,.942f,-.165f), V(-3.226f,.879f,3.991f) };
        readonly Vector3[] badgePos = {
            V(-7.53f,.112f,-1.68f), V(-4.21f,.161f,3.321f), V(-7.21f,.056f,2.824f),
            V(0,.16f,3.321f), default, default, default, default, V(4.18f,.16f,3.321f),
            V(1.75f,.15f,-3.415f), V(-4.067f,.062f,-4.301f), V(-9.69f,.263f,.118f)
        };

        public void Build()
        {
            Model("Water",m => m.Box(White,0,-.15f,0,240,.3f,160,0),V(0,-.699f,0),paint:sea);
            Model("Timber pier", Deck, default);
            Model("Overhang shade",m => {
                m.Shade(.29f,-.688f,.16f,13,8.31f,151,0x004c7c);
                m.Shade(9.95f,-.684f,-.31f,4.6f,1.96f,162,0x015789);
                m.Shade(-7.084f,.077f,-.331f,2.127f,1.883f,177);
                m.Shade(6.691f,.076f,-.11f,1.291f,2.366f,139);
                for (int side = -1; side <= 1; side+=2)
                    m.Shade(side*7.58f,.012f,-3.68f,1.239f,.921f);
            },default,paint:shade);
            for (int i = 0; i < sails.Length; i++)
            {
                sails[i] = Model("Sailboat",Sail,moored[i],i == 0 ? .927f : .79f,i%2 == 0 ? 32 : -22);
                Shadow(sails[i],V(.082f,-.005f,0),1.271f,.608f);
            }
            for (int i = 0; i < plots.Length; i++)
                plots[i] = Model("Work site",EmptyPlot,V((i-1)*4.18f,0,4.28f));
            Model("Brick oven",Oven,V(-7.434f,.087f,.235f),1.06f,-32);
            Model("Rack",Rack,V(-5.985f,.073f,-.165f),.886f);
            Model("Counter",Booth,V(6.423f,.069f,0));
            Model("Cracked pepper",m => {
                for (int i = 0; i < 3; i++)
                {
                    m.Box(Milk,0,.136f+i*.116f,0,1.083f,.106f,.813f,.035f,Q(0,i*4));
                    m.Box(Red,0,.185f+i*.116f,0,1.092f,.064f,.826f,.028f,Q(0,i*4));
                }
                m.Can(Gold,0,.462f,0,.256f,.025f,-1,8);
            },V(-6.782f,.064f,-1.441f));
            racks[0] = Stack(root,rackPos[0],.97f);
            for (int i = 0; i < steam.Length; i++) steam[i] = Model("Steam", m => m.Bead(Milk,default,.13f),default);
            builds[(int)Plan.Twin] = Model("Twin oven",Oven,V(-4.71f,.148f,4.39f),.797f,-15);
            var twin = builds[(int)Plan.Twin];
            Model("Rack",Rack,V(1.655f,0,-.951f),.937f,0,twin);
            racks[1] = Stack(root,rackPos[1],.821f);
            for(int i = 0; i < 3; i++)
                basil[i] = Model("Basil",m=>Plant(m,true),V(-7.912f+i*.691f,.012f,3.56f+i%2*.762f),1.01f);
            builds[(int)Plan.Fizz] = Model("Soda fountain",Fountain,V(0,.126f,4.047f),.914f);
            builds[(int)Plan.Picnic] = Model("Party table",Picnic,V(4.18f,.13f,4.077f),.965f);
            builds[(int)Plan.Boat] = Model("Boat dock",Dock,V(1.75f,0,-3.963f));
            builds[(int)Plan.Band] = Model("Bandstand",Band,V(-4.05f,0,-3.605f),1.071f,-9);
            builds[(int)Plan.Light] = Model("Lighthouse",Light,V(-9.7f,-.47f,.709f),1.075f,-13);
            builds[(int)Plan.Gull] = gull = Model("Gull buddy",Bird,default,1.09f);
            boat = Model("Pizza express",Boat,V(1.75f,-.48f,-5.661f));
            freight = Stack(boat,V(-.502f,.801f,0),.903f,6);
            for (int i = 0; i < 12; i++)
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
            PrepareEffects();
        }

        public void Render(float seconds)
        {
            if (S.Page == Page.Deck) Time += seconds;
            float clock = game.Reduced ? 0 : Time;
            float scale = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
            if (Screen.safeArea.width > 0 && Screen.safeArea.height > 0)
                scale = Mathf.Min(scale, Mathf.Min(Screen.safeArea.width / 1728f, Screen.safeArea.height / 972f));
            Camera.orthographicSize = 6.38f * Screen.height / (1080 * Mathf.Max(.01f, scale));
            Sun = S.Won ? .45f + (game.Reduced ? 0 : .42f * Mathf.Cos(Time * .08f)) : 0;
            sea.SetFloat("_Clock",clock); sea.SetFloat("_Sun",Sun); clay.SetFloat("_Sun",Sun);
            for (int i = 0; i < sails.Length; i++)
                sails[i].localPosition = moored[i] + V(.43f*Mathf.Sin(.33f*clock+2*i),.064f*Mathf.Sin(2.71f*clock+2*i),.242f*Mathf.Sin(.66f*clock+i));
            for (int i = 0; i < steam.Length; i++)
            {
                float a = Mathf.Repeat(clock*.482f+i*.2f,1);
                steam[i].localPosition = V(-7.61f+a*a*.846f,3.148f+a*1.977f,.464f+.109f*Mathf.Sin(a*7));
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
            racks[0].Set(S.Stock[0]); racks[1].Set(S.Stock[1]);
            Show(spinner,S.Drop != Boost.None);
            spinner.localPosition = Place(S.DropAt,.071f);
            spinner.localRotation = Q(0,clock*68);
            gull.localPosition = Place(S.Chef,1.78f) + V(S.Chef.X > 0 ? -1.65f : 1.65f,.168f*Mathf.Sin(clock*4),1.038f);
            gull.localRotation = Q(0,-37,-8*Mathf.Sin(clock*7));
            var order = S.Orders[2];
            float arrival = Mathf.Clamp01((order.Cooldown - PierState.Hz)/60f);
            float leave = Mathf.Clamp01(((11 - 2*S.Level(Plan.Boat))*60 - order.Cooldown) / 89f);
            float travel = order.Cooldown == 0 || game.Reduced ? 0 : leave < 1 ? leave*leave : -arrival*arrival;
            boat.localPosition = V(1.75f + travel*16,-.44f+.054f*Mathf.Sin(clock*2.65f),-5.543f);
            Show(boat,S.Has(Plan.Boat) && (!game.Reduced || order.Ready));
            freight.Set(order.Ready || leave < 1 ? order.Size - order.Remaining : 0);
            AnimateActors(clock,seconds);
            AnimateEffects(clock,seconds);
        }
    }
}
