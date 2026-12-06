Shader "Aria/Runway"
{
    Properties
    {
        _BaseColor("Deck",Color)=(.035,.07,.13,1)
        _Travel("Travel",Float)=0
        _Lane("Active lane",Float)=1
        _Pulse("Beat",Float)=0
        _Boost("Boost",Float)=0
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
            float _Lane;
            float _Pulse;
            float _Boost;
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
                float x=input.uv.x;
                float y=input.uv.y+_Travel;
                float lane=floor(saturate(x)*3);
                float selected=1-saturate(abs(lane-_Lane));
                float seam=1-smoothstep(.004,.014,abs(frac(x*3)-.5));
                float cross=1-smoothstep(.015,.045,abs(frac(y*.16)-.5));
                float edge=pow(abs(x-.5)*2,12);
                float dash=step(.5,frac(y*.12));
                float laneEdge=1-smoothstep(.008,.02,min(frac(x*3),1-frac(x*3)));
                float circuit=step(.93,frac(x*32))*step(.6,frac(y*.06+x*3));
                float fade=1-smoothstep(105,190,input.uv.y);
                half3 cyan=half3(.12,.46,.61);
                half3 violet=half3(.34,.18,.56);
                half3 color=_BaseColor.rgb*(.42+selected*.24);
                color+=cyan*(cross*.08+seam*.025+circuit*.025);
                color+=lerp(cyan,violet,_Boost)*(edge*(.28+_Pulse*.12)+laneEdge*dash*.09);
                color+=cyan*selected*(.024+_Pulse*.025);
                color*=fade*.8+.2;
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}
