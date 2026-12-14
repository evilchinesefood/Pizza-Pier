using UnityEngine;
using static DotyArcade.Games.PizzaPier.PierMesh;

namespace DotyArcade.Games.PizzaPier
{
    internal static partial class PierArt
    {
        public const int Milk = 0xfff5dd, White = 0xfffdf6, Sea = 0x16bebb, Marine = 0x047581,
            Navy = 0x183355, Red = 0xf34336, Tomato = 0xd8302a, Honey = 0xffb129, Gold = 0xffdc52,
            Wood = 0xba6634, Dark = 0x713927, Toast = 0xf09c47, Leaf = 0x3eb657,
            Pink = 0xff83a5, Plum = 0x712c69, Ink = 0x391f24, Cat = 0xff9632, Stripe = 0xe25815;
        static readonly int[] Fur = { Cat, 0x293c59, Milk, 0xb86c45, White, 0xf06b20, 0x96c7ce, 0xc5b4ff };
        static readonly int[] Shirt = { Sea, Red, 0xee588c, 0x71bf51, 0x8264d3, Sea, Honey, 0xd84886 };
        public static void Pizza(PierMesh m)
        {
            m.Can(0xc4591c, 0,.072f,0,.548f,.128f,.59f,22);
            m.Can(Tomato, 0,.143f,0,.55f,.04f,.52f,22);
            m.Ring(Toast,0,.124f,0,.538f,.067f,22);
            m.Can(0xffcd47, 0,.169f,0,.493f,.032f,.49f,21);
            for (int i = 0; i < 7; i++)
            {
                var a = i == 6 ? Vector3.zero : Polar(i * 1.0472f + .28f, .325f);
                m.Can(Tomato, a.x,.198f,a.z,.100f,.026f,.096f,9);
                m.Bead(0xff8850, V(a.x-.033f,.215f,a.z-.014f),.017f,5);
                if (i >= 6) continue;
                var b = Polar(i * 1.0472f + .77f, .23f + .057f * (i%2));
                m.Ball(i % 2 == 0 ? Leaf : Milk,b.x,.193f,b.z,.046f,.016f,.084f,7,Q(0,i*71));
                if (i%2 == 0)
                    m.Ball(0xffd957,b.x*2.24f,.133f,b.z*2.24f,.052f,.072f,.051f,6);
            }
        }
        public static void Cup(PierMesh m)
        {
            m.Can(Red,0,.235f,0,.151f,.47f,.208f,12);
            m.Can(White,0,.224f,0,.177f,.151f,.192f,12);
            m.Can(Milk,0,.484f,0,.23f,.061f,.218f,12);
            m.Rod(Sea,V(0,.50f,0),V(.065f,.76f,0),.031f);
            m.Rod(Sea,V(.065f,.76f,0),V(.16f,.805f,0),.031f);
        }
        public static void Coin(PierMesh m)
        {
            m.Can(0xe38115,0,0,0,.29f,.11f,.29f,16,Q(90));
            m.Can(Gold,0,0,-.064f,.286f,.045f,.26f,16,Q(90));
            m.Ring(Honey,0,0,-.09f,.225f,.018f,18,Q(90));
            m.Box(0xfff8ae,0,0,-.108f,.155f,.228f,.047f,.028f,Q(0,0,-28));
        }
        // The head is angled up toward a tabletop camera. The face and eyes stay readable
        // when the cat is carrying a stack or travelling across the board.
        public static void Head(PierMesh m, int kind, bool chef)
        {
            int coat = Fur[kind];
            bool penguin = kind == 1, bunny = kind == 2, panda = kind == 4;
            bool pointed = kind == 0 || kind == 5 || kind == 7;
            int stripe = kind == 7 ? 0x7362bb : Stripe;
            for (int i = -1; i <= 1; i += 2)
            {
                if (pointed)
                {
                    m.Can(coat,i*.49f,.404f,.02f,.278f,.6f,.046f,8,Q(2,0,-i*21));
                    m.Can(0xff9377,i*.515f,.424f,-.081f,.179f,.406f,.025f,7,Q(0,0,-i*21));
                }
                else if (bunny)
                {
                    m.Ball(Milk,i*.31f,.626f,.04f,.18f,.45f,.16f,12,Q(-5,0,-i*14));
                    m.Ball(0xffb9b7,i*.31f,.631f,-.042f,.105f,.343f,.117f,10,Q(-5,0,-i*14));
                }
                else if (!penguin && kind != 6)
                {
                    m.Bead(panda ? Navy : coat,V(i*.5f,.427f,.042f),.232f,12);
                    if (!panda) m.Bead(0xe69772,V(i*.49f,.434f,-.062f),.146f,9);
                }
            }
            m.Ball(coat,0,0,0,.708f,.595f,.567f,20);
            if (penguin || kind == 5)
            {
                for (int i = -1; i <= 1; i += 2)
                    m.Ball(Milk,i*.233f,-.069f,-.366f,.33f,.394f,.224f,14,Q(0,0,-i*7));
            }
            if (chef)
            {
                for (int i = -1; i <= 1; i++)
                    m.Ball(stripe,.17f*i,.406f,-.331f,.054f,.144f,.104f,9,Q(-42,0,i*18));
                for (int i = -1; i <= 1; i += 2)
                    for (int j = 0; j < 2; j++)
                        m.Ball(stripe,.59f*i,.1f-j*.15f,-.252f,.046f,.05f,.15f,8,Q(12,-i*36,i*8));
            }
            for (int i = -1; i <= 1; i += 2)
            {
                if (panda) m.Ball(Navy,i*.285f,.027f,-.483f,.184f,.225f,.065f,12,Q(0,-i*25,-i*22));
                float eyeZ = panda || penguin || kind == 5 ? -.566f : -.522f;
                m.Ball(Ink,i*.269f,.044f,eyeZ,.094f,.125f,.067f,12,Q(0,-i*16));
                m.Bead(White,V(i*.266f-.019f,.091f,eyeZ-.058f),.035f,8);
                m.Ball(0xff997a,.403f*i,-.102f,penguin || kind == 5 ? -.551f : -.461f,.085f,.039f,.022f,8,Q(0,-i*25));
            }
            if (penguin)
            {
                m.Ball(Honey,0,-.075f,-.578f,.164f,.081f,.105f);
                m.Ball(0xf67915,0,-.128f,-.56f,.117f,.061f,.085f);
            }
            else
            {
                m.Ball(Milk,0,-.203f,-.425f,.378f,.261f,.164f,14);
                m.Ball(Ink,0,-.231f,-.583f,.097f,.101f,.035f,10);
                m.Ball(0xfa7975,0,-.275f,-.608f,.063f,.046f,.021f,8);
                for (int i = -1; i <= 1; i += 2)
                {
                    m.Ball(Milk,i*.077f,-.129f,-.567f,.11f,.08f,.065f,10);
                    if (chef || kind == 6)
                        for (int j = 0; j < 2; j++)
                            m.Rod(Milk,V(i*.31f,-.151f-j*.066f,-.514f),V(i*.60f,-.12f-j*.116f,-.47f),.016f,6,.009f);
                }
                m.Ball(kind == 0 || bunny ? 0x9f4b33 : Ink,0,-.069f,-.613f,.076f,.057f,.046f,10);
            }
            if (chef)
            {
                m.Group(V(-.055f,.563f,.069f),Q(-12,0,8),1,p => {
                    p.Can(White,0,.059f,0,.316f,.254f,.37f);
                    p.Ring(kind == 7 ? Pink : Milk,0,.07f,0,.346f,.031f);
                    for (int i = 0; i < 5; i++)
                    {
                        var a = Polar(i*1.2566f,.245f);
                        p.Ball(White,a.x,.254f,a.z,.228f,.19f,.22f,12);
                    }
                    p.Ball(White,0,.303f,0,.344f,.225f,.299f);
                });
            }
        }
        public static void Body(PierMesh m, int kind, bool chef)
        {
            int color = Shirt[kind];
            m.Ball(color,0,.549f,0,.399f,.429f,.342f,14);
            m.Ball(chef ? (kind == 7 ? Plum : Marine) : Milk,0,.532f,-.178f,.274f,.316f,.198f,12);
            m.Ring(chef ? (kind == 7 ? Gold : Red) : color,0,.812f,0,.273f,.084f,14);
            if (chef)
            {
                m.Bead(kind == 7 ? Honey : Tomato,V(-.111f,.797f,-.309f),.082f,10);
                m.Ball(kind == 7 ? Gold : Red,-.155f,.714f,-.311f,.061f,.142f,.06f,9,Q(0,0,-35));
                m.Box(color,0,.456f,-.363f,.303f,.146f,.035f,.017f);
            }
            for (int i = -1; i <= 1; i += 2)
            {
                m.Ball(chef ? Milk : color,.35f*i,.622f,-.093f,.139f,.175f,.15f,10,Q(27,0,20*i));
                m.Ball(kind == 1 ? Navy : Milk,.422f*i,.51f,-.224f,.127f,.126f,.13f,10);
            }
            if (chef)
            {
                Vector3 before = V(0,.39f,.184f);
                for (int j = 1; j <= 6; j++)
                {
                    var at = V(.13f*j,.314f+.012f*j*j,.305f+.035f*j);
                    int paint = j == 6 ? Milk : j%2 == 0 ? (kind == 7 ? 0x7362bb : Stripe) : Fur[kind];
                    m.Rod(paint,before,at,.103f,8); m.Bead(paint,at,.103f,8); before = at;
                }
            }
        }
        public static void Foot(PierMesh m, bool wheels)
        {
            m.Ball(wheels ? Red : Milk,0,.143f,-.024f,.155f,.151f,.204f,10);
            if (!wheels) return;
            m.Box(Navy,0,.073f,-.02f,.28f,.053f,.37f,.024f);
            for (int i = -1; i <= 1; i += 2) m.Can(Gold,0,.05f,i*.113f,.069f,.30f,.069f,8,Q(0,0,90));
        }
        public static void Bird(PierMesh m)
        {
            m.Ball(White,0,0,0,.21f,.175f,.295f);
            m.Bead(White,V(0,.133f,-.193f),.169f,12);
            m.Rod(Honey,V(0,.109f,-.251f),V(0,.085f,-.51f),.084f,8,.035f);
            for (int i = -1; i <= 1; i += 2)
            {
                m.Bead(Navy,V(i*.097f,.17f,-.324f),.027f,8);
                m.Ball(Milk,i*.318f,.067f,.036f,.269f,.065f,.139f,10,Q(0,i*15,i*21));
                m.Ball(Navy,i*.542f,.147f,-.026f,.102f,.045f,.065f,8,Q(0,i*15,i*21));
            }
        }
    }
}
