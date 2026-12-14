Shader "PizzaPier/Lagoon"
{
    Properties { _Edges("Pier extensions",Vector) = (0,0,0,0) _Clock("Elapsed", Float) = 0 _Sun("Sunset", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+1" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Edges;
            float _Clock;
            half _Sun;
            CBUFFER_END
            struct App { float4 vertex : POSITION; };
            struct Out { float4 pos : SV_POSITION; float2 p : TEXCOORD0; };
            Out Vert(App v)
            {
                Out o;
                o.pos = TransformObjectToHClip(v.vertex.xyz);
                o.p = TransformObjectToWorld(v.vertex.xyz).xz;
                return o;
            }
            float hash(float2 p)
            {
                float3 a = frac(p.xyx * float3(.1031,.11369,.13787));
                a += dot(a, a.yzx + 19.19);
                return frac((a.x + a.y) * a.z);
            }
            half4 Frag(Out i) : SV_Target
            {
                float2 p = i.p;
                float t = _Clock;
                float wave = sin(p.y * 2.2 + sin(p.x*1.1+t*.45) + t);
                float2 center = float2(.1,.56) + .5 * (_Edges.yz - _Edges.xw);
                float2 edge = abs(p-center) - float2(8.65,5.13) - .5 * (_Edges.yz + _Edges.xw);
                float dist = length(max(edge,0))+.065*wave;
                half3 water = lerp(half3(.16,.84,.83),half3(.015,.53,.78),saturate((p.y+7)*.047+dist*.043));
                water += half3(.015,.032,.019)*wave;
                water = lerp(half3(.02,.37,.55),water,smoothstep(0,.8,dist));
                // Broken foam curls beyond the pier's shadow and faint ripples further out.
                float breakUp = saturate(.7 + .48*sin(p.x*3 + wave-.6*t) + .3*sin(p.y*6+t*.4));
                water += (.067+.29*breakUp) * (1-smoothstep(.004,.086,abs(dist-.31-.046*wave)));
                water += .12*breakUp*(1-smoothstep(.004,.036,abs(dist-.52-.082*wave)));
                float tide = p.y*4.4 + wave*.77 + sin(.89*p.x + .43*t)*1.5 + .42*t;
                float ray = tide + sin(p.x*1.91 - wave + t*.26);
                water += half3(.041,.052,.040)*pow(saturate(sin(ray)),5);
                float2 uv = p*float2(.82,2.55)+float2(.08*t+.14*wave, .13*sin(p.x*2+t*.7));
                float seed = hash(floor(uv));
                float2 d = frac(uv)-.5;
                float glint = saturate(seed*1.6-.5+sin(t*1.2+seed*24)*.35);
                float crest = 1-smoothstep(.022,.057,length(d*float2(.17,1.35)/(glint+.01)));
                water += glint*crest*half3(.50,.34,.24);
                float2 spark = abs(d);
                float flash = saturate((glint-.88)*8)*step(.73,seed);
                float twinkle = saturate(1-min(spark.x*62+spark.y*3.3, spark.y*29+spark.x*6.1));
                water = lerp(water,water*half3(.49,.58,.79)+half3(.20,.027,.224),_Sun);
                water += .98*flash*twinkle;
                // A lighthouse reflection sweeps over the water after the festival.
                float2 offset = p - float2(-9.7-_Edges.x,.71);
                float reach = length(offset);
                float beam = saturate(dot(offset,float2(sin(.91*t),cos(.91*t)))/(reach+.0001));
                water += half3(.68,.44,.08)*pow(beam,36)*smoothstep(0,.22,_Sun)
                    *saturate(1-reach*.123)*(.825+.175*sin(ray));
                #ifndef UNITY_COLORSPACE_GAMMA
                water = SRGBToLinear(water);
                #endif
                return half4(water,1);
            }
            ENDHLSL
        }
    }
}
