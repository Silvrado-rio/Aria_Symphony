Shader "Aria/Runway"
{
    Properties
    {
        _BaseColor("Deck",Color)=(.035,.07,.13,1)
        _Travel("Travel",Float)=0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            float _Travel;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; float2 uv:TEXCOORD0; };
            struct Varyings { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; };
            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS=TransformObjectToHClip(input.positionOS.xyz);
                output.uv=input.uv;
                return output;
            }
            half4 frag(Varyings input):SV_Target
            {
                float stripe=step(.975,frac(input.uv.y*.22+_Travel*.22));
                float center=1-abs(input.uv.x-.5)*2;
                half3 color=_BaseColor.rgb*(.6+center*.6)+half3(.05,.12,.19)*stripe;
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}
