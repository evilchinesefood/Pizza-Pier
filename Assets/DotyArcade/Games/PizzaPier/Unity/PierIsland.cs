using UnityEngine;
using static DotyArcade.Games.PizzaPier.PierMesh;

namespace DotyArcade.Games.PizzaPier
{
    internal static partial class PierArt
    {
        // Long planks, staggered butt joints, a darker fascia, rails and mooring bolts
        // are baked into one mesh. The open strip in the middle is the chef's entire path.
        public static void Deck(PierMesh m, PierState s)
        {
            int[] maples = { 0xffce88, 0xffd693, 0xffdb9d, 0xffcf8e, 0xffd599, 0xffd08b };
            float w = s.West, e = s.East, n = s.North, f = s.South, cx = s.Center.X, cz = s.Center.Z;
            float width = 17.45f + w + e, depth = 10.32f + n + f;
            m.Box(Wood,cx,-.37f,.55f+cz,width,.63f,depth,.12f);
            int rows = 16 + Mathf.RoundToInt((n+f)/.64f);
            for (int row = 0; row < rows; row++)
            {
                float z = -4.26f-f + row*.64f;
                float start = -8.66f-w, end = 8.66f+e;
                for (int col = 0; start < end-.02f; col++)
                {
                    float len = col == 0 && row%2 == 0 ? 2.89f : 5.78f;
                    if (end-start < len+.54f) len = end-start;
                    m.Box(maples[(row*7 + col*3 + row/2) % maples.Length],
                          start + len/2,-.109f,z,len-.014f,.217f,.632f,.022f,default,1);
                    for (int j = 0; j < 2; j++)
                        m.Can(0xd99959,start+.12f,.001f,z+.32f*j-.16f,.026f,.008f,-1,6);
                    start += len;
                }
            }
            int stripes = 17 + 2*Mathf.RoundToInt((w+e)/2);
            float stripe = (width-.45f)/stripes;
            for (int i = 0; i < stripes; i++)
            {
                float x = cx + (i-stripes/2)*stripe;
                m.Box(i % 2 == 0 ? Red : Milk,x,-.338f,-4.637f-f,stripe-.008f,.472f,.167f,.045f);
                m.Box(Toast,x,-.036f,-4.665f-f,stripe+.002f,.127f,.192f,.046f);
            }
            int spans = 6 + Mathf.RoundToInt((w+e)/2.85f);
            float span = (17.08f+w+e)/spans;
            for (int j = 0; j < spans; j++)
            {
                float x = -8.54f-w + j*span;
                m.Box(Marine,x+span/2,.263f,5.57f+n,span+.003f,.46f,.234f,.06f);
                m.Box(Sea,x+span/2,.518f,5.57f+n,span+.013f,.146f,.316f,.035f);
                if (j > 0) Post(m,x,5.544f+n,.74f);
            }
            for (int i = -1; i <= 1; i+=2)
            {
                float add = i < 0 ? w : e, rail = i*(8.54f+add), front = -4.51f-f;
                m.Box(Toast,rail+i*.156f,-.2f,.55f+cz,.2f,.459f,depth+.08f,.05f);
                // Keep the counter's queue entrance open when only one end grows.
                float last = front;
                Post(m,rail,last,.71f);
                for (int j = 0; j < 3; j++)
                {
                    float next = j == 0 ? -1.167f : j == 1 ? 2.186f : 5.54f+n;
                    int sections = Mathf.Max(1,Mathf.RoundToInt((next-last)/3.35f));
                    float length = (next-last)/sections;
                    for (int k = 0; k < sections; k++)
                    {
                        float z = last + k*length;
                        Post(m,rail,z+length,j == 1 ? .87f : .71f);
                        if (i < 0 || j != 1) Rope(m,V(rail,.598f,z),V(rail,.598f,z+length),.276f);
                    }
                    last = next;
                }
                Post(m,i*(5.2f+add),front,.59f);
                Rope(m,V(rail,.514f,front),V(i*(5.2f+add),.456f,front),.259f);
                for (int j = 0; j < 2; j++)
                {
                    float x = i * (7.85f+add-j*.726f);
                    m.Group(V(x,0,-3.55f-f-.264f*j),Q(0,i*28),1.15f-.4f*j,p => Plant(p,false));
                }
                m.Can(Wood,rail,1.689f,5.39f+n,.102f,3.36f,.087f,8);
                m.Bead(Gold,V(rail,3.45f,5.39f+n),.15f);
            }
            Bunting(m,-8.54f-w,17.08f+w+e,5.443f+n);
            for (int j = 0; j < 10; j++)
                m.Box(maples[j%6],9.01f+e+j*.528f,-.153f,0,.51f,.29f,2.276f,.044f);
            for (int i = -1; i <= 1; i+=2)
            {
                Post(m,11.29f+e,i*1.011f,.575f);
                Rope(m,V(8.94f+e,.258f,i*1.012f),V(11.29f+e,.439f,i*1.012f),.161f);
            }
            Mat(m,-6.85f-w,0,3.33f,4.13f,Tomato,Red);
            Mat(m,6.91f+e,0,3.27f,4.13f,Marine,Sea);

            // Scale the brass floor compass with the room and inlay the new corners.
            float radius = Mathf.Min(s.Width*.153f,s.Depth*.27f);
            m.Group(V(cx,.01f,cz),Q(),radius/1.5f,Compass);
            if (s.ExpansionLevels>0)
            {
                for (int i=-1;i<=1;i+=2)
                    for (int j=-1;j<=1;j+=2)
                    {
                        var corner = V(cx+i*(s.Width*.5f-.34f),.017f,cz+j*(s.Depth*.5f-.44f));
                        for (int k=0;k<2;k++)
                        {
                            var pivot=corner+V(-i*.137f*k,0,-j*.137f*k);
                            float along=Mathf.Min(2.35f,s.Width*.144f)-k*.3f;
                            float depthInlay=Mathf.Min(1.65f,s.Depth*.154f)-k*.3f;
                            int gold=k==0?0xdc934b:0xffeda2;
                            m.Rod(gold,pivot,pivot+V(-i*along,0,0),.024f,6);
                            m.Rod(gold,pivot,pivot+V(0,0,-j*depthInlay),.024f,6);
                        }
                        m.Can(0xffe9ac,corner.x,.021f,corner.z,.097f,.014f,-1,10);
                    }
            }
            for (int j = 0; j < 3; j++)
            {
                float x = -4.18f+j*4.18f;
                m.Box(0xe3a45a,x,.034f,4.277f+n,3.68f,.066f,2.23f,.03f);
                m.Box(0xffde9d,x,.093f,4.277f+n,3.58f,.058f,2.135f,.028f);
                for (int i = -1; i <= 1; i+=2)
                    for (int k = -1; k <= 1; k+=2)
                        m.Can(0xc47c43,x+1.642f*i,.132f,4.28f+n+.901f*k,.042f,.017f,-1,7);
            }
            if (w>0) Landing(m,s.Site(Stop.Surf),0,0x008d9a,0x37c5be);
            if (e>0) Landing(m,s.Site(Stop.Sub),180,0xd47720,Gold);
            if (n>0) Landing(m,s.Site(Stop.Palms),-90,0x358963,0x89c950);
            if (f>0) Landing(m,s.Site(Stop.Seal),90,0x5045ae,0xa57ae9);
        }
        static void Compass(PierMesh m)
        {
            m.Ring(0xe2994e,0,0,0,1.481f,.023f,52);
            m.Ring(0xffe7a7,0,.002f,0,1.53f,.02f,52);
            m.Ring(0xe4a05d,0,0,0,1.31f,.014f,48);
            for (int i=0;i<32;i++)
            {
                var p=Polar(i*Mathf.PI/16);
                var q=V(-p.z,0,p.x);
                if (i%4!=0)
                {
                    m.Rod(0xe7a656,p*1.352f,p*1.422f,.017f,6);
                    continue;
                }
                float h=i%8==0?1.268f:.873f;
                var a=V(0,.003f,0);
                m.Triangle(0xe4a258,a+p*h,a,a-q*.195f+p*.245f);
                m.Triangle(0xffe4a0,a+p*h,a+q*.195f+p*.245f,a);
            }
            m.Can(0xdb9345,0,.003f,0,.379f,.019f,-1,20);
            m.Can(0xffdd86,0,.019f,0,.331f,.019f,-1,20);
            for (int j=0;j<5;j++)
            {
                var dot=Polar(j*1.25664f,.207f);
                m.Can(0xe9a658,dot.x,.032f,dot.z,.072f,.011f,-1,9);
            }
        }
        static void Landing(PierMesh m, Spot spot, float yaw, int edge, int cloth)
        {
            m.Group(V(spot.X,0,spot.Z),Q(0,yaw),1,p => {
                p.Box(edge,0,.017f,1.72f,2.74f,.04f,2.09f,.016f);
                p.Box(cloth,0,.038f,1.72f,2.61f,.03f,1.98f,.013f);
                for (int i=-3;i<=3;i++)
                    p.Box(Milk,i*.36f,.055f,.81f,.206f,.018f,.069f,.008f);
                for (int j=0;j<2;j++)
                {
                    float z = -.16f-j*.33f;
                    for(int side=-1;side<=1;side+=2)
                        p.Rod(j==0?edge:cloth,V(.36f*side,.013f,z-.17f),V(0,.013f,z+.045f),.045f,6);
                }
            });
        }
        static void Mat(PierMesh m, float x, float z, float w, float d, int baseColor, int light)
        {
            m.Box(baseColor,x,.015f,z,w,.056f,d,.027f);
            m.Box(light,x,.042f,z,w-.123f,.03f,d-.123f,.013f);
            for (int side = -1; side <= 1; side+=2)
                for(int a = 0; a < 10; a++)
                    m.Box(Milk,x+side*(w/2-.154f),.062f,z+(a-4.5f)*.378f,.059f,.012f,.206f,.005f,default,1);
        }
        static void Post(PierMesh m, float x, float z, float height)
        {
            m.Can(Wood,x,(height-1.2f)*.5f,z,.226f,1.2f+height,.237f,12);
            m.Can(0xf9b864,x,height,z,.24f,.068f,.223f,12);
            m.Ring(0xbd7a3e,x,height+.04f,z,.136f,.012f,12);
            m.Ring(Milk,x,height-.132f,z,.24f,.043f,12);
            m.Ring(Milk,x,height-.219f,z,.24f,.041f,12);
        }
        static void Rope(PierMesh m, Vector3 a, Vector3 b, float sag)
        {
            var last = a;
            for(int i = 1; i <= 6; i++)
            {
                var p = Vector3.Lerp(a,b,i/6f) - Vector3.up*(sag*Mathf.Sin(Mathf.PI*i/6));
                m.Rod(Milk,last,p,.041f,6); last = p;
            }
        }
        static void Bunting(PierMesh m, float left, float width, float z)
        {
            int[] cloth = { Red, White, Gold, Sea, 0x2780d5 };
            int knots = Mathf.RoundToInt(width/.71167f);
            Vector3 Knot(int i) => V(left+i*width/knots,3.3f-.94f*Mathf.Sin(i*Mathf.PI/knots),z);
            for (int i = 0; i < knots; i++)
            {
                var a = Knot(i); var b = Knot(i+1); var mid = (a+b)*.5f;
                m.Rod(Navy,a,b,.022f,5);
                m.Triangle(cloth[i%5],Vector3.Lerp(a,b,.1f),Vector3.Lerp(a,b,.9f),mid+V(.048f,-.578f,-.14f));
                m.Bead(0xfff3ac,a,.053f,6);
            }
        }
        public static void Plant(PierMesh m, bool basil)
        {
            m.Can(0xbb472e,0,.229f,0,.264f,.455f,.389f,10);
            m.Can(0xff7742,0,.434f,0,.42f,.118f,.398f,10);
            m.Can(Dark,0,.503f,0,.357f,.018f,-1,10);
            for (int j = 0; j < 9; j++)
            {
                var pt = Polar(j*2.4f,.239f);
                m.Ball(j%2 == 0 ? Leaf : 0x8ece36,pt.x,.652f+.163f*(j%3),pt.z,.149f,.348f,.106f,8,Q(37,-j*137));
                if (!basil && j%2 == 0)
                    m.Bead(j == 4 ? Gold : Red,pt+V(0,.99f+.041f*(j%3),0),.129f,8);
            }
        }
        public static void EmptyPlot(PierMesh m)
        {
            for(int i = -3; i <= 3; i++)
                for(int side = -1; side <= 1; side+=2)
                    m.Box(0xf6b665,i*.456f,.139f,.76f*side,.266f,.022f,.066f,.011f,default,1);
            m.Can(0xf6b665,0,.143f,0,.53f,.042f,-1,20);
            for(int i = 0; i < 2; i++)
                m.Box(0xfff0be,0,.176f,0,.152f,.054f,.61f,.027f,Q(0,90*i));
        }
        public static void Sail(PierMesh m)
        {
            m.Ball(White,0,.119f,0,1.114f,.34f,.447f,14);
            m.Ball(Marine,0,.236f,0,.927f,.255f,.403f,12);
            m.Rod(Dark,V(0,.159f,0),V(0,2.179f,0),.039f);
            m.Triangle(White,V(-.904f,.667f,0),V(-.03f,1.999f,0),V(-.03f,.645f,0));
            m.Triangle(Red,V(.901f,.642f,0),V(.055f,1.749f,0),V(.055f,.718f,0));
            m.Triangle(Honey,V(0,2.176f,0),V(.407f,2.053f,0),V(0,1.905f,0));
        }
    }
}
