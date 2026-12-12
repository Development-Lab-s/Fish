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
            float4 _FishMoonDirection;
            float4 _FishStarAxis;
            float _FishNight;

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

            float3 RotateAround(float3 v, float3 axis, float angle)
            {
                float s, c;
                sincos(angle, s, c);
                return v * c + cross(axis, v) * s + axis * dot(axis, v) * (1.0 - c);
            }

            float2 CubeFace(float3 d, out float face)
            {
                float3 a = abs(d);
                if (a.x >= a.y && a.x >= a.z)
                {
                    face = d.x > 0 ? 0 : 1;
                    return d.yz / a.x;
                }
                if (a.y >= a.z)
                {
                    face = d.y > 0 ? 2 : 3;
                    return d.xz / a.y;
                }
                face = d.z > 0 ? 4 : 5;
                return d.xy / a.z;
            }

            half3 StarLayer(float2 faceUV, float face, float scale, float chance, float pixel, float seed, float horizon)
            {
                float2 cellPos = faceUV * scale;
                float2 cell = floor(cellPos);
                float3 key = float3(cell, face * 131.0 + seed);
                float pick = Hash31(key);
                if (pick < 1.0 - chance)
                    return 0;

                float2 center = float2(Hash31(key + 11.7), Hash31(key + 23.3)) * 0.5 + 0.25;
                float2 offset = frac(cellPos) - center;
                float rank = (pick - (1.0 - chance)) / chance;
                float size = lerp(0.00035, 0.0011, rank * rank) * scale;
                float radius = max(size, pixel * scale * 0.6);
                float core = exp(-dot(offset, offset) / (radius * radius)) * (size / radius);
                float bright = 0.25 + pow(rank, 6.0) * 4.0;

                float warmth = Hash31(key + 51.9);
                half3 tint = warmth < 0.2 ? half3(1.0, 0.76, 0.56) : (warmth < 0.5 ? half3(0.72, 0.84, 1.0) : half3(1.0, 0.97, 0.94));
                float shimmer = 1.0 + (0.2 + 0.5 * horizon) * sin(_Time.y * (1.7 + warmth * 4.3) + pick * 91.0);
                return tint * core * bright * shimmer;
            }

            half3 MilkyWay(float3 sd, out float band)
            {
                const float3 pole = float3(0.36, 0.62, 0.7);
                float3 n = normalize(pole);
                float3 t1 = normalize(cross(n, float3(0, 0, 1)));
                float3 t2 = cross(n, t1);
                float lat = dot(sd, n);
                float2 uv = float2(dot(sd, t1), dot(sd, t2)) * 2.6 + lat * 4.0;

                band = exp(-lat * lat * 28.0);
                if (band < 0.004)
                    return 0;

                float haze = saturate(Fbm(uv + 7.3) * 1.2 - 0.15) * (0.6 + 0.4 * Fbm(uv * 3.1 - 2.4));
                float dust = smoothstep(0.42, 0.62, Fbm(uv * 2.2 + 31.0)) * exp(-lat * lat * 220.0);
                float heart = pow(saturate(dot(sd, t1)), 4.0);
                half3 tint = lerp(half3(0.38, 0.44, 0.78), half3(1.0, 0.82, 0.62), heart * band);
                return tint * band * haze * (1.0 - dust * 0.75) * (0.2 + heart * 0.35);
            }

            half3 Moon(float3 dir, float3 moonDir, float pixel, out float cover, out half3 glow)
            {
                const float radius = 0.022;
                float3 right = normalize(cross(float3(0, 1, 0), moonDir));
                float3 up = cross(moonDir, right);
                float facing = dot(dir, moonDir);
                float2 disc = float2(dot(dir, right), dot(dir, up)) / radius;
                float r = length(disc);
                cover = facing > 0 ? saturate((1.0 - r) / max(pixel / radius * 1.5, 0.02)) : 0;

                float limb = sqrt(saturate(1.0 - r * r));
                float maria = 0;
                float craters = 0;
                if (cover > 0)
                {
                    maria = smoothstep(0.35, 0.65, Fbm(disc * 1.7 + 4.2));
                    craters = Fbm(disc * 5.3 - 1.7);
                }
                half shade = lerp(0.62, 1.0, maria) * lerp(0.9, 1.05, craters) * lerp(0.75, 1.0, limb);

                float lit = saturate(facing);
                glow = half3(0.55, 0.65, 0.95) * (pow(lit, 2000.0) * 0.5 + pow(lit, 90.0) * 0.12);
                return half3(1.0, 0.96, 0.88) * shade * 1.6;
            }

            half3 ShootingStar(float3 dir, float pixel)
            {
                const float period = 5.0;
                const float life = 0.9;
                float slot = floor(_Time.y / period);
                float age = _Time.y - slot * period;
                float roll = Hash31(float3(slot, 3.7, 1.3));
                if (age > life || roll > 0.65)
                    return 0;

                float3 forward = -UNITY_MATRIX_V[2].xyz;
                forward = normalize(float3(forward.x, 0, forward.z) + float3(0, 0, 1e-4));
                float3 right = normalize(cross(float3(0, 1, 0), forward));
                float facing = dot(dir, forward);
                if (facing <= 0.05)
                    return 0;

                float2 view = float2(dot(dir, right), dir.y) / facing;
                float side = roll < 0.325 ? 1.0 : -1.0;
                float2 start = float2(Hash31(float3(slot, 5.1, 9.2)) * 1.6 - 0.8, 0.14 + Hash31(float3(slot, 8.3, 2.9)) * 0.22);
                float2 travel = normalize(float2(side, -0.35 - Hash31(float3(slot, 1.9, 6.6)) * 0.5));
                float progress = age / life;
                float2 head = start + travel * progress * 0.5;
                float2 tail = head - travel * 0.18 * saturate(progress * 4.0);

                float2 trail = head - tail;
                float2 toPixel = view - tail;
                float along = saturate(dot(toPixel, trail) / max(dot(trail, trail), 1e-6));
                float gap = length(toPixel - trail * along);
                float width = max(0.002, pixel * 1.2);
                float streak = exp(-gap * gap / (width * width)) * along * along;
                return half3(0.9, 0.95, 1.0) * streak * sin(progress * PI) * 2.5;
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
                float pixel = length(fwidth(dir));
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

                UNITY_BRANCH
                if (_FishNight > 0.001)
                {
                    half clear = 1.0 - cloudMask * _CloudOpacity;
                    half above = saturate(dir.y * 8.0);
                    half horizon = saturate(1.0 - dir.y * 3.0);
                    half extinction = lerp(0.35, 1.0, saturate(dir.y * 2.5));

                    float3 starDir = RotateAround(dir, _FishStarAxis.xyz, _FishStarAxis.w);
                    float band;
                    half3 galaxy = MilkyWay(starDir, band);
                    float face;
                    float2 faceUV = CubeFace(starDir, face);
                    half3 stars = StarLayer(faceUV, face, 45.0, 0.05, pixel, 1.3, horizon)
                        + StarLayer(faceUV, face, 95.0, 0.06, pixel, 7.9, horizon)
                        + StarLayer(faceUV, face, 180.0, 0.05 + band * 0.25, pixel, 15.1, horizon) * 0.6;

                    float moonCover;
                    half3 moonGlow;
                    half3 moon = Moon(dir, normalize(_FishMoonDirection.xyz), pixel, moonCover, moonGlow);
                    half moonUp = saturate(dir.y * 60.0 + 0.5);

                    half3 nightSky = (galaxy + stars) * extinction * clear * above * (1.0 - moonCover * moonUp);
                    nightSky += ShootingStar(dir, pixel) * clear * above;
                    nightSky += moonGlow * moonUp * lerp(1.0, 0.6, cloudMask);
                    color += nightSky * _FishNight;
                    color = lerp(color, moon, moonCover * moonUp * _FishNight * (1.0 - cloudMask * _CloudOpacity * 0.8));
                }

                return half4(color, 1);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
