using UnityEngine;
using static DotyArcade.Games.PizzaPier.PierMesh;

namespace DotyArcade.Games.PizzaPier
{
    internal static partial class PierArt
    {
        public static void SurfShop(PierMesh m)
        {
            // Two boards lean back in their stand, clear of the shaded service counter.
            m.Box(Wood,-.795f,.078f,-.375f,1.296f,.156f,.871f,.06f);
            m.Box(Toast,-.77f,.597f,.113f,1.183f,.131f,.144f);
            m.Group(V(-1.055f,.978f,-.199f),Q(23,-6,11),1,b => Surfboard(b,Sea,Gold));
            m.Group(V(-.483f,.836f,-.379f),Q(27,6,-6),.87f,b => Surfboard(b,Red,Pink));
            m.Box(Marine,.625f,.358f,-.088f,1.50f,.706f,1.176f,.112f);
            m.Box(Sea,.625f,.428f,-.099f,1.53f,.421f,1.187f,.073f);
            m.Box(Milk,.625f,.731f,-.118f,1.662f,.134f,1.311f,.062f);
            for (int i = -1; i <= 1; i += 2)
            {
                m.Can(Wood,.61f+i*.674f,1.342f,.486f,.062f,1.334f,-1,8);
                m.Bead(Gold,V(.61f+i*.674f,2.089f,.486f),.085f);
            }
            for (int j = -3; j <= 3; j++)
            {
                int cloth = j%2 == 0 ? Milk : 0xfd6c37;
                float x = .61f + j*.26f;
                m.Box(cloth,x,1.881f,.329f,.264f,.135f,1.195f,.043f,Q(-19));
                m.Ball(cloth,x,1.644f,-.212f,.133f,.163f,.098f,8);
            }
            // Folded towels and a life ring hung over the front of the counter.
            for (int j = 0; j < 3; j++)
                m.Box(j == 1 ? Milk : Pink,.986f,.851f+.102f*j,-.31f,.622f,.117f,.473f,.056f,Q(0,5*j));
            m.Group(V(.319f,.435f,-.731f),Q(-71),1,b => {
                b.Ring(Red,0,0,0,.275f,.088f,16);
                for (int k = 0; k < 4; k++)
                {
                    var pt = Polar(k*Mathf.PI/2,.275f);
                    b.Box(White,pt.x,0,pt.z,.108f,.18f,.184f,.043f,Q(0,k*90));
                }
            });
        }

        static void Surfboard(PierMesh m, int face, int stripe)
        {
            m.Ball(Milk,0,0,0,.305f,.984f,.098f,16);
            m.Ball(face,0,0,-.041f,.273f,.923f,.081f,16);
            m.Ball(Milk,0,0,-.074f,.033f,.912f,.057f,10);
            for (int i = 0; i < 2; i++)
                m.Box(i == 0 ? stripe : Milk,0,-.197f-.175f*i,-.108f,.494f-.046f*i,.137f-.07f*i,.059f,.022f,Q(0,0,21));
        }

        public static void SubDock(PierMesh m)
        {
            m.Box(Navy,0,.067f,0,2.58f,.126f,1.492f,.057f);
            for (int j = -3; j <= 3; j++)
                m.Box(j%2 == 0 ? 0x2476c7 : 0x3f9bde,j*.359f,.136f,0,.348f,.106f,1.437f,.038f);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side*1.069f;
                for (int i = -1; i <= 1; i += 2)
                {
                    float z = i*.487f;
                    m.Can(Navy,x,.323f,z,.142f,.296f,-1,10);
                    m.Can(Milk,x,.379f,z,.151f,.076f,-1,10);
                    m.Can(Honey,x,.491f,z,.209f,.104f,.193f,12);
                    m.Can(Gold,x,.549f,z,.168f,.034f,-1,12);
                }
                Rope(m,V(x,.411f,-.485f),V(x,.411f,.485f),.142f);
                m.Box(Milk,side*.717f,.193f,0,.072f,.025f,1.391f,.012f);
                m.Box(Gold,side*.192f,.207f,-.085f,.172f,.037f,.617f,.017f,Q(0,side*48));
            }
            m.Box(Gold,0,.205f,.196f,.188f,.032f,.579f,.015f);
        }

        // The hull straddles the water plane. Angle the portholes upward so the glass
        // and its reflections read even when the entire expanded pier is in view.
        public static void YellowSub(PierMesh m)
        {
            m.Ball(Honey,.124f,.247f,0,1.144f,.496f,.529f,20);
            m.Ball(0xffd12e,.127f,.316f,0,1.144f,.485f,.545f,20);
            m.Box(Red,-.857f,.496f,0,.351f,.66f,.109f,.05f,Q(0,0,18));
            m.Ball(Tomato,-.772f,.182f,0,.273f,.088f,.625f,12);
            m.Rod(Navy,V(-1.221f,.259f,0),V(-.899f,.259f,0),.064f,8);
            for (int i = 0; i < 3; i++)
                m.Group(V(-1.168f,.26f,0),Q(i*120),1,b =>
                    b.Ball(Red,0,.159f,0,.065f,.188f,.075f,8,Q(0,26,-6)));
            m.Bead(Gold,V(-1.216f,.26f,0),.082f);
            m.Box(Honey,.069f,.791f,.049f,.684f,.38f,.503f,.134f);
            m.Box(Gold,.069f,.918f,.049f,.689f,.194f,.517f,.086f);
            m.Can(Marine,.062f,1.083f,.049f,.085f,.306f,-1,10);
            m.Bead(Marine,V(.062f,1.224f,.049f),.09f);
            m.Rod(Marine,V(.062f,1.224f,.049f),V(.296f,1.224f,.049f),.09f,10);
            m.Rod(Red,V(.247f,1.224f,.049f),V(.369f,1.224f,.049f),.124f,12);
            m.Rod(Navy,V(.367f,1.224f,.049f),V(.396f,1.224f,.049f),.084f,10);
            for (int j = -1; j <= 1; j++)
            {
                float d = j == 0 ? 1 : .886f;
                m.Group(V(.131f+.493f*j,.31f+.322f*d,-.408f*d),Q(39,-14*j),d,b => {
                    b.Can(Navy,0,0,0,.219f,.13f,-1,16,Q(90));
                    b.Ring(Milk,0,0,-.077f,.17f,.027f,16,Q(90));
                    b.Ball(0x157caf,0,0,-.081f,.15f,.15f,.058f,12);
                    b.Bead(White,V(-.054f,.045f,-.131f),.045f);
                });
            }
        }

        public static void PalmCafe(PierMesh m)
        {
            // A curved coconut palm frames the left end of the thatch roof.
            var top = V(-.628f,2.039f,.183f);
            var prev = V(-1.011f,.02f,.238f);
            for (int i = 1; i <= 6; i++)
            {
                float t = i/6f;
                var next = V(top.x-.384f*(1-t*t),t*top.y,top.z+.055f*(1-t));
                m.Rod(i%2 == 0 ? Toast : Wood,prev,next,.126f-.034f*t,9,.148f-.04f*t);
                prev = next;
            }
            for (int i = 0; i < 8; i++)
            {
                float angle = Mathf.PI*.25f*i+.125f;
                var outwards = Polar(angle);
                var across = V(-outwards.z,0,outwards.x);
                var peak = top+outwards*.353f+V(0,i%2 == 0 ? .383f : .169f,0);
                var tip = top+outwards*.724f+V(0,i%2 == 0 ? -.127f : -.29f,0);
                for (int side = -1; side <= 1; side += 2)
                {
                    int leaf = side == 1 ? (i%2 == 0 ? 0x8fd836 : Leaf) : 0x1e9958;
                    var edge = peak+across*(.154f*side)-V(0,.093f,0);
                    m.Triangle(leaf,top,edge,peak);
                    m.Triangle(leaf,edge,tip,peak);
                }
            }
            for (int i = -1; i <= 1; i++)
                m.Bead(Dark,top+V(i*.16f,-.209f+.11f*Mathf.Abs(i),-.104f),.137f,10);

            m.Box(0x8f4025,.241f,.348f,-.168f,1.959f,.664f,1.182f,.083f);
            for (int j = -4; j <= 4; j++)
                m.Can(j%2 == 0 ? Toast : Honey,.241f+j*.201f,.358f,-.741f,.099f,.604f,-1,8);
            m.Box(Sea,.241f,.668f,-.168f,2.036f,.136f,1.306f,.059f);
            m.Box(Milk,.241f,.756f,-.168f,2.042f,.091f,1.313f,.041f);
            for (int j = -1; j <= 1; j += 2)
                m.Can(Wood,.564f+.624f*j,1.228f,.366f,.064f,1.094f,-1,8);
            m.Box(Wood,.543f,1.648f,.491f,1.59f,.159f,.767f,.064f,Q(-28));
            for (int j = -4; j <= 4; j++)
                m.Box(j%2 == 0 ? Honey : Gold,.549f+.174f*j,1.747f,.481f,.18f,.174f,.96f-.082f*(j%2),.076f,Q(-28));
            // A pineapple, a watermelon wedge and two drinks on the serving ledge.
            m.Ball(Honey,-.449f,1.057f,-.295f,.21f,.266f,.191f,12);
            for (int i = -2; i <= 2; i++)
                m.Ball(i%2 == 0 ? Leaf : 0x81cd31,-.449f+.062f*i,1.354f,-.295f,.063f,.165f,.056f,8,Q(0,0,-i*23));
            m.Group(V(.073f,1.065f,-.489f),Q(31,-5),1,b => {
                for (int i = 0; i < 9; i++)
                {
                    var a = Polar(i*Mathf.PI/9);
                    var c = Polar((i+1)*Mathf.PI/9);
                    for (int row = 0; row < 3; row++)
                    {
                        var p = V(0,0,-row*.012f);
                        float r = .335f-.037f*row;
                        b.Triangle(row == 0 ? Leaf : row == 1 ? Milk : Red,p,p+V(a.z,-a.x,0)*r,p+V(c.z,-c.x,0)*r);
                    }
                }
                for (int i = -1; i <= 1; i++)
                    b.Bead(Ink,V(.126f*i,-.159f+.069f*Mathf.Abs(i),-.033f),.024f,6);
            });
            for (int i = 0; i < 2; i++)
            {
                float x = .612f+.37f*i;
                m.Can(i == 0 ? Pink : Honey,x,1.018f,-.272f,.108f,.428f,.168f,10);
                m.Can(White,x,1.237f,-.272f,.177f,.059f,-1,10);
                m.Rod(Sea,V(x,1.245f,-.272f),V(x+.077f,1.493f,-.272f),.025f,6);
                m.Bead(Red,V(x-.099f,1.291f,-.278f),.069f);
            }
        }

        public static void SealPool(PierMesh m)
        {
            m.Can(Marine,0,.097f,0,.965f,.192f,1.023f,24);
            m.Can(0x248be0,0,.253f,0,1.018f,.204f,.996f,24);
            m.Ring(Gold,0,.247f,0,1.003f,.037f,24);
            m.Can(0x28d8de,0,.37f,0,.904f,.07f,-1,24);
            m.Ring(0x88f6f4,0,.409f,0,.621f,.016f,24);
            m.Ring(White,0,.413f,0,.391f,.013f,20);
            m.Ring(0xff5e65,0,.383f,0,.906f,.121f,24);
            for (int i = 0; i < 8; i++)
            {
                var a = Polar(i*Mathf.PI*.25f,.907f);
                m.Box(Milk,a.x,.391f,a.z,.326f,.248f,.253f,.116f,Q(0,-i*45));
            }
            // Board from the left. A yellow starfish grips the opposite rim.
            for (int j = 0; j < 3; j++)
            {
                float x = -1.174f+.119f*j, h = .111f+.119f*j;
                m.Box(0x176eb7,x,h/2,-.145f,.169f,h,.732f,.034f);
                m.Box(Gold,x,h,-.145f,.158f,.052f,.783f,.023f);
            }
            var center = V(1.003f,.445f,-.196f);
            m.Bead(Honey,center,.108f);
            for (int i = 0; i < 5; i++)
                m.Rod(Gold,center,center+Polar(i*Mathf.PI*.4f,.243f),.099f,7,.022f);
        }

        public static void SealStar(PierMesh m)
        {
            // Sunny's face matches the visitor at the counter. Her flippers are
            // spread out for balance and the beach ball sits on her crown.
            const int coat = 0x96c7ce;
            m.Ball(coat,0,.359f,0,.284f,.359f,.262f,14);
            m.Ball(Milk,0,.303f,-.117f,.208f,.298f,.181f,12);
            for (int side = -1; side <= 1; side += 2)
            {
                m.Ball(0x6398b6,side*.374f,.371f,-.027f,.271f,.094f,.136f,10,Q(0,9*side,side*17));
                m.Ball(coat,side*.116f,.074f,.248f,.102f,.071f,.253f,10,Q(0,27*side));
            }
            m.Ring(Red,0,.513f,0,.253f,.062f,12);
            m.Bead(Gold,V(0,.468f,-.306f),.072f);
            m.Group(V(0,.805f,0),Q(38),.624f,b => Head(b,6,false));
            m.Group(V(0,1.494f,.014f),Q(-23,13,18),.334f,BeachBall);
        }

        static void BeachBall(PierMesh m)
        {
            // Six curved panels meet at two white buttons.
            Vector3 Point(int i, int j)
            {
                float a = (j-4)*Mathf.PI/8;
                return Polar(i*Mathf.PI/9,Mathf.Cos(a))+Vector3.up*Mathf.Sin(a);
            }
            for (int i = 0; i < 18; i++)
            {
                int panel = i/3;
                int color = panel%2 == 1 ? Milk : panel == 0 ? Red : panel == 2 ? Gold : 0x188cec;
                for (int j = 0; j < 8; j++)
                {
                    var a = Point(i,j); var b = Point(i+1,j);
                    var c = Point(i,j+1); var d = Point(i+1,j+1);
                    if (j > 0) m.Triangle(color,a,c,b);
                    if (j < 7) m.Triangle(color,b,c,d);
                }
            }
            m.Can(White,0,0,0,.177f,2.01f,-1,10);
        }
    }
}
