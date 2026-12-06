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
            float hash(float3 p) { return frac(sin(dot(p,float3(127.1,311.7,74.7)))*43758.5453); }
            float noise(float3 p)
            {
                float3 i=floor(p), f=frac(p); f=f*f*(3-2*f);
                return lerp(lerp(lerp(hash(i),hash(i+float3(1,0,0)),f.x),lerp(hash(i+float3(0,1,0)),hash(i+float3(1,1,0)),f.x),f.y),
                    lerp(lerp(hash(i+float3(0,0,1)),hash(i+float3(1,0,1)),f.x),lerp(hash(i+float3(0,1,1)),hash(i+1),f.x),f.y),f.z);
            }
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
                float cloud=noise(d*5)*.55+noise(d*12+9)*.28+noise(d*29)*.12;
                float band=exp(-pow((d.y-.18+d.x*.24+(cloud-.5)*.28)*3.2,2));
                float wisps=pow(saturate(cloud),2)*band;
                float dust=smoothstep(.32,.72,cloud)*band;
                float aurora=pow(saturate(noise(d*16+23)),3)*band;
                half3 color=_Deep.rgb*.6+_Cloud.rgb*wisps*1.7+_Signal.rgb*aurora*.65;
                color+=half3(.018,.025,.055)*dust;
                float3 grid=d*520;
                float star=pow(saturate(1-length(frac(grid)-.5)*2.6),8)*step(.996,hash(floor(grid)));
                color+=half3(.52,.68,.88)*star;
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}
