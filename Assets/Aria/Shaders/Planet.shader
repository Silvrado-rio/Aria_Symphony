Shader "Aria/Planet"
{
    Properties { _BaseColor("Surface", Color) = (.22,.16,.4,1) }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; float3 normalOS:NORMAL; };
            struct Varyings { float4 positionCS:SV_POSITION; float3 normalWS:TEXCOORD0; float3 positionWS:TEXCOORD1; float3 local:TEXCOORD2; };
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
                output.normalWS=TransformObjectToWorldNormal(input.normalOS);
                output.positionWS=TransformObjectToWorld(input.positionOS.xyz);
                output.local=normalize(input.positionOS.xyz);
                return output;
            }
            half4 frag(Varyings input):SV_Target
            {
                float3 n=normalize(input.normalWS), p=normalize(input.local);
                float detail=noise(p*7)*.6+noise(p*19)*.3+noise(p*47)*.1;
                float bands=sin(p.y*29+detail*9)*.5+.5;
                float light=saturate(dot(n,normalize(float3(-.6,.8,-.5))));
                float rim=pow(1-saturate(dot(n,GetWorldSpaceNormalizeViewDir(input.positionWS))),3);
                half3 surface=lerp(_BaseColor.rgb*.3,_BaseColor.rgb*1.8,smoothstep(.22,.75,detail));
                surface+=half3(.08,.10,.21)*bands*detail;
                half3 color=surface*(.12+light*.88)+half3(.12,.38,.52)*rim*.35;
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}
