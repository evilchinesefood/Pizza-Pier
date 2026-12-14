using UnityEngine;
using static DotyArcade.Games.PizzaPier.PierMesh;

namespace DotyArcade.Games.PizzaPier
{
    internal static partial class PierArt
    {
        public static void Oven(PierMesh m)
        {
            m.Box(Dark,0,.469f,0,2.162f,.85f,1.94f,.082f);
            m.Box(0xb94829,0,.563f,0,2.174f,.622f,1.951f,.084f);
            for (int j = -2; j <= 2; j++)
                m.Rod(Wood,V(j*.287f,.443f,-1.025f),V(j*.287f,.445f,-.77f),.126f,9);
            m.Box(Milk,0,.941f,0,2.46f,.218f,2.216f,.091f);
            m.Can(0xad3822,0,2.124f,.291f,.316f,1.36f,.287f,10);
            m.Can(Tomato,0,2.739f,.291f,.385f,.168f,.383f,10);
            m.Can(0x583136,0,2.836f,.291f,.275f,.054f,.279f,10);
            m.Ball(0xf45831,0,1.161f,.012f,1.13f,1.20f,1.05f,22);
            for (int i = -4; i <= 4; i++)
            {
                float a = i*.339f;
                m.Box(i%2 == 0 ? Milk : 0xffce8b,.654f*Mathf.Sin(a),1.126f+.677f*Mathf.Cos(a),
                      -.845f,.245f,.209f,.36f,.039f,Q(0,0,-a*Mathf.Rad2Deg));
            }
            m.Ball(0x521c23,0,1.162f,-.926f,.608f,.551f,.19f,16);
            m.Ball(0xfc5e16,0,1.143f,-1.031f,.47f,.345f,.16f,14);
            for (int j = -1; j <= 1; j++)
            {
                m.Ball(Honey,j*.22f,1.236f,-1.155f,.124f,.159f,.091f,9);
                m.Can(Gold,j*.202f,1.378f,-1.139f,.129f,.235f + (j==0 ? .177f : 0),.008f,7,Q(0,0,-12));
            }
            m.Box(Dark,0,1.002f,-1.052f,1.815f,.145f,.499f,.039f);
        }
        public static void Rack(PierMesh m)
        {
            m.Box(Marine,0,.402f,0,1.372f,.733f,1.616f,.106f);
            m.Box(Sea,0,.457f,0,1.398f,.428f,1.651f,.055f);
            m.Box(Milk,0,.821f,0,1.523f,.173f,1.69f,.078f);
            m.Can(Wood,0,.927f,0,.702f,.066f,.686f,24);
            m.Can(Toast,0,.976f,0,.651f,.043f,.648f,24);
        }
        public static void Booth(PierMesh m)
        {
            m.Box(Marine,0,.423f,0,1.45f,.814f,3.474f,.09f);
            for (int i = -3; i <= 3; i++)
                m.Box(Sea,0,.462f,i*.469f,1.494f,.665f,.44f,.035f);
            m.Box(Wood,0,.839f,0,1.674f,.154f,3.723f,.059f);
            m.Box(Milk,0,.941f,0,1.769f,.112f,3.768f,.048f);
            m.Box(0xffb561,0,1.003f,-.244f,1.321f,.063f,1.436f,.03f);
            for (int j = -1; j <= 1; j+=2)
            {
                m.Can(Red,j*.639f,1.976f,1.465f,.061f,2.054f,.060f,8);
                m.Bead(Honey,V(j*.639f,3.026f,1.46f),.098f);
            }
            for (int i = -3; i <= 3; i++)
            {
                int cloth = i%2==0 ? Milk : Red;
                m.Box(cloth,i*.306f,2.808f,1.343f,.315f,.122f,1.17f,.04f,Q(-22));
                m.Ball(cloth,i*.306f,2.561f,.803f,.155f,.165f,.106f,10);
            }
            // The till, its display and a small service bell.
            m.Box(Navy,0,1.167f,1.103f,.902f,.328f,.663f,.082f);
            m.Box(Sea,0,1.39f,1.177f,.786f,.163f,.493f,.059f,Q(-20));
            m.Box(Navy,0,1.474f,1.133f,.621f,.074f,.305f,.026f,Q(-20));
            for(int i=0;i<3;i++) m.Box(Gold,-.133f+i*.133f,1.523f,1.106f,.073f,.061f,.096f,.009f);
            m.Can(Marine,0,1.04f,-1.367f,.27f,.077f);
            m.Ball(Honey,0,1.107f,-1.367f,.225f,.189f,.221f);
            m.Bead(Gold,V(0,1.325f,-1.367f),.062f);
        }
        public static void Fountain(PierMesh m)
        {
            m.Box(Red,0,.65f,0,2.43f,1.172f,1.43f,.131f);
            m.Box(Milk,0,.96f,-.152f,2.544f,.155f,1.556f,.062f);
            m.Box(Marine,0,1.46f,.272f,2.218f,1.219f,.772f,.089f);
            m.Box(Red,0,2.01f,.126f,2.384f,.699f,1.157f,.13f);
            for (int j = -1; j <= 1; j++)
            {
                int color = j < 0 ? Gold : j == 0 ? Sea : Pink;
                m.Box(color,j*.689f,2.015f,-.455f,.572f,.426f,.129f,.059f);
                m.Bead(Milk,V(j*.689f,2.044f,-.504f),.109f);
                m.Can(Navy,j*.689f,1.642f,-.299f,.099f,.263f,-1,9);
                if (j != 0) m.Group(V(j*.689f,1.053f,-.56f),Q(),.854f,Cup);
            }
            m.Group(V(.158f,2.346f,-.16f),Q(0,0,9),.861f,Cup);
        }
        public static void Picnic(PierMesh m)
        {
            m.Can(Wood,0,.477f,-.174f,.273f,.863f);
            m.Can(Wood,0,.913f,-.174f,1.042f,.194f,1.094f,24);
            m.Can(Milk,0,1.034f,-.174f,1.099f,.101f,-1,24);
            for(int i=-2;i<=2;i++)
                for(int j=-2;j<=2;j++)
                    if((i+j)%2==0 && i*i+j*j<7)
                        m.Box(0xff7c72,i*.339f,1.09f,j*.339f-.174f,.336f,.018f,.336f,.008f);
            m.Can(Dark,.48f,1.308f,.465f,.062f,2.273f,-1,9);
            for(int i=0;i<12;i++)
            {
                var p = Polar(i*.523599f,1.15f);
                var q = Polar((i+1)*.523599f,1.15f);
                var a = V(.48f,2.172f,.465f);
                int shade = i%2 == 0 ? Sea : Milk;
                m.Triangle(shade,a+V(0,.42f,0),a+q,a+p);
                var pt = a+(p+q)/2;
                m.Ball(shade,pt.x,pt.y,pt.z,.302f,.144f,.104f,8,Q(0,-15-i*30));
            }
            m.Bead(Honey,V(.48f,2.611f,.465f),.105f);
        }
        public static void Dock(PierMesh m)
        {
            for (int j = 0; j < 7; j++)
                m.Box(j%2 == 0 ? Marine : Sea,(j-3)*.61f,.046f,0,.60f,.091f,1.531f,.044f);
            for(int i = -1; i <= 1; i+=2)
            {
                Post(m,i*2.097f,-.482f,.706f);
                m.Ring(Red,i*1.59f,.191f,-.047f,.329f,.106f,18);
                for (int k = 0; k < 4; k++)
                {
                    var p = Polar(k*1.570796f,.33f);
                    m.Box(White,i*1.59f+p.x,.201f,p.z-.047f,k%2==0?.122f:.23f,.194f,k%2==0?.23f:.122f,.047f);
                }
            }
        }
        public static void Boat(PierMesh m)
        {
            m.Ball(Tomato,0,0,0,1.669f,.63f,.759f,16);
            m.Ball(Milk,0,.167f,0,1.708f,.559f,.793f,18);
            m.Ball(Sea,0,.393f,0,1.511f,.41f,.656f,16);
            m.Box(White,.611f,.862f,0,.865f,.832f,1.112f,.114f);
            m.Box(Navy,.663f,.955f,-.042f,.881f,.368f,1.118f,.086f);
            m.Box(Red,.575f,1.338f,0,1.017f,.206f,1.233f,.08f);
            m.Rod(Dark,V(.575f,1.426f,0),V(.575f,2.024f,0),.042f);
            m.Triangle(Gold,V(.575f,2.024f,0),V(.575f,1.655f,0),V(-.104f,1.768f,0));
        }
        public static void Band(PierMesh m)
        {
            m.Box(Plum,0,.52f,0,1.954f,.992f,1.112f,.161f);
            m.Box(0xfb5274,0,.551f,-.015f,1.821f,.841f,1.198f,.12f);
            for (int i = -1; i <= 1; i+=2)
            {
                m.Ring(Gold,.52f*i,.607f,-.609f,.287f,.045f,16,Q(90));
                m.Can(Navy,.52f*i,.61f,-.647f,.263f,.107f,.245f,16,Q(90));
                m.Bead(Sea,V(i*.523f,.613f,-.704f),.13f);
                m.Rod(Milk,V(i*.589f,1,0),V(i*.838f,1.521f,0),.036f,6);
                m.Bead(Gold,V(i*.848f,1.549f,0),.083f);
            }
            m.Box(Navy,0,1.124f,0,.857f,.273f,.486f,.088f);
            for (int i = -1; i <= 1; i++)
                m.Box(i == 0 ? Gold : Leaf,i*.202f,1.142f,-.239f,.092f,.132f,.048f,.02f);
        }
        public static void Light(PierMesh m)
        {
            m.Can(Marine,0,.299f,0,1.063f,.62f,.91f,16);
            for(int i=0;i<4;i++)
                m.Can(i%2==0?Milk:Red,0,.933f+i*.664f,0,.79f-.065f*i,.674f,.732f-.065f*i,16);
            m.Can(Navy,0,3.32f,0,.858f,.217f,.858f,18);
            m.Can(0xffed93,0,3.806f,0,.525f,.779f,-1,14);
            for (int i=0;i<6;i++)
            {
                var p = Polar(i*1.0472f,.527f);
                m.Can(Marine,p.x,3.787f,p.z,.039f,.842f,-1,6);
            }
            m.Can(Tomato,0,4.397f,0,.854f,.675f,.062f,16);
            m.Bead(Gold,V(0,4.782f,0),.151f);
            m.Box(Marine,0,1.036f,-.763f,.544f,.976f,.119f,.055f);
            m.Bead(Gold,V(.182f,1.012f,-.841f),.056f);
        }
    }
}
