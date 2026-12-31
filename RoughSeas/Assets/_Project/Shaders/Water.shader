// Flat, stylised sea: two blues, small waves that come and go, and the shadows of islands and ships.
Shader "Rough Seas/Water"
{
    Properties
    {
        _BaseColor ("Colour", Color) = (0.24, 0.64, 0.71, 1)
        _DeepColor ("Deep colour", Color) = (0.19, 0.58, 0.68, 1)
        _WaveColor ("Wave colour", Color) = (0.62, 0.87, 0.89, 0.8)
        _PatchSize ("Size of the patches", Float) = 6
        _WaveSpacing ("Distance between waves", Vector) = (2.3, 1.25, 0, 0)
        _WaveLength ("Length of a wave", Float) = 0.42
        _WaveWidth ("Width of a wave", Float) = 0.045
        _Speed ("Speed", Float) = 0.6
        _ShadowStrength ("Strength of the shadows", Range(0, 1)) = 0.3
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "Water"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _DeepColor;
                half4 _WaveColor;
                float4 _WaveSpacing;
                float _PatchSize;
                float _WaveLength;
                float _WaveWidth;
                float _Speed;
                half _ShadowStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            float2 Random(float2 cell)
            {
                float2 mixed = float2(dot(cell, float2(127.1, 311.7)), dot(cell, float2(269.5, 183.3)));
                return frac(sin(mixed) * 43758.5453);
            }

            float Noise(float2 position)
            {
                float2 cell = floor(position);
                float2 local = frac(position);
                float2 blend = local * local * (3.0 - 2.0 * local);
                float bottom = lerp(Random(cell).x, Random(cell + float2(1, 0)).x, blend.x);
                float top = lerp(Random(cell + float2(0, 1)).x, Random(cell + float2(1, 1)).x, blend.x);
                return lerp(bottom, top, blend.y);
            }

            // One short curved stroke in each cell of a grid, which fades in and out.
            half Waves(float2 position, float time)
            {
                float row = floor(position.y / _WaveSpacing.y);
                position.x += 0.5 * _WaveSpacing.x * fmod(abs(row), 2.0);

                float2 cell = float2(floor(position.x / _WaveSpacing.x), row);
                float2 random = Random(cell);
                float2 centre = (cell + 0.5 + 0.45 * (random - 0.5)) * _WaveSpacing.xy;
                float2 local = position - centre;
                local.x -= 0.12 * sin(0.5 * time + 6.2831 * random.y);

                float along = saturate(abs(local.x) / _WaveLength);
                float width = _WaveWidth * (1.0 - along * along);
                float offset = abs(local.y - 0.055 * cos(local.x * 10.0));
                float softness = fwidth(position.y);
                half stroke = 1.0 - smoothstep(width - softness, width + softness, offset);
                return stroke * step(along, 0.999) * smoothstep(0.1, 0.8, sin(time + 6.2831 * random.x));
            }

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float2 position = input.positionWS.xz;
                float time = _Time.y * _Speed;

                float patches = Noise(position / _PatchSize + 0.08 * time);
                half3 colour = lerp(_DeepColor.rgb, _BaseColor.rgb, smoothstep(0.2, 0.8, patches));
                colour = lerp(colour, _WaveColor.rgb, Waves(position, time) * _WaveColor.a);

                Light sun = GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                colour *= lerp(1.0 - _ShadowStrength, 1.0, sun.shadowAttenuation);
                return half4(colour, 1);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
