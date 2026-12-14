Shader "PizzaPier/SoftShade"
{
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct App { float4 vertex : POSITION; half4 color : COLOR; };
            struct Out { float4 pos : SV_POSITION; half4 color : COLOR; };
            Out Vert(App v)
            {
                Out o;
                o.pos = TransformObjectToHClip(v.vertex.xyz);
                o.color = v.color;
                return o;
            }
            half4 Frag(Out i) : SV_Target { return i.color; }
            ENDHLSL
        }
    }
}
