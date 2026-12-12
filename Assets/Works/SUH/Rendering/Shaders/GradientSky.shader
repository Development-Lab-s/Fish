// 스테이지 무드용 스카이박스.
// 3색 그라데이션 + 태양 쪽 지평선 글로우 + 태양 원반/헤일로 + 절차적 구름 + 별.
// 태양 방향은 StageApplier 가 _FishSunDirection 전역값으로 넣어 준다(w=1 일 때만 사용).
Shader "Fish/GradientSky"
{
    Properties
    {
        [Header(Gradient)]
        _TopColor ("Top", Color) = (0.32, 0.55, 0.88, 1)
        _HorizonColor ("Horizon", Color) = (1, 0.86, 0.7, 1)
        _BottomColor ("Bottom", Color) = (0.5, 0.58, 0.6, 1)
        _TopExponent ("Top Falloff", Range(0.1, 4)) = 0.6
        _BottomExponent ("Bottom Falloff", Range(0.1, 4)) = 0.5
        _HorizonOffset ("Horizon Offset", Range(-0.3, 0.3)) = 0

        [Header(Sun)]
        [HDR] _SunColor ("Sun Color", Color) = (1.6, 1.3, 0.9, 1)
        _SunSize ("Sun Size (rad)", Range(0, 0.2)) = 0.045
        _SunHaloSize ("Halo Tightness", Range(1, 128)) = 12
        _SunHaloStrength ("Halo Strength", Range(0, 2)) = 0.5
        _HorizonGlowStrength ("Horizon Glow", Range(0, 2)) = 0.4

        [Header(Clouds)]
        [Toggle(_CLOUDS)] _Clouds ("Enable Clouds", Float) = 1
        _CloudColor ("Cloud Lit", Color) = (1, 0.96, 0.9, 1)
        _CloudShadeColor ("Cloud Shade", Color) = (0.7, 0.72, 0.85, 1)
        _CloudScale ("Cloud Scale", Range(0.1, 5)) = 1.2
        _CloudSpeed ("Cloud Speed", Range(0, 0.2)) = 0.01
        _CloudCoverage ("Cloud Coverage", Range(0, 1)) = 0.45
        _CloudSoftness ("Cloud Softness", Range(0.01, 0.5)) = 0.15
        _CloudOpacity ("Cloud Opacity", Range(0, 1)) = 0.85

        [Header(Stars)]
        [Toggle(_STARS)] _Stars ("Enable Stars", Float) = 0
        _StarDensity ("Star Density", Range(0, 1)) = 0.4
        _StarIntensity ("Star Intensity", Range(0, 4)) = 1.5
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local _CLOUDS
            #pragma shader_feature_local _STARS

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _TopColor;
                half4 _HorizonColor;
                half4 _BottomColor;
                half _TopExponent;
                half _BottomExponent;
                half _HorizonOffset;
                half4 _SunColor;
                half _SunSize;
                half _SunHaloSize;
                half _SunHaloStrength;
                half _HorizonGlowStrength;
                half4 _CloudColor;
                half4 _CloudShadeColor;
                half _CloudScale;
                half _CloudSpeed;
                half _CloudCoverage;
                half _CloudSoftness;
                half _CloudOpacity;
                half _StarDensity;
                half _StarIntensity;
            CBUFFER_END

            float4 _FishSunDirection;

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float2 Hash22(float2 p)
            {
                float3 p3 = frac(p.xyx * float3(0.1031, 0.1030, 0.0973));
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.xx + p3.yz) * p3.zy) * 2.0 - 1.0;
            }

            float Hash31(float3 p)
            {
                p = frac(p * 0.1031);
                p += dot(p, p.zyx + 31.32);
                return frac((p.x + p.y) * p.z);
            }

            float GradientNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * f * (f * (f * 6.0 - 15.0) + 10.0);
                float a = dot(Hash22(i), f);
                float b = dot(Hash22(i + float2(1, 0)), f - float2(1, 0));
                float c = dot(Hash22(i + float2(0, 1)), f - float2(0, 1));
                float d = dot(Hash22(i + float2(1, 1)), f - float2(1, 1));
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            float Fbm(float2 p)
            {
                const float2x2 rotation = float2x2(0.8, -0.6, 0.6, 0.8);
                float value = 0;
                float amplitude = 0.5;
                for (int octave = 0; octave < 3; octave++)
                {
                    value += amplitude * GradientNoise(p);
                    p = mul(rotation, p) * 2.03 + 17.1;
                    amplitude *= 0.5;
                }
                return value * 1.388 + 0.498;
            }

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.direction = input.positionOS.xyz;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 dir = normalize(input.direction);
                float height = dir.y - _HorizonOffset;

                half3 color = lerp(_HorizonColor.rgb, _TopColor.rgb, pow(saturate(height), _TopExponent));
                color = lerp(color, _BottomColor.rgb, pow(saturate(-height), _BottomExponent));

                float3 sunDir = _FishSunDirection.w > 0.5 ? _FishSunDirection.xyz : _MainLightPosition.xyz;
                sunDir = normalize(sunDir + float3(0, 1e-4, 0));
                float sunDot = dot(dir, sunDir);
                float towardSun = saturate(sunDot * 0.5 + 0.5);

                float horizonBand = 1.0 - saturate(abs(height) * 3.0);
                color += _SunColor.rgb * pow(towardSun, 4) * horizonBand * _HorizonGlowStrength;
                color += _SunColor.rgb * pow(saturate(sunDot), _SunHaloSize) * _SunHaloStrength;

                float cloudMask = 0;
            #if defined(_CLOUDS)
                float upward = saturate(dir.y * 5.0);
                if (upward > 0)
                {
                    float2 uv = dir.xz / (dir.y + 0.25) * _CloudScale;
                    uv += _Time.y * _CloudSpeed * float2(1.0, 0.35);
                    float density = Fbm(uv);
                    float threshold = 1.0 - _CloudCoverage;
                    cloudMask = smoothstep(threshold - _CloudSoftness, threshold + _CloudSoftness, density) * upward;

                    float towardLight = Fbm(uv + sunDir.xz * 0.12);
                    half shade = saturate((towardLight - density) * 2.6 + 0.45);
                    half3 cloud = lerp(_CloudShadeColor.rgb, _CloudColor.rgb, shade);
                    cloud += _SunColor.rgb * pow(saturate(sunDot), 8) * 0.5;
                    color = lerp(color, cloud, cloudMask * _CloudOpacity);
                }
            #endif

                float cosSun = cos(_SunSize);
                float disc = saturate((sunDot - cosSun) / max(1.0 - cosSun, 1e-4) * 6.0);
                color = lerp(color, _SunColor.rgb * 1.5, disc * (1.0 - cloudMask * _CloudOpacity * 0.85));

            #if defined(_STARS)
                float3 cellPos = dir * 220.0;
                float3 cell = floor(cellPos);
                float starHash = Hash31(cell);
                float starDist = length(frac(cellPos) - 0.5);
                float star = step(1.0 - _StarDensity * 0.06, starHash) * smoothstep(0.32, 0.05, starDist);
                float twinkle = 0.6 + 0.4 * sin(_Time.y * 2.5 + starHash * 97.0);
                color += star * twinkle * _StarIntensity * saturate(dir.y * 4.0) * (1.0 - cloudMask);
            #endif

                return half4(color, 1);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
