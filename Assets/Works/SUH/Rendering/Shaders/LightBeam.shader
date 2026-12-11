Shader "Fish/LightBeam"
{
    Properties
    {
        [HDR] _Color ("Color", Color) = (1, 0.85, 0.6, 1)
        _Intensity ("Intensity", Float) = 1
        _EdgePower ("Edge Power", Float) = 2
        _LengthPower ("Length Power", Float) = 1.5
        _NearFade ("Near Fade", Float) = 6
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Blend One One
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Intensity;
                half _EdgePower;
                half _LengthPower;
                half _NearFade;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 viewWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                half fog : TEXCOORD3;
            };

            Varyings Vert(Attributes input)
            {
                VertexPositionInputs position = GetVertexPositionInputs(input.positionOS.xyz);
                Varyings output;
                output.positionCS = position.positionCS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.viewWS = GetWorldSpaceViewDir(position.positionWS);
                output.uv = input.uv;
                output.fog = ComputeFogFactor(position.positionCS.z);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 view = normalize(input.viewWS);
                half facing = abs(dot(normalize(input.normalWS), view));
                half edge = pow(facing, _EdgePower);
                half along = pow(saturate(1.0 - input.uv.y), _LengthPower);
                half near = saturate(length(input.viewWS) / _NearFade);
                half3 color = _Color.rgb * (_Intensity * edge * along * near);
                color = MixFogColor(color, half3(0.0, 0.0, 0.0), input.fog);
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
