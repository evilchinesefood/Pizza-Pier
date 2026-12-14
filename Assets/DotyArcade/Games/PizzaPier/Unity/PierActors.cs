using System;
using UnityEngine;
using static DotyArcade.Games.PizzaPier.PierArt;
using static DotyArcade.Games.PizzaPier.PierMesh;

namespace DotyArcade.Games.PizzaPier
{
    internal sealed partial class PierStage
    {
        sealed class Tray
        {
            public readonly Transform Root;
            public readonly Transform[] Pies;
            public Tray(Transform parent, int count) { Root = parent; Pies = new Transform[count]; }
            public void Set(int count)
            {
                for (int i = 0; i < Pies.Length; i++) Show(Pies[i],i<count);
                Show(Root,count>0);
            }
        }
        Tray Stack(Transform parent, Vector3 at, float scale, int limit = 5)
        {
            var stack = new Tray(Node("Pizza stack",at,parent),limit);
            stack.Root.localScale = Vector3.one * scale;
            for (int i = 0; i < limit; i++)
                stack.Pies[i] = Model("Pepperoni",Pizza,V(0,i*.229f,0),1,i*26,stack.Root);
            return stack;
        }

        sealed class Actor
        {
            public Transform Root, Torso, Head, Left, Right, Cup;
            public MeshFilter HeadMesh, CoatMesh;
            public Tray Stack;
            public int Kind;
            public float Stride, Turn;
        }
        Actor chef, waiter;
        readonly Actor[] queue = new Actor[4], guests = new Actor[2];
        readonly Mesh[] heads = new Mesh[7], bodies = new Mesh[7];
        Mesh paws, skates;
        Transform marker;
        int lastSale = -1;
        float servedAgo = 1;
        Spot lastChef, lastPorter;

        Actor MakeActor(int kind, bool cook, float scale, bool tray)
        {
            var parent = Node(cook ? "Miso the chef" : "Pier friend",default);
            parent.localScale = Vector3.one*scale;
            var actor = new Actor { Root = parent, Kind = kind };
            Shadow(parent,V(.103f,.046f,-.045f),.817f,.636f);
            Shadow(parent,V(0,.047f,-.029f),.464f,.392f);
            actor.Torso = Model(cook ? "Apron" : "Shirt " + kind, m => Body(m,kind,cook),default,parent:parent);
            actor.Head = Model(cook ? "Miso" : "Guest " + kind,m => Head(m,kind,cook),V(0,1.29f,-.032f),parent:actor.Torso);
            actor.Head.localRotation = Q(32);
            actor.HeadMesh = actor.Head.GetComponent<MeshFilter>();
            actor.CoatMesh = actor.Torso.GetComponent<MeshFilter>();
            actor.Left = Model("Paws",m => Foot(m,false),V(-.18f,0,0),parent:parent);
            actor.Right = Model("Paws",m => Foot(m,false),V(.18f,0,0),parent:parent);
            if (tray)
            {
                actor.Stack = Stack(parent,V(.722f,.675f,-.176f),.857f);
                actor.Cup = Model("Soda",Cup,V(-.566f,.583f,-.292f),.926f,parent:parent);
            }
            return actor;
        }

        Mesh Cache(string name, Action<PierMesh> shape)
        {
            if (parts.TryGetValue(name,out var existing)) return existing;
            var m = new PierMesh();
            shape(m);
            var mesh = m.Finish(name);
            parts.Add(name,mesh);
            created.Add(mesh);
            return mesh;
        }
        void Actors()
        {
            for (int i = 1; i < 7; i++)
            {
                int k = i;
                heads[i] = Cache("Guest " + k,m => Head(m,k,false));
                bodies[i] = Cache("Shirt " + k,m => Body(m,k,false));
            }
            chef = MakeActor(0,true,1.078f,true);
            waiter = MakeActor(1,false,.862f,true);
            paws = parts["Paws"];
            skates = Cache("Roller skates",m=>Foot(m,true));
            marker = Model("Player ring",m => {
                m.Ring(Marine,0,0,0,.743f,.079f,30);
                m.Ring(White,0,.036f,0,.743f,.04f,30);
            },default);
            for (int i = 0; i < queue.Length; i++) queue[i] = MakeActor(i+1,false,.80f,false);
            for (int i = 0; i < guests.Length; i++) guests[i] = MakeActor(i+4,false,.808f,false);
            lastChef = S.Chef; lastPorter = S.Porter;
        }

        static void Guest(Actor a, int kind, Mesh face, Mesh shirt)
        {
            if (a.Kind == kind) return;
            a.HeadMesh.sharedMesh = face; a.CoatMesh.sharedMesh = shirt; a.Kind = kind;
        }
        void Pose(Actor actor, Vector3 point, float angle, float clock, float distance, float step)
        {
            bool reduced = game.Reduced;
            actor.Root.localPosition = point;
            actor.Turn = reduced ? angle : Mathf.MoveTowardsAngle(actor.Turn,angle,step*492);
            actor.Stride += 5.1f*distance;
            float wave = reduced || distance < .001f ? 0 : Mathf.Sin(actor.Stride);
            float bob = reduced ? 0 : .079f*Mathf.Abs(wave)+.02f*Mathf.Sin(clock*3.7f+actor.Kind);
            var turn = Q(0,actor.Turn,2.5f*wave);
            actor.Torso.localRotation = turn;
            actor.Torso.localPosition = V(0,bob,0);
            actor.Left.localPosition = turn*V(-.184f,Mathf.Max(wave,0)*.184f,-.162f*wave);
            actor.Right.localPosition = turn*V(.184f,Mathf.Max(-wave,0)*.184f,.162f*wave);
            actor.Left.localRotation = actor.Right.localRotation = turn;
            if (actor.Stack == null) return;
            float side = actor.Turn >= 0 ? -1 : 1;
            actor.Stack.Root.localPosition = V(.729f*side,.662f+bob,-.248f);
            actor.Stack.Root.localRotation = Q(0,actor.Stride*3,2.4f*wave);
            actor.Cup.localPosition = V(-.55f*side,.587f+bob,-.306f);
        }
        void AnimateActors(float clock, float dt)
        {
            var shoe = S.Has(Plan.Wheels) ? skates : paws;
            if (chef.Left.GetComponent<MeshFilter>().sharedMesh != shoe)
            {
                chef.Left.GetComponent<MeshFilter>().sharedMesh = shoe;
                chef.Right.GetComponent<MeshFilter>().sharedMesh = shoe;
            }
            marker.localPosition = Place(S.Chef,.026f);
            chef.Stack.Set(S.Hand);
            Show(chef.Cup,S.Hand>0 && (S.Drinks>0 || S.Active(Boost.Soda)));
            float speed = (S.Chef-lastChef).Length;
            Pose(chef,Place(S.Chef,.038f),-S.Facing.X*(speed > 0 ? 57 : 22),clock,speed,dt);
            lastChef = S.Chef;
            Show(waiter.Root,S.Has(Plan.Porter));
            if (S.Has(Plan.Porter))
            {
                waiter.Stack.Set(S.StaffHand);
                Show(waiter.Cup,false);
                Pose(waiter,Place(S.Porter,.043f),S.StaffHand>0 ? -51 : 51,clock,(S.Porter-lastPorter).Length,dt);
                lastPorter = S.Porter;
            }
            int sale = S.Orders[0].Number;
            if (lastSale != sale) { lastSale = sale; servedAgo = S.Orders[0].Ready ? 1 : 0; }
            servedAgo = game.Reduced ? 1 : Mathf.Min(1,servedAgo+dt*1.44f);
            for (int j = -1; j < 3; j++)
            {
                var a = queue[j+1];
                bool leaving = j < 0;
                Show(a.Root,!leaving || servedAgo < 1);
                if (leaving && servedAgo >= 1) continue;
                int kind = 1 + (sale+j)%6;
                Guest(a,kind,heads[kind],bodies[kind]);
                float travel = 1-Mathf.SmoothStep(0,1,servedAgo);
                var spot = leaving ? V(7.851f+2.58f*servedAgo,.081f,-1.38f*Mathf.Min(1,servedAgo*2)) :
                    V(7.856f+(j+travel)*1.218f,.072f,.061f);
                Pose(a,spot,leaving ? -58 : 39,clock,servedAgo < 1 ? dt*1.92f : 0,dt);
            }
            for (int i = 0; i < guests.Length; i++)
            {
                var a = guests[i];
                Show(a.Root,S.Has(Plan.Picnic));
                if (!S.Has(Plan.Picnic)) continue;
                int kind = 1+(3+S.Orders[1].Number+i)%6;
                Guest(a,kind,heads[kind],bodies[kind]);
                float side = i*2-1;
                float rest = S.Orders[1].Ready || game.Reduced ? 0 : .12f*Mathf.Abs(Mathf.Sin(6*clock));
                Pose(a,V(4.18f+1.19f*side,.184f+rest,3.953f),side*44,clock,0,dt);
            }
        }
    }
}
