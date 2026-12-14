using UnityEngine;
using static DotyArcade.Games.PizzaPier.PierMesh;
using static DotyArcade.Games.PizzaPier.PierArt;

namespace DotyArcade.Games.PizzaPier
{
    internal static partial class PierArt
    {
        static readonly int[] FestivalColors = { Red, Gold, Sea, Pink, 0x9d69fc, 0x68ca52 };
        public static void Gelato(PierMesh m)
        {
            m.Can(Toast,0,.2f,0,.032f,.425f,.165f,10);
            m.Ring(Honey,0,.391f,0,.157f,.026f,10);
            m.Bead(Pink,V(0,.473f,0),.195f,12);
            m.Bead(Milk,V(-.028f,.657f,0),.16f,10);
            m.Bead(Tomato,V(-.064f,.81f,0),.074f);
            m.Rod(Leaf,V(-.053f,.85f,0),V(.01f,.938f,0),.017f);
        }
        public static void Cart(PierMesh m)
        {
            m.Box(0xd13071,0,.479f,0,1.61f,.739f,.956f,.084f);
            m.Box(Pink,0,.608f,0,1.632f,.329f,.977f,.059f);
            m.Box(Milk,0,.911f,0,1.837f,.173f,1.049f,.052f);
            m.Rod(Plum,V(.697f,.814f,0),V(1.16f,.93f,0),.051f);
            for (int i = -1; i <= 1; i+=2)
            {
                m.Can(Plum,i*.536f,.28f,-.485f,.282f,.138f,-1,16,Q(90));
                m.Can(Milk,i*.536f,.28f,-.57f,.192f,.05f,-1,16,Q(90));
                m.Bead(Pink,V(i*.536f,.28f,-.605f),.078f,10);
            }
            for (int i = 0; i < 3; ++i)
            {
                m.Box(Plum,.482f-i*.483f,1.022f,-.035f,.44f,.071f,.698f,.037f);
                m.Box(i==0 ? Sea : i==1 ? Pink : Honey,.482f-i*.483f,1.087f,-.035f,.394f,.152f,.652f,.073f);
            }
            m.Group(V(-.562f,1.091f,.33f),Q(-5,0,12),1.33f,Gelato);
        }

        public static void PrizeMachine(PierMesh m)
        {
            m.Can(Red,0,.421f,0,.81f,.81f,.609f,18);
            m.Ring(Tomato,0,.124f,0,.791f,.068f);
            m.Ring(Milk,0,.79f,0,.699f,.099f);
            m.Box(Navy,0,.363f,-.739f,.636f,.375f,.094f,.077f);
            m.Box(Gold,0,.453f,-.81f,.439f,.114f,.085f,.036f);
            m.Ball(0x215c9e,0,1.287f,0,.641f,.658f,.641f,20);
            for (int i=0;i<26;i++)
            {
                var pt=Polar(i*2.4f,(.569f+.134f*Mathf.Sin(Mathf.PI*i/26f)))+V(0,.791f+i*.042f,0);
                m.Bead(FestivalColors[(i*5+1)%FestivalColors.Length],pt,.187f,10);
                m.Bead(White,pt+V(-.062f,.132f,-.102f),.039f,7);
            }
            m.Can(Red,0,1.949f,0,.597f,.197f,.401f);
            m.Bead(Gold,V(0,2.11f,0),.181f,12);
        }

        public static void Post(PierMesh m)
        {
            m.Can(Plum,0,.083f,0,.859f,.148f,.859f,20);
            m.Ring(White,0,.154f,0,.793f,.043f,22);
            m.Can(0xbd8bff,0,.168f,0,.684f,.027f,-1,18);
            m.Rod(White,V(-.322f,.195f,-.19f),V(0,.195f,.227f),.069f);
            m.Rod(White,V(.322f,.195f,-.19f),V(0,.195f,.227f),.069f);
        }
        public static void AirMail(PierMesh m)
        {
            m.Box(Wood,0,.197f,0,.894f,.468f,.711f,.092f);
            m.Box(Toast,0,.392f,0,.96f,.125f,.799f,.044f);
            for(int i=-1;i<=1;i++)
            {
                m.Box(Honey,i*.271f,.189f,-.356f,.061f,.35f,.044f,.017f);
                var center = V(i*.429f,i==0?1.823f:1.531f,i==0?.151f:-.048f);
                int color = i==0 ? 0x9365ff : i<0 ? Red : Sea;
                m.Rod(Milk,V(i*.372f,.418f,-.134f),center,.024f,6);
                m.Ball(color,center.x,center.y,center.z,.41f,.5f,.41f,16);
                m.Can(color,center.x,center.y-.506f,center.z,.076f,.112f,.047f,8);
                m.Ball(White,center.x-.154f,center.y+.316f,center.z-.229f,.069f,.051f,.088f,9,Q(-34,0,30));
            }
        }

        public static void Funfair(PierMesh m)
        {
            m.Can(Marine,0,.194f,0,1.382f,.388f,1.33f,25);
            m.Ring(White,0,.375f,0,1.268f,.088f,28);
            m.Can(Red,0,.406f,0,1.183f,.135f,-1,22);
            for(int side=-1;side<=1;side+=2)
            {
                m.Rod(Milk,V(side*.837f,.417f,-.54f),V(0,2.144f,.249f),.084f);
                m.Rod(Sea,V(side*.877f,.457f,.528f),V(0,2.144f,.278f),.076f);
                m.Bead(Gold,V(side*.863f,.504f,-.522f),.148f);
            }
        }

        public static void Wheel(PierMesh m)
        {
            m.Ring(0x612986,0,0,0,1.291f,.093f,40,Q(90));
            m.Ring(Red,0,0,-.075f,1.29f,.044f,40,Q(90));
            m.Ring(Milk,0,0,-.056f,1.011f,.033f,40,Q(90));
            for(int i=0;i<32;++i)
            {
                float a = i*Mathf.PI/16;
                var point=V(Mathf.Cos(a)*1.29f,Mathf.Sin(a)*1.29f,-.104f);
                m.Bead(i%2==0?Gold:Milk,point,.058f,7);
                if (i%4==0) m.Rod(i%8==0?Honey:Sea,default,point,.051f,7);
            }
            m.Can(White,0,0,-.075f,.413f,.213f,.315f,16,Q(90));
            m.Can(Tomato,0,0,-.196f,.279f,.113f,-1,18,Q(90));
            m.Bead(Gold,V(0,0,-.289f),.171f);
        }
        public static void Cabin(PierMesh m, int index)
        {
            int color = FestivalColors[index%FestivalColors.Length];
            m.Rod(Navy,default,V(0,-.27f,0),.027f,6);
            m.Can(color,0,-.348f,0,.169f,.228f,.239f,10);
            m.Ring(White,0,-.22f,0,.229f,.033f,12);
            m.Can(color,0,-.038f,0,.266f,.129f,.115f,12);
            m.Bead(Honey,V(0,.047f,0),.064f,7);
        }
    }

    internal sealed partial class PierStage
    {
        Transform balloon, wheel;
        readonly Transform[] cabins = new Transform[8];
        Tray mail;

        void Boardwalk()
        {
            builds[(int)Plan.Gelato] = Model("Gelato cart",Cart,V(4.826f,.05f,-3.79f),.945f,-10);
            builds[(int)Plan.Balloon] = Model("Balloon post",Post,V(-1.527f,.067f,-4.17f),1.089f);
            builds[(int)Plan.Prize] = Model("Prize machine",PrizeMachine,V(7.667f,.06f,4.063f),.90f);
            var fair = builds[(int)Plan.Ferris] = Model("Fairground",Funfair,V(9.456f,-.544f,-4.35f),.949f);
            Shadow(fair,V(.149f,-.095f,-.052f),1.614f,1.385f);
            Shadow(builds[(int)Plan.Gelato],V(.106f,.011f,0),1.41f,.81f);
            Shadow(builds[(int)Plan.Prize],V(.093f,.018f,0),1.099f,1.164f);
            balloon = Model("Flying post",AirMail,default,.983f);
            mail = Stack(balloon,V(0,.424f,-.173f),.605f,4);
            var bearing = Node("Axle",V(0,2.15f,.16f),fair);
            bearing.localRotation = Q(34,-9);
            wheel = Model("Wheel",Wheel,default,parent:bearing);
            for(int i=0;i<cabins.Length;i++)
            {
                int k=i;
                cabins[i] = Model("Gondola " + i,m => Cabin(m,k),default,parent:bearing);
            }
        }
        void TurnWheel(float clock)
        {
            Show(sails[1],!S.Boardwalk);
            var order = S.Orders[3];
            if (S.Has(Plan.Balloon))
            {
                float age = S.AirTime - order.Cooldown;
                float launch = !order.Ready && !game.Reduced ? Mathf.Clamp01(age/102f) : 0;
                float land = !order.Ready && !game.Reduced ? Mathf.Clamp01((88-order.Cooldown)/88f) : 0;
                Show(balloon,order.Ready || (!game.Reduced && (launch<1 || land>0)));
                float away = launch - land;
                balloon.localPosition = V(-1.519f-(11.85f+S.West)*away,.314f+.064f*Mathf.Sin(clock*3.16f)+away*(2+8.4f*away),
                                          -4.79f-S.South-1.958f*away);
                balloon.localRotation = Q(0,-13+Mathf.Sin(clock*1.633f)*9,3*Mathf.Sin(clock*2));
                mail.Set(land>0 ? 0 : order.Size-order.Remaining);
            }
            else Show(balloon,false);
            if (S.Boardwalk) SpinWheel(wheel,cabins,clock);
        }
        void SpinWheel(Transform rim, Transform[] cars, float clock)
        {
            float angle=clock*19;
            rim.localRotation=Q(0,0,angle);
            for(int i=0;i<cars.Length;i++)
            {
                float phase=(angle+i*45)*Mathf.Deg2Rad;
                cars[i].localPosition=V(Mathf.Cos(phase)*1.291f,Mathf.Sin(phase)*1.291f,-.211f);
                cars[i].localRotation=Q(0,0,game.Reduced?0:6*Mathf.Sin(clock*2.75f+i));
            }
        }
    }
}
