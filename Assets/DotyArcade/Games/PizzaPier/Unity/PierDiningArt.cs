using UnityEngine;
using static DotyArcade.Games.PizzaPier.PierMesh;

namespace DotyArcade.Games.PizzaPier
{
    internal static partial class PierArt
    {
        // Surf, submarine, palms and seals, in the same order as the harbor plans.
        static readonly int[] Tablecloth = { Sea, Gold, 0x95d843, 0xb292fa };
        static readonly int[] Trim = { Marine, 0xdc7316, 0x21744e, 0x6742a7 };
        static readonly int[] Napkin = { Red, 0x197cce, 0xff643b, 0xfc5698 };

        // One pedestal serves two guests. The cloth meets the next pair at a
        // 0.96 m pitch, with no stick-out handles or end caps between settings.
        public static void TablePair(PierMesh m, int theme)
        {
            int cloth = Tablecloth[theme], trim = Trim[theme], accent = Napkin[theme];
            m.Can(trim,0,.038f,0,.251f,.076f,.221f,10);
            m.Can(Wood,0,.236f,0,.088f,.355f,.115f,8);
            m.Box(Toast,0,.424f,0,.922f,.084f,.857f,.033f,default,1);
            m.Box(cloth,0,.469f,0,.94f,.064f,.88f,.031f);
            // A contrasting runner for each table. Alternate the ends of the
            // napkins and drinks so each guest gets a right-handed setting.
            if (theme == 0)
            {
                for (int j = -1; j <= 1; j++)
                    m.Box(White,j*.257f,.505f,0,.069f,.012f,.841f,.005f,default,1);
            }
            else if (theme == 1)
            {
                m.Box(Milk,0,.505f,0,.911f,.012f,.259f,.005f,default,1);
                m.Box(Honey,0,.513f,0,.907f,.009f,.061f,.004f,default,1);
            }
            else if (theme == 2)
            {
                for (int side = -1; side <= 1; side += 2)
                    m.Box(Leaf,.276f*side,.506f,0,.166f,.012f,.771f,.005f,Q(0,-12),1);
            }
            else
            {
                for (int i = -1; i <= 1; i += 2)
                    for (int j = -1; j <= 1; j += 2)
                        m.Box(0xe4d4ff,.342f*i,.505f,.202f*j,.207f,.012f,.199f,.005f,default,1);
            }
            for (int side = -1; side <= 1; side += 2)
            {
                m.Can(trim,0,.521f,.21f*side,.178f,.022f,-1,12);
                m.Can(White,0,.538f,.21f*side,.157f,.024f,.169f,12);
                m.Can(Milk,.302f*side,.545f,.126f*side,.055f,.07f,.067f,8);
                m.Can(accent,.302f*side,.581f,.126f*side,.052f,.009f,-1,8);
                m.Triangle(accent,V(-.393f*side,.521f,.332f*side),
                                    V(-.205f*side,.521f,.332f*side),V(-.335f*side,.521f,.082f*side));
            }
        }

        // Local -Z faces the plate. The seat surface is 0.28 m above the boards.
        public static void Seat(PierMesh m, int theme)
        {
            for (int side = -1; side <= 1; side += 2)
                for (int end = -1; end <= 1; end += 2)
                    m.Rod(Wood,V(.241f*side,.008f,.186f*end),V(.212f*side,.218f,.163f*end),.038f,6,.046f);
            m.Box(Trim[theme],0,.207f,0,.666f,.072f,.513f,.032f,default,1);
            m.Box(Tablecloth[theme],0,.25f,-.036f,.644f,.06f,.439f,.029f,default,1);
            m.Box(Trim[theme],0,.418f,.211f,.622f,.39f,.075f,.035f,default,1);
            m.Box(Tablecloth[theme],0,.518f,.215f,.679f,.202f,.102f,.05f);
        }

        // A shallow pie for the oven shelf and the illuminated roadside sign.
        // Its cheese and toppings face local -Z.
        static void PieEmblem(PierMesh m)
        {
            m.Can(Toast,0,0,0,.48f,.094f,-1,20,Q(90));
            m.Can(Tomato,0,0,-.052f,.42f,.027f,-1,20,Q(90));
            m.Can(Gold,0,0,-.071f,.381f,.024f,-1,20,Q(90));
            for (int i = 0; i < 6; i++)
            {
                float a = i*1.256637f;
                float r = i == 5 ? 0 : .244f;
                m.Can(Red,r*Mathf.Sin(a),r*Mathf.Cos(a),-.09f,.082f,.026f,-1,9,Q(90));
                if (i%2 == 0)
                    m.Ball(Leaf,.216f*Mathf.Sin(a+.61f),.216f*Mathf.Cos(a+.61f),-.091f,
                           .038f,.074f,.019f,7,Q(0,0,29-i*72));
            }
        }

        public static void BakeCart(PierMesh m)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                for (int end = -1; end <= 1; end += 2)
                {
                    m.Can(Navy,.408f*side,.178f,.356f*end,.178f,.122f,-1,12,Q(90));
                    m.Can(Red,.408f*side,.178f,.422f*end,.128f,.033f,-1,12,Q(90));
                    m.Bead(Gold,V(.408f*side,.178f,.431f*end),.061f);
                }
                m.Rod(Marine,V(side*.566f,.521f,.17f),V(side*.706f,.654f,.17f),.044f);
                m.Rod(Honey,V(side*.7f,.653f,-.017f),V(side*.7f,.653f,.318f),.053f,8);
            }
            m.Box(Marine,0,.388f,.051f,1.278f,.243f,.855f,.081f);
            m.Box(Sea,0,.508f,.06f,1.224f,.22f,.824f,.068f);
            m.Box(Gold,0,.428f,-.377f,1.133f,.048f,.048f,.023f);
            m.Can(Marine,-.339f,1.263f,.194f,.135f,.48f,.119f,10);
            m.Can(Milk,-.339f,1.429f,.194f,.139f,.064f,-1,10);
            m.Can(Red,-.339f,1.52f,.194f,.186f,.114f,-1,12);
            m.Can(Navy,-.339f,1.582f,.194f,.122f,.017f,-1,12);
            m.Ball(Sea,0,.64f,.126f,.61f,.633f,.388f,16);
            // Tilt the glazed arch toward the camera, with the pie on a pull-out shelf.
            m.Group(V(0,.838f,-.128f),Q(26),1,b => {
                b.Ball(Milk,0,0,0,.507f,.363f,.149f,14);
                b.Ball(Navy,0,0,-.061f,.431f,.301f,.133f,14);
                b.Ball(0xff7324,0,0,-.108f,.357f,.24f,.101f,12);
                b.Ball(Gold,0,-.052f,-.151f,.268f,.143f,.072f,12);
            });
            m.Box(Milk,0,.582f,.004f,1.379f,.098f,.996f,.045f);
            m.Box(Navy,0,.651f,-.309f,.885f,.067f,.406f,.032f,Q(-11));
            m.Group(V(0,.711f,-.31f),Q(77),.417f,PieEmblem);
        }

        public static void TipJar(PierMesh m)
        {
            m.Can(Marine,0,.083f,.04f,.447f,.166f,.499f,18);
            m.Can(0x59d9ec,0,.388f,.04f,.498f,.48f,.511f,18);
            m.Can(0x59d9ec,0,.712f,.04f,.511f,.171f,.417f,18);
            m.Can(0xb1f2f4,0,.819f,.04f,.418f,.115f,-1,18);
            m.Ring(White,0,.887f,.04f,.439f,.062f,22);
            m.Can(Marine,0,.885f,.04f,.374f,.042f,-1,18);
            // White enamel heart badge and a pair of glass streaks.
            m.Group(V(0,.556f,-.395f),Q(15),1,b => {
                b.Ball(Milk,0,0,0,.342f,.31f,.126f,16);
                for (int i = -1; i <= 1; i += 2)
                    b.Ball(Red,i*.087f,.005f,-.126f,.126f,.202f,.067f,12,Q(0,0,-i*39));
                b.Triangle(Red,V(-.143f,0,-.17f),V(.143f,0,-.17f),V(0,-.217f,-.147f));
                b.Bead(0xffb6b7,V(-.117f,.097f,-.185f),.034f,7);
            });
            for (int i = -1; i <= 1; i += 2)
            {
                m.Ring(Gold,i*.486f,.616f,.04f,.088f,.036f,10,Q(90));
                m.Ball(White,.395f*i,.508f,-.268f,.029f,.161f,.027f,8,Q(5,-42*i));
            }
            for (int i = -1; i <= 1; i++)
            {
                m.Group(V(i*.207f,.981f-.034f*Mathf.Abs(i),i == 0 ? .091f : -.042f),
                        Q(18,-14*i,-22*i),i == 0 ? .924f : .75f,Coin);
            }
        }

        public static void Billboard(PierMesh m)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                m.Box(Marine,side*.774f,.083f,0,.422f,.166f,.653f,.068f);
                m.Can(Milk,side*.774f,.749f,0,.097f,1.296f,-1,10);
                m.Can(Red,side*.774f,.306f,0,.113f,.252f,-1,10);
                m.Can(Gold,side*.774f,.96f,0,.124f,.087f,-1,10);
            }
            m.Group(V(0,1.783f,.039f),Q(21),1,b => {
                b.Box(Tomato,0,0,0,2.592f,1.408f,.245f,.122f);
                b.Box(Navy,0,0,-.114f,2.326f,1.153f,.077f,.036f);
                for (int i = -4; i <= 4; i++)
                    for (int side = -1; side <= 1; side += 2)
                        b.Can(0xfff99f,i*.285f,side*.633f,-.116f,.045f,.042f,-1,8,Q(90));
                for (int i = -1; i <= 1; i++)
                    for (int side = -1; side <= 1; side += 2)
                        b.Can(0xfff99f,side*1.226f,i*.327f,-.116f,.048f,.042f,-1,8,Q(90));
                b.Group(V(-.565f,0,-.19f),Q(0,0,-16),1.047f,PieEmblem);
                b.Box(Gold,.379f,0,-.172f,.614f,.272f,.064f,.03f);
                b.Triangle(Gold,V(.612f,.398f,-.199f),V(1.066f,0,-.199f),V(.612f,-.398f,-.199f));
            });
        }

        static void FestivalStar(PierMesh m)
        {
            // Fold each point along a high central ridge for a faceted candy finish.
            var center = V(0,0,-.086f);
            var back = V(0,0,.046f);
            for (int i = 0; i < 10; i++)
            {
                float a = i*Mathf.PI/5, b = (i+1)*Mathf.PI/5;
                float r = i%2 == 0 ? .378f : .191f;
                float s = i%2 == 0 ? .191f : .378f;
                var p = V(Mathf.Sin(a)*r,Mathf.Cos(a)*r,0);
                var q = V(Mathf.Sin(b)*s,Mathf.Cos(b)*s,0);
                m.Triangle(i%2 == 0 ? Gold : 0xffed89,center,p,q);
                m.Triangle(Honey,back,q,p);
            }
        }

        // A little parade float. Metallic stars, ribbons, flags and gift bows
        // form the silhouette, leaving the sky above clear for the celebration.
        public static void FireworkBarge(PierMesh m)
        {
            m.Box(Plum,0,-.028f,0,3.185f,.356f,1.529f,.17f);
            m.Box(0xf0518c,0,.114f,0,3.271f,.193f,1.581f,.094f);
            m.Box(Gold,0,.202f,0,3.303f,.08f,1.602f,.039f);
            m.Box(Sea,0,.259f,0,3.162f,.071f,1.493f,.034f);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = 1.428f*side;
                m.Can(Milk,x,.965f,.51f,.043f,1.384f,-1,7);
                m.Bead(Gold,V(x,1.65f,.51f),.086f);
                m.Triangle(side == 1 ? Red : 0x9666ee,V(x,1.556f,.51f),
                           V(x,1.154f,.51f),V(x-.636f*side,1.371f,.53f));
                m.Group(V(.988f*side,.302f,.049f),Q(0,-side*11),.775f,b => {
                    int wrap = side == 1 ? 0x9b75ed : 0x239edb;
                    b.Box(wrap,0,.304f,0,1.051f,.618f,1.113f,.069f);
                    b.Box(wrap,0,.637f,0,1.127f,.163f,1.185f,.045f);
                    b.Box(Gold,0,.366f,0,.212f,.739f,1.197f,.031f);
                    b.Box(Gold,0,.729f,0,1.122f,.043f,.194f,.02f);
                    for (int j = -1; j <= 1; j += 2)
                        b.Ball(Gold,.17f*j,.818f,0,.19f,.096f,.103f,8,Q(0,0,24*j));
                    b.Bead(Honey,V(0,.84f,0),.095f);
                });
            }
            m.Box(Red,0,.625f,-.136f,.964f,.698f,.998f,.063f);
            m.Box(Tomato,0,.97f,-.136f,1.043f,.166f,1.078f,.044f);
            m.Box(Milk,0,.67f,-.136f,.192f,.79f,1.096f,.023f);
            m.Box(Milk,0,1.059f,-.136f,1.031f,.032f,.216f,.015f);
            m.Can(Honey,0,1.24f,-.135f,.064f,.441f,-1,9);
            m.Group(V(0,1.461f,-.135f),Q(35),1.306f,FestivalStar);
            for (int i = -3; i <= 3; i++)
                m.Group(V(i*.444f,.135f,-.779f),Q(22),.301f,FestivalStar);
        }
    }
}
