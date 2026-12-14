Shader "PizzaPier/Lagoon"
{
    Properties { _Clock("Elapsed", Float) = 0 _Sun("Sunset", Range(0,1)) = 0 }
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
                float2 edge = abs(p-float2(.1,.56)) - float2(8.65,5.13);
                float dist = length(max(edge,0))+.065*wave;
                half3 water = lerp(half3(.16,.84,.83),half3(.015,.53,.78),saturate((p.y+7)*.047+dist*.043));
                water += half3(.015,.032,.019)*wave;
                water = lerp(half3(.02,.37,.55),water,smoothstep(0,.8,dist));
                water += .18 * (1-smoothstep(.008,.06,abs(dist-.32)));
                float2 uv = p*float2(.82,2.55)+float2(.08*t+.14*wave, .13*sin(p.x*2+t*.7));
                float seed = hash(floor(uv));
                float2 d = frac(uv)-.5;
                float glint = saturate(seed*1.6-.5+sin(t*1.2+seed*24)*.35);
                float crest = 1-smoothstep(.022,.057,length(d*float2(.17,1.35)/(glint+.01)));
                water += glint*crest*half3(.50,.34,.24);
                water = lerp(water,water*half3(.62,.58,.87)+half3(.22,.025,.19),_Sun);
                #ifndef UNITY_COLORSPACE_GAMMA
                water = SRGBToLinear(water);
                #endif
                return half4(water,1);
            }
            ENDHLSL
        }
    }
}
