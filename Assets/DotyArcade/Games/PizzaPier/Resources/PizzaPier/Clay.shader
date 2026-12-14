Shader "PizzaPier/SunlitClay"
{
    Properties { _Sun("Sunset", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half _Sun;
            CBUFFER_END
            struct App { float4 vertex : POSITION; float3 normal : NORMAL; half4 color : COLOR; };
            struct Out { float4 pos : SV_POSITION; half3 n : TEXCOORD0; half3 color : COLOR; };
            Out Vert(App v)
            {
                Out o;
                o.pos = TransformObjectToHClip(v.vertex.xyz);
                o.n = TransformObjectToWorldNormal(v.normal);
                o.color = v.color.rgb;
                return o;
            }
            half4 Frag(Out i) : SV_Target
            {
                half3 n = normalize(i.n);
                half3 eye = half3(0,.782,-.624);
                half key = dot(n, half3(-.52,.75,-.405));
                half wrap = saturate(key*.64+.40);
                half rim = 1-saturate(dot(n,eye));
                half polish = saturate(dot(n,half3(-.266,.819,-.509)));
                half3 base = i.color * lerp(half3(.60,.57,.67),half3(1.09,1.055,1.015),wrap);
                base += half3(.19,.15,.09) * pow(polish,24) + half3(.045,.066,.08) * rim * rim;
                base += half3(.045,.019,.003)*saturate(-n.y);
                base = lerp(base,base*half3(1.09,.86,.84)+half3(.015,.008,.04),_Sun);
                #ifndef UNITY_COLORSPACE_GAMMA
                base = SRGBToLinear(base);
                #endif
                return half4(base,1);
            }
            ENDHLSL
        }
    }
}
