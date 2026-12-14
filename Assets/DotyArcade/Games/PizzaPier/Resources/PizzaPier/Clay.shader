Shader "PizzaPier/SunlitClay"
{
    Properties
    {
        _Sun("Sunset", Range(0,1)) = 0
        _Planks("Wood grain", Float) = 0
    }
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
            half _Sun, _Planks;
            CBUFFER_END
            struct App { float4 vertex : POSITION; float3 normal : NORMAL; half4 color : COLOR; };
            struct Out { float4 pos : SV_POSITION; half3 n : TEXCOORD0; half3 color : COLOR; float3 modelPoint : TEXCOORD1; };
            Out Vert(App v)
            {
                Out o;
                o.pos = TransformObjectToHClip(v.vertex.xyz);
                o.n = TransformObjectToWorldNormal(v.normal);
                o.color = v.color.rgb;
                o.modelPoint = v.vertex.xyz;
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
                // Only the maple deck top carries grain. Align it with the staggered boards.
                if (_Planks > .5 && abs(i.modelPoint.y) < .0015 && n.y > .99)
                {
                    float2 p = i.modelPoint.xz;
                    float row = (p.y + 4.58)*1.5625;
                    float seed = frac(floor(row)*.6817);
                    float along = p.x*.69 + seed*52;
                    float bend = sin(along+.74*sin(p.y*3.7)) + .37*sin(2.3*along);
                    float grain = row*29 + bend + .37*sin(p.y*12.3+along);
                    half vein = pow(saturate(sin(grain)),6)*saturate(.42+.6*sin(.81*along+row*16));
                    half seam = 1 - smoothstep(0,.054,min(frac(row),1-frac(row)));
                    base -= half3(.037,.059,.042)*vein + half3(.066,.099,.096)*seam;
                    base += half3(.019,.022,.018)*sin(.41*grain+seed*4);
                }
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
