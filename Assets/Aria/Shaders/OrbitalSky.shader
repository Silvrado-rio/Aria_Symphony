Shader "Aria/OrbitalSky"
{
    Properties
    {
        _Deep("Deep space",Color)=(.015,.025,.09,1)
        _Cloud("Nebula",Color)=(.14,.07,.32,1)
        _Signal("Aurora",Color)=(.04,.22,.35,1)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Deep;
            half4 _Cloud;
            half4 _Signal;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; };
            struct Varyings { float4 positionCS:SV_POSITION; float3 direction:TEXCOORD0; };
            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS=TransformObjectToHClip(input.positionOS.xyz);
                output.direction=input.positionOS.xyz;
                return output;
            }
            half4 frag(Varyings input):SV_Target
            {
                float3 d=normalize(input.direction);
                float band=exp(-abs(d.y-.10-.15*sin(d.x*4))*5);
                float cloud=.5+.22*sin(d.x*12+d.z*8)*sin(d.y*17+d.z*9)+.12*sin(d.x*33-d.y*18);
                float aurora=pow(saturate(.5+.5*sin(d.y*24+d.x*6+d.z*4)),6)*band;
                half3 color=_Deep.rgb+_Cloud.rgb*band*cloud+_Signal.rgb*aurora*.48;
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}
