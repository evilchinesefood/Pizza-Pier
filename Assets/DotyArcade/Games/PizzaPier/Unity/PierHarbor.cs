using System;
using UnityEngine;
using static DotyArcade.Games.PizzaPier.PierArt;
using static DotyArcade.Games.PizzaPier.PierMesh;
using Object = UnityEngine.Object;

namespace DotyArcade.Games.PizzaPier
{
    internal sealed partial class PierStage
    {
        Transform floor, overhang, kitchen, oven, counter, sub, seal;
        Vector4 layout;
        Vector4 Shape => new Vector4(S.West,S.East,S.North,S.South);
        readonly Vector3[] origins = new Vector3[PizzaPierGame.Plans.Length];
        Vector3 cameraStart;
        float sizeStart, pullBack;

        void Harbor()
        {
            builds[(int)Plan.Surf] = Model("Surf shop",SurfShop,V(-4.42f,.062f,4.28f));
            builds[(int)Plan.Sub] = Model("Submarine berth",SubDock,V(4.42f,.061f,-3.96f));
            builds[(int)Plan.Palms] = Model("Palm cafe",PalmCafe,V(-6.96f,.066f,1.82f),1,-19);
            builds[(int)Plan.Seal] = Model("Seal pool",SealPool,V(6.94f,.063f,-1.82f));
            sub = Model("Yellow submarine",YellowSub,default);
            seal = Model("Sunny",SealStar,V(0,.405f,0),parent:builds[(int)Plan.Seal]);
            Shadow(builds[(int)Plan.Surf],V(.08f,.01f,0),1.76f,1.13f);
            Shadow(builds[(int)Plan.Palms],V(.09f,.01f,0),1.74f,1.22f);
            Shadow(builds[(int)Plan.Seal],V(.08f,.01f,0),1.54f,1.27f);
            for (int i=0;i<builds.Length;i++)
                if (builds[i]) origins[i] = builds[i].localPosition;
        }
        Vector3 Offset(Plan plan)
        {
            switch (plan)
            {
                case Plan.Oven: case Plan.Light: return V(-S.West,0,0);
                case Plan.Twin: case Plan.Fizz: case Plan.Picnic: return V(0,0,S.North);
                case Plan.Basil: case Plan.Surf: return V(-S.West,0,S.North);
                case Plan.Boat: case Plan.Band: case Plan.Gelato: case Plan.Balloon: return V(0,0,-S.South);
                case Plan.Sub: case Plan.Ferris: return V(S.East,0,-S.South);
                case Plan.Prize: return V(S.East,0,S.North);
                case Plan.Palms: return V(-S.West,0,S.North*.5f);
                case Plan.Seal: return V(S.East,0,-S.South*.5f);
                default: return default;
            }
        }
        Vector3 Mooring(int i) => V(i==0 || i==3 ? -S.West : S.East,0,i%2==0 ? S.North : -S.South);

        void PositionShops()
        {
            sea.SetVector("_Edges",layout);
            kitchen.localPosition = Offset(Plan.Oven);
            counter.localPosition = V(6.423f+S.East,.069f,0);
            for (int i=0;i<builds.Length;i++)
            {
                var delta = Offset((Plan)i);
                if (builds[i] && i != (int)Plan.Gull) builds[i].localPosition = origins[i]+delta;
                if (!awards[i,0]) continue;
                for (int j=0;j<3;j++)
                    awards[i,j].localPosition = badgePos[i]+delta+V((j-1)*.329f,0,0);
            }
            for (int i=0;i<3;i++)
            {
                plots[i].localPosition = V((i-1)*4.18f,0,4.28f+S.North);
                basil[i].localPosition = V(-7.912f+i*.691f-S.West,.012f,3.56f+i%2*.762f+S.North);
            }
            PositionDining();
            racks[0].Root.localPosition = rackPos[0] = V(-5.985f-S.West,.942f,-.165f);
            racks[1].Root.localPosition = rackPos[1] = V(-3.226f,.879f,3.991f+S.North);
        }
        void Overhang(PierMesh m)
        {
            m.Shade(S.Center.X+.29f,-.688f,S.Center.Z+.16f,13+(S.East+S.West)*.68f,8.31f+(S.North+S.South)*.68f,151,0x004c7c);
            m.Shade(9.95f+S.East,-.684f,-.31f,4.6f,1.96f,162,0x015789);
            m.Shade(-7.084f-S.West,.077f,-.331f,2.127f,1.883f,177);
            m.Shade(6.691f+S.East,.076f,-.11f,1.291f,2.366f,139);
            m.Shade(-7.58f-S.West,.012f,-3.68f-S.South,1.239f,.921f);
            m.Shade(7.58f+S.East,.012f,-3.68f-S.South,1.239f,.921f);
        }
        // Only the deck and its contact shadow change shape. Keep every reusable prop.
        void Rebuild(Transform item, Action<PierMesh> draw)
        {
            var m = new PierMesh();
            draw(m);
            var next = m.Finish(item.name);
            var filter = item.GetComponent<MeshFilter>();
            var old = filter.sharedMesh;
            filter.sharedMesh = parts[item.name] = next;
            created.Add(next);
            created.Remove(old);
            Object.Destroy(old);
        }
        static float Zoom(Vector4 edges) => 6.38f + Mathf.Max((edges.x+edges.y)*.32f,(edges.z+edges.w)*.572f);
        void FramePier(float fit, float dt)
        {
            if (showcase.gameObject.activeSelf) CloseShowcase();
            if (layout != Shape)
            {
                cameraStart = V((layout.y-layout.x)*.5f,0,(layout.z-layout.w)*.5f);
                sizeStart = Zoom(layout);
                pullBack = .76f;
                layout = Shape;
                Rebuild(floor,m => Deck(m,S));
                Rebuild(overhang,Overhang);
                PositionShops();
            }
            pullBack = game.Reduced ? 0 : Mathf.Max(0,pullBack-dt);
            float t = 1-Mathf.Pow(pullBack/.76f,3);
            var center = Vector3.Lerp(cameraStart,Place(S.Center),t);
            Camera.orthographicSize = Mathf.Lerp(sizeStart,Zoom(layout),t)*fit;
            Camera.transform.localRotation = Q(51.5f-7.5f*Mathf.Clamp01((S.North+S.South)/7.5f));
            Camera.transform.localPosition = center+V(0,.55f,.12f)-Camera.transform.forward*26;
        }
        void HarborLife(float clock)
        {
            var order = S.Order(Stop.Sub);
            Show(sub,S.Has(Plan.Sub) && (order.Ready || !game.Reduced));
            if (S.Has(Plan.Sub))
            {
                float depart = Mathf.Clamp01((S.HarborWait(Stop.Sub)-order.Cooldown)/101f);
                float returnTrip = Mathf.Clamp01(order.Cooldown/105f);
                float dive = game.Reduced ? 0 : Mathf.SmoothStep(0,1,Mathf.Min(depart,returnTrip));
                float slide = depart<1 ? dive : -dive;
                sub.localPosition = V(4.42f+S.East+slide*3.49f,-.584f+.086f*Mathf.Sin(clock*2.08f)-dive*2.24f,-5.58f-S.South-.72f*dive);
                sub.localRotation = Q(0,-8,game.Reduced ? 0 : Mathf.Sin(clock*2.08f)*2-17*Mathf.Sin(slide*Mathf.PI));
            }
            if (S.Has(Plan.Seal))
            {
                int age = S.HarborWait(Stop.Seal)-S.Order(Stop.Seal).Cooldown;
                float leap = game.Reduced ? 0 : Mathf.Clamp01(age/68f);
                float bounce = Mathf.Sin(leap*Mathf.PI);
                seal.localPosition = V(0,.405f+.066f*Mathf.Sin(clock*3)+1.16f*bounce,0);
                seal.localRotation = Q(0,17+Mathf.Sin(clock*1.76f)*12+360*leap,5*Mathf.Sin(clock*3.53f));
            }
        }
    }
}
