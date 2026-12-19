
Shader "Overdrive11/LowPolyWater_URP"
{
    Properties
    {
        _DeepColor ("Deep Blue", Color) = (0.015, 0.16, 0.34, 1)
        _MidColor ("Ocean Blue", Color) = (0.02, 0.40, 0.65, 1)
        _LightColor ("Turquoise", Color) = (0.08, 0.68, 0.76, 1)
        _FoamColor ("Wave Color", Color) = (0.35, 0.85, 0.88, 1)

        _Scale ("Patch Size", Range(0.3, 5)) = 1.4
        _Speed ("Wave Speed", Range(0, 1)) = 0.12
        _Foam ("Foam Amount", Range(0, 1)) = 0.12
        _Contrast ("Color Contrast", Range(0, 1)) = 0.5
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "LowPolyWater"

            Tags
            {
                "LightMode" = "UniversalForward"
            }

            Cull Back
            ZWrite On
            Blend One Zero

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)

                half4 _DeepColor;
                half4 _MidColor;
                half4 _LightColor;
                half4 _FoamColor;

                float _Scale;
                float _Speed;
                float _Foam;
                float _Contrast;

            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            float2 Hash22(float2 p)
            {
                p = float2(
                    dot(p, float2(127.1, 311.7)),
                    dot(p, float2(269.5, 183.3))
                );

                return frac(sin(p) * 43758.5453);
            }

            Varyings Vert(Attributes input)
            {
                Varyings output;

                float3 worldPos =
                    TransformObjectToWorld(input.positionOS.xyz);

                output.positionWS = worldPos;

                output.positionHCS =
                    TransformWorldToHClip(worldPos);

                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.positionWS.xz * _Scale;

                float t = _Time.y * _Speed;

                // Animated water movement
                uv += float2(t, t * 0.55);

                float2 grid = floor(uv);
                float2 local = frac(uv);

                float nearestDistance = 100;
                float secondDistance = 100;

                float variation = 0;

                // Find irregular polygon-like water patches
                [unroll]
                for (int y = -1; y <= 1; y++)
                {
                    [unroll]
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 offset = float2(x, y);

                        float2 cell = grid + offset;

                        float2 random = Hash22(cell);

                        float2 cellPoint =
                            offset + 0.5 +
                            (random - 0.5) * 0.55;

                        float2 delta = local - cellPoint;

                        float distanceSq =
                            dot(delta, delta);

                        if (distanceSq < nearestDistance)
                        {
                            secondDistance = nearestDistance;
                            nearestDistance = distanceSq;
                            variation = random.x;
                        }
                        else if (distanceSq < secondDistance)
                        {
                            secondDistance = distanceSq;
                        }
                    }
                }

                // Three flat water color groups
                half3 color = _DeepColor.rgb;

                color = lerp(
                    color,
                    _MidColor.rgb,
                    step(0.35, variation)
                );

                color = lerp(
                    color,
                    _LightColor.rgb,
                    step(0.72, variation) * _Contrast
                );

                // Geometric wave borders
                float edge = secondDistance - nearestDistance;

                float border = 1.0 - smoothstep(
                    0.008,
                    0.045,
                    edge
                );

                // Only selected borders receive highlights
                float highlight =
                    border * step(0.78, variation);

                color = lerp(
                    color,
                    _FoamColor.rgb,
                    highlight * _Foam
                );

                return half4(color, 1);
            }

            ENDHLSL
        }
    }

    FallBack Off
}
