using UnityEngine;
using static DotyArcade.Games.PizzaPier.PierMesh;

namespace DotyArcade.Games.PizzaPier
{
    internal static partial class PierArt
    {
        // Long planks, staggered butt joints, a darker fascia, rails and mooring bolts
        // are baked into one mesh. The open strip in the middle is the chef's entire path.
        public static void Deck(PierMesh m)
        {
            int[] maples = { 0xffce88, 0xffd693, 0xffdb9d, 0xffcf8e, 0xffd599, 0xffd08b };
            m.Box(Wood,0,-.37f,.55f,17.45f,.63f,10.32f,.12f);
            for (int row = 0; row < 16; row++)
            {
                float z = -4.26f + row * .64f;
                float start = -8.66f;
                for (int col = 0; start < 8.63f; col++)
                {
                    float len = Mathf.Min(col == 0 && row%2 == 0 ? 2.89f : 5.78f, 8.66f-start);
                    m.Box(maples[(row * 7 + col * 3 + row / 2) % maples.Length],
                          start + len/2,-.109f,z,len-.014f,.217f,.632f,.022f,default,1);
                    for (int j = 0; j < 2; j++)
                        m.Can(0xd99959,start+.12f,.001f,z+.32f*j-.16f,.026f,.008f,-1,6);
                    start += len;
                }
            }
            for (int i = -8; i <= 8; i++)
            {
                m.Box(i % 2 == 0 ? Red : Milk,i,-.338f,-4.637f,.992f,.472f,.167f,.045f);
                m.Box(Toast,i,-.036f,-4.665f,1.002f,.127f,.192f,.046f);
            }
            for (int i = -1; i <= 1; i+=2)
            {
                m.Box(Toast,i*8.696f,-.2f,.55f,.2f,.459f,10.4f,.05f);
                for (int j = 0; j < 4; j++)
                {
                    float z = -4.52f + j*3.353f;
                    Post(m,i*8.541f,z,j == 2 ? .87f : .71f);
                    if (j < 3 && !(i > 0 && j == 1))
                        Rope(m,V(8.54f*i,.598f,z),V(8.54f*i,.598f,z+3.35f),.276f);
                }
            }
            for (int j = 0; j < 6; j++)
            {
                float x = -8.54f + j*2.847f;
                m.Box(Marine,x+1.423f,.263f,5.57f,2.85f,.46f,.234f,.06f);
                m.Box(Sea,x+1.423f,.518f,5.57f,2.86f,.146f,.316f,.035f);
                if (j > 0) Post(m,x,5.544f,.74f);
            }
            for (int i = -1; i <= 1; i+=2)
            {
                Post(m,i*5.2f,-4.51f,.59f);
                Rope(m,V(8.54f*i,.514f,-4.51f),V(5.2f*i,.456f,-4.51f),.259f);
                for (int j = 0; j < 2; j++)
                {
                    float x = i * (7.85f - j*.726f);
                    m.Group(V(x,0,-3.55f-.264f*j),Q(0,i*28),1.15f-.4f*j, p => Plant(p,false));
                }
                // The curved bunting connects the outside columns without covering a station.
                m.Can(Wood,i*8.54f,1.689f,5.39f,.102f,3.36f,.087f,8);
                m.Bead(Gold,V(i*8.54f,3.45f,5.39f),.15f);
            }
            Bunting(m);
            // A separate approach for the customer queue.
            for (int j = 0; j < 10; j++)
            {
                float x = 9.01f + j * .528f;
                m.Box(maples[j%6],x,-.153f,0,.51f,.29f,2.276f,.044f);
            }
            for (int i = -1; i <= 1; i+=2)
            {
                Post(m,11.29f,i*1.011f,.575f);
                Rope(m,V(8.94f,.258f,i*1.012f),V(11.29f,.439f,i*1.012f),.161f);
            }
            Mat(m,-6.85f,0,3.33f,4.13f,Tomato,Red);
            Mat(m,6.91f,0,3.27f,4.13f,Marine,Sea);
            // Brass inlay in the boards.
            for (int i = 0; i < 2; i++) m.Ring(0xf3b76d,0,.006f,0,1.451f+.135f*i,.018f,44);
            for (int i = 0; i < 8; i++)
            {
                var p = Polar(i*.7854f);
                var q = V(-p.z,0,p.x);
                var a = V(0,.009f,0);
                m.Triangle(0xf5bb74,a+p*(i%2==0?1.23f:.811f),a+q*.208f,a-q*.208f);
            }
            m.Can(0xffd99c,0,.009f,0,.24f,.016f);
            for (int j = 0; j < 3; j++)
            {
                float x = -4.18f+j*4.18f;
                m.Box(0xe3a45a,x,.034f,4.277f,3.68f,.066f,2.23f,.03f);
                m.Box(0xffde9d,x,.093f,4.277f,3.58f,.058f,2.135f,.028f);
                for (int i = -1; i <= 1; i+=2)
                    for (int k = -1; k <= 1; k+=2)
                        m.Can(0xc47c43,x+1.642f*i,.132f,4.28f+.901f*k,.042f,.017f,-1,7);
            }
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
        static void Bunting(PierMesh m)
        {
            int[] cloth = { Red, White, Gold, Sea, 0x2780d5 };
            Vector3 Knot(int i) => V(-8.54f+i*.71167f,3.3f-.94f*Mathf.Sin(i*Mathf.PI/24),5.443f);
            for (int i = 0; i < 24; i++)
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
