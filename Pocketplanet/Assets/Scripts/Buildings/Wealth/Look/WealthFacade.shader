Shader "PocketPlanet/WealthFacade"
{
    Properties
    {
        [PerRendererData] _MainTex ("Facade", 2D) = "white" {}
        [PerRendererData] _PictureArea ("Part of the texture", Vector) = (0, 0, 1, 1)
        [PerRendererData] _FacadeSize ("Size", Vector) = (1, 1, 0, 0)
        [PerRendererData] _Wealth ("From 0 for abysmal to 4 for wealthy", Float) = 2
        [PerRendererData] _PlasterTop ("No plaster falls off above this", Float) = 1
        [PerRendererData] _Seed ("Seed", Float) = 0
    }
    SubShader
    {
        // The same queue as the facade, see WindowGlass.
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            float4 _PictureArea;
            float4 _FacadeSize;
            float _Wealth;
            float _PlasterTop;
            float _Seed;

            static const float Block = 0.01;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 place : TEXCOORD0;
                half4 tint : COLOR;
            };

            Varyings Vert(float3 position : POSITION, float3 place : TEXCOORD0, half4 color : COLOR)
            {
                Varyings output;
                output.position = TransformObjectToHClip(position);
                output.place = place;
                output.tint = color;
                return output;
            }

            bool IsWall(float2 cell)
            {
                float2 share = (cell + 0.5) * Block / _FacadeSize.xy;
                if (any(share < 0) || any(share > 1))
                    return false;
                return SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_PointClamp, _PictureArea.xy + share * _PictureArea.zw, 0).a > 0.5;
            }

            float Scatter(float2 cell)
            {
                return frac(sin(dot(cell + _Seed, float2(12.9898, 78.233))) * 43758.5453);
            }

            float Blotches(float2 at)
            {
                float2 corner = floor(at);
                float2 within = smoothstep(0, 1, at - corner);
                return lerp(lerp(Scatter(corner), Scatter(corner + float2(1, 0)), within.x),
                    lerp(Scatter(corner + float2(0, 1)), Scatter(corner + 1), within.x), within.y);
            }

            half4 Brick(float2 cell)
            {
                float row = floor(cell.y / 3);
                bool mortar = frac(cell.y / 3) < 0.3 || frac((cell.x + 3 * fmod(row, 2)) / 6) < 0.16;
                half3 brick = lerp(half3(0.44, 0.24, 0.19), half3(0.54, 0.32, 0.24), Scatter(float2(floor((cell.x + 3 * fmod(row, 2)) / 6), row)));
                return half4(mortar ? half3(0.30, 0.25, 0.24) : brick, 1);
            }

            // Plaster falls off in patches, water leaves streaks below the roof and damp climbs up from the street.
            half4 Poor(float2 cell, float poverty)
            {
                float2 roof = float2(cell.x, _FacadeSize.y / Block - cell.y);
                if (cell.y * Block < _PlasterTop && Blotches(cell / 9 + 40) > 1.16 - 0.40 * poverty)
                    return Brick(cell);
                float streak = Scatter(float2(floor(cell.x / 2), 7));
                float damp = 5 + 9 * Blotches(float2(cell.x / 5, 3));
                half dirt = 0.30 * poverty;
                if (streak > 0.55 && roof.y < (20 + 70 * frac(streak * 17)) * poverty)
                    dirt += 0.26;
                if (cell.y < damp * poverty)
                    dirt += 0.24;
                if (Scatter(cell) > 0.93)
                    dirt += 0.12;
                return half4(0.16, 0.14, 0.12, dirt);
            }

            // A moulding along the roof and blocks at the corners: cream first, gold later.
            half4 Rich(float2 cell, float riches)
            {
                bool golden = riches > 0.75;
                half3 body = golden ? half3(0.95, 0.72, 0.24) : half3(0.97, 0.91, 0.78);
                half3 shine = golden ? half3(1.00, 0.92, 0.60) : half3(1.00, 0.98, 0.92);
                half3 shade = golden ? half3(0.64, 0.40, 0.14) : half3(0.72, 0.62, 0.50);
                if (riches > 0.3)
                {
                    if (!IsWall(cell + float2(0, 1))) return half4(shine, 1);
                    if (!IsWall(cell + float2(0, 3))) return half4(body, 1);
                    if (!IsWall(cell + float2(0, 4))) return half4(shade, 1);
                }
                float block = fmod(floor(cell.y / 5), 2);
                if (riches > 0.45 && (!IsWall(cell + float2(2 + block, 0)) || !IsWall(cell - float2(2 + block, 0))))
                    return half4(frac(cell.y / 5) < 0.2 ? shade : body, 1);
                return half4(1.0, 0.95, 0.80, 0.12 * riches);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                if (input.place.z > 0.5 && input.place.z < 1.5)
                    return input.tint;
                float2 cell = floor(input.place.xy / Block);
                clip(IsWall(cell) ? 1 : -1);
                if (input.place.z > 1.5)
                    return half4(half3(0.30, 0.27, 0.20) * input.tint.rgb, 0.18 * saturate(2 - _Wealth) * input.tint.a);
                half4 paint = _Wealth < 2 ? Poor(cell, (2 - _Wealth) / 2) : Rich(cell, (_Wealth - 2) / 2);
                return half4(paint.rgb * input.tint.rgb, paint.a * input.tint.a);
            }
            ENDHLSL
        }
    }
}
