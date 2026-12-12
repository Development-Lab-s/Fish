Shader "Fish/Lagoon"
{
    Properties
    {
        [MainTexture] _BaseMap("Color", 2D) = "white" {}
        [MainColor] _BaseColor("Tint", Color) = (1,1,1,1)
        [Normal] _NormalMap("Normal", 2D) = "bump" {}
        _RoughnessMap("Roughness", 2D) = "white" {}
        _Specular("Highlight", Range(0,1)) = 0.06
        _Cutoff("Alpha threshold", Range(0,1)) = 0
        _Glow("Light", Range(0,2)) = 0
        _Ripple("Ripple intensity", Range(0,1)) = 0
        [Toggle(_SAND)] _Sand("Sand banks", Float) = 0
        _Gravel("Gravel", 2D) = "white" {}
        _Soil("River soil", 2D) = "white" {}
        [Toggle(_BACKDROP)] _Backdrop("Deep water gradient", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local_fragment _SAND
            #pragma shader_feature_local_fragment _BACKDROP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_NormalMap); SAMPLER(sampler_NormalMap);
            TEXTURE2D(_RoughnessMap); SAMPLER(sampler_RoughnessMap);
            TEXTURE2D(_Gravel);
            TEXTURE2D(_Soil);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float _Specular, _Cutoff, _Glow, _Ripple;
            CBUFFER_END
            struct Input
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 tank : TEXCOORD0;
                float2 uv : TEXCOORD1;
                half3 normal : TEXCOORD2;
                half4 tangent : TEXCOORD3;
                half2 bank : TEXCOORD4;
            };
            Varyings Vert(Input v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.tank = TransformObjectToWorldDir(v.positionOS.xyz, false);
                o.normal = TransformObjectToWorldNormal(v.normalOS);
                o.tangent = half4(TransformObjectToWorldDir(v.tangentOS.xyz, false), v.tangentOS.w * GetOddNegativeScale());
                o.uv = v.uv;
                o.bank = v.color.rg;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float3 p = i.tank;
                #if defined(_BACKDROP)
                    float depth = saturate((p.y + .72) / 1.19);
                    return half4(lerp(half3(.002,.013,.023),half3(.032,.36,.44),pow(depth,2.8)),1);
                #endif
                half4 albedo = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv) * _BaseColor;
                clip(albedo.a - _Cutoff);
                #if defined(_SAND)
                    half3 soil = SAMPLE_TEXTURE2D(_Soil,sampler_BaseMap,i.uv).rgb;
                    half3 gravel = SAMPLE_TEXTURE2D(_Gravel,sampler_BaseMap,i.uv).rgb;
                    albedo.rgb = lerp(albedo.rgb,soil,i.bank.x);
                    albedo.rgb = lerp(albedo.rgb,gravel,smoothstep(.12,.85,i.bank.y));
                #endif
                half3 bump = UnpackNormal(SAMPLE_TEXTURE2D(_NormalMap,sampler_NormalMap,i.uv));
                half3 N = normalize(i.normal);
                half3 B = cross(N,i.tangent.xyz) * i.tangent.w;
                N = normalize(N + .56 * (bump.x * i.tangent.xyz + bump.y * B));
                half3 lightDir = normalize(half3(.36,.78,.52));
                half diffuse = saturate(dot(lightDir,N));
                half roughness = SAMPLE_TEXTURE2D(_RoughnessMap,sampler_RoughnessMap,i.uv).r;
                half shine = pow(saturate(dot(N,normalize(lightDir+half3(0,.25,1)))),lerp(64,9,roughness));
                half3 lighting = half3(.32,.43,.49) + diffuse * half3(.66,.74,.73) + _Glow;
                // Two full cycles in the 250-frame, 30 fps loop.
                float t = _Time.y * (6.2831853 * 2.0 * 30.0 / 250.0);
                float2 q = 24 * p.xz + 1.45 * sin(14 * p.zx + t);
                half wave = saturate(1 - abs(sin(q.x + .7 * sin(t)) + cos(q.y + cos(t))) * 4);
                lighting += _Ripple * wave * wave * saturate(N.y) * half3(.45,.8,.9);
                return half4(albedo.rgb * lighting + shine * _Specular,1);
            }
            ENDHLSL
        }
    }
}
