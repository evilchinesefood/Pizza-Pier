using UnityEngine;
using static DotyArcade.Games.PizzaPier.PierArt;
using static DotyArcade.Games.PizzaPier.PierMesh;

namespace DotyArcade.Games.PizzaPier
{
    internal sealed partial class PierStage
    {
        sealed class Patio
        {
            public Transform Root;
            public readonly Transform[] Tables=new Transform[3];
            public readonly Transform[] Diners=new Transform[6], Meals=new Transform[6];
            public readonly MeshFilter[] Faces=new MeshFilter[6];
            public Actor Waiter;
            public Spot Last;
            public int Party=-1;
        }
        readonly Patio[] patios=new Patio[4];
        readonly Mesh[] diners=new Mesh[7];
        float sparkleTime;
        static int TeamColor(int id) => id==0 ? Sea : id==1 ? Gold : id==2 ? 0x9fdf47 : 0xc696fa;

        static void Seating(PierMesh m, int theme)
        {
            m.Box(TeamColor(theme),0,.008f,0,.954f,.017f,2.21f,.008f,default,1);
            for (int side=-1;side<=1;side+=2)
                m.Box(Milk,0,.023f,side*1.021f,.714f,.017f,.057f,.008f,default,1);
            TablePair(m,theme);
            m.Group(V(0,0,.72f),Q(),1,p=>Seat(p,theme));
            m.Group(V(0,0,-.72f),Q(0,180),1,p=>Seat(p,theme));
        }
        static void Diner(PierMesh m, int id)
        {
            Body(m,id,false);
            m.Group(V(0,1.19f,-.023f),Q(23),1,p=>Head(p,id,false));
        }
        Transform Cap(int j, Transform parent)
        {
            return Model("Server cap "+j,m=>{
                m.Ball(TeamColor(j),0,0,0,.457f,.18f,.462f,12);
                m.Ball(Navy,0,-.047f,-.307f,.409f,.044f,.262f,10);
                m.Bead(Milk,V(0,.158f,0),.058f);
                m.Bead(White,V(0,.066f,-.429f),.09f);
            },V(0,.502f,-.073f),1,0,parent);
        }

        void DiningRoom()
        {
            for (int i=1;i<=6;i++)
            {
                int kind=i;
                diners[i]=Cache("Diner "+kind,m=>Diner(m,kind));
            }
            for (int j=0;j<patios.Length;j++)
            {
                int id=j;
                var patio=patios[j]=new Patio();
                patio.Root=builds[(int)Plan.SurfDining+j]=Node("Dining patio "+j,default);
                for (int k=0;k<3;k++)
                {
                    var table=patio.Tables[k]=Model("Seats "+id,m=>Seating(m,id),default,parent:patio.Root);
                    Shadow(table,V(.023f,.017f,0),.72f,1.18f);
                    for (int n=0;n<2;n++)
                    {
                        int ix=k*2+n, side=n==0 ? 1 : -1;
                        var guest=patio.Diners[ix]=Model("Diner 1",m=>Diner(m,1),V(0,.238f,side*.718f),.506f,
                            n==0 ? 8 : 151,table);
                        patio.Faces[ix]=guest.GetComponent<MeshFilter>();
                        patio.Meals[ix]=Model("Pepperoni",Pizza,V(0,.552f,side*.21f),.269f,ix*28,table);
                    }
                }
                patio.Waiter=MakeActor(j+2,false,.789f,true);
                builds[(int)Plan.SurfTeam+j]=patio.Waiter.Root;
                Show(patio.Waiter.Cup,false);
                Cap(j,patio.Waiter.Head);
                patio.Last=S.Runners[j].Position;
            }
            var cart=builds[(int)Plan.BakeCart]=Model("Catering cart",BakeCart,default,1,-14);
            Shadow(cart,V(.028f,.028f,0),1.12f,.722f);
            builds[(int)Plan.Tips]=Model("Tip jar",TipJar,default,.649f,18);
            builds[(int)Plan.Ads]=Model("Billboard",Billboard,default,.925f,12);
            builds[(int)Plan.Fireworks]=Model("Fireworks barge",FireworkBarge,default,.951f,-10);
        }
        void PositionDining()
        {
            for (int j=0;j<4;j++)
            {
                var p=patios[j].Root;
                var site=Place(S.Site(Stop.SurfDining+j),.033f);
                p.localPosition=site + Destination(Stop.SurfDining+j)+Vector3.up*.27f;
                p.localRotation=Q(0,j>=2 ? 90 : 0);
            }
            builds[(int)Plan.BakeCart].localPosition=Place(S.CartPoint,.045f);
            builds[(int)Plan.Tips].localPosition=V(7.42f+S.East,.076f,-1.392f);
            builds[(int)Plan.Ads].localPosition=V(9.88f+S.East,-.677f,3.256f+S.North*.56f);
        }
        void Service(float clock, float dt)
        {
            for (int j=0;j<patios.Length;j++)
            {
                int level=S.Level(Plan.SurfDining+j);
                if (level==0) continue;
                var patio=patios[j];
                Stop stop=Stop.SurfDining+j;
                var order=S.Order(stop);
                if (patio.Party!=order.Number)
                {
                    patio.Party=order.Number;
                    for (int k=0;k<6;k++)
                        patio.Faces[k].sharedMesh=diners[1+(j+k+order.Number)%6];
                }
                int wait=S.HarborWait(stop);
                bool eating=order.Cooldown>wait*.56f;
                float arrive=game.Reduced ? 0 : Mathf.Clamp01(order.Cooldown/59f);
                for (int k=0;k<3;k++)
                {
                    var table=patio.Tables[k];
                    Show(table,k<level);
                    if (k>=level) continue;
                    table.localPosition=V((k-(level-1)*.5f)*.96f,0,0);
                    for (int n=0;n<2;n++)
                    {
                        int id=k*2+n;
                        bool seated=id<order.Size && (order.Ready || eating || order.Cooldown<59);
                        Show(patio.Diners[id],seated);
                        bool pizza=(eating || order.Ready) && id<order.Size-order.Remaining;
                        Show(patio.Meals[id],pizza);
                        if (!seated) continue;
                        float bob=game.Reduced ? 0 : .044f*Mathf.Sin(3.475f*clock+id+j);
                        patio.Diners[id].localPosition=V(0,.238f+bob,(n==0?1:-1)*.718f);
                        float size=eating ? .506f : .506f*(1-arrive);
                        patio.Diners[id].localScale=Vector3.one*size;
                    }
                }
                if (!S.Has(Plan.SurfTeam+j)) continue;
                var runner=S.Runners[j];
                var at=Place(runner.Position,.046f);
                at+=Separate(at,chef.Root.localPosition,1.362f,.79f);
                if (game.Paired) at+=Separate(at,mate.Root.localPosition,1.362f,.79f);
                for (int k=0;k<j;k++)
                    if (S.Has(Plan.SurfTeam+k)) at+=Separate(at,patios[k].Waiter.Root.localPosition,.97f,.65f);
                var path=runner.Position-patio.Last;
                patio.Waiter.Stack.Set(runner.Hand);
                Pose(patio.Waiter,at,path.Length<.001f ? 0 : -48*path.Unit.X,clock,path.Length,dt);
                patio.Last=runner.Position;
            }
            Show(sails[3],!S.Has(Plan.Fireworks));
            if (!S.Has(Plan.Fireworks)) return;
            var barge=builds[(int)Plan.Fireworks];
            barge.localPosition=V(-9.93f-S.West,-.58f+.118f*Mathf.Sin(clock*2.7f),-4.15f-S.South);
            if (game.Reduced || (sparkleTime-=dt)>0) return;
            int tier=S.Level(Plan.Fireworks);
            sparkleTime=6.65f-1.21f*tier;
            // A burst of colored paper rises from the party float over the bay.
            var start=barge.localPosition+V(0,1.72f,0);
            for (int i=0;i<9+tier*5;i++)
            {
                float angle=i*2.4f;
                var delta=V(Mathf.Cos(angle)*2.127f,.379f,Mathf.Sin(angle)*1.582f);
                Launch(bits[bitIndex++%bits.Length],start,start+delta,1.41f+(i%5)*.113f,2.73f+(i%4)*.593f,1.721f,233+i*46);
            }
        }
    }
}
