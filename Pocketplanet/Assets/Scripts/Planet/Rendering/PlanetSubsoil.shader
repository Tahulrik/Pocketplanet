Shader "PocketPlanet/PlanetSubsoil"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        [NoScaleOffset] _Pattern ("Pattern", 2D) = "black" {}
        [NoScaleOffset] _Palette ("Palette", 2D) = "white" {}
        _Mood ("Mood", Range(-1, 1)) = 0
        _LavaEdge ("Lava edge", Color) = (0.48, 0.06, 0.02, 1)
        _Lava ("Lava", Color) = (0.90, 0.20, 0.0, 1)
        _LavaCore ("Lava core", Color) = (1.0, 0.50, 0.0, 1)
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Cull Off

        Pass
        {
            Name "PlanetSubsoil"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_Pattern);
            TEXTURE2D(_Palette);

            CBUFFER_START(UnityPerMaterial)
                float4 _Pattern_TexelSize;
                float4 _Palette_TexelSize;
                half4 _LavaEdge;
                half4 _Lava;
                half4 _LavaCore;
                float _Mood;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            half3 PaletteColor(float column, float row)
            {
                return SAMPLE_TEXTURE2D_LOD(_Palette, sampler_PointClamp, (float2(column, row) + 0.5) * _Palette_TexelSize.xy, 0).rgb;
            }

            float Hash(float2 cell)
            {
                return frac(sin(dot(cell, float2(12.9898, 78.233))) * 43758.5453);
            }

            // Opens from the middle of a crack to its sides as the mood drops: a warm glow, a dark split, then lava.
            half3 Lava(half3 ground, float earliness, float depth)
            {
                float doom = -_Mood;
                float heat = doom + earliness - 1.0;
                float pulse = 0.07 * sin(_Time.y * 1.6 + depth * 60.0 + earliness * 9.0);
                ground += half3(0.16, 0.03, 0.0) * saturate((heat + 0.35) * 3.0) * saturate(doom * 3.0);
                ground *= heat > -0.10 && doom > 0.04 ? 0.45 : 1.0;
                float level = floor(saturate((heat + pulse) * 1.5) * 5.0 + 0.5) / 5.0;
                half3 lava = level < 0.5 ? lerp(_LavaEdge.rgb, _Lava.rgb, level * 2.0) : lerp(_Lava.rgb, _LavaCore.rgb, level * 2.0 - 1.0);
                return heat > 0.0 ? lava : ground;
            }

            half3 Growth(half3 ground, float earliness, float kind, float2 cell)
            {
                float grown = _Mood + earliness - 1.0;
                if (grown <= 0.0) return ground;
                float twinkle = kind > 0.5 ? smoothstep(0.9, 1.0, sin(_Time.y * 1.1 + Hash(floor(cell / 3.0)) * TWO_PI)) * 0.45 : 0.0;
                half3 color = PaletteColor(kind, 3.0) * (0.72 + 0.28 * saturate(grown * 3.0));
                return lerp(ground, color, saturate(grown * 6.0)) + twinkle;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 texel = SAMPLE_TEXTURE2D_LOD(_Pattern, sampler_PointClamp, input.uv, 0);
                float packed = round(texel.a * 255.0);
                clip(254.5 - packed);

                float band = floor(packed / 8.0);
                float kind = packed - band * 8.0;
                half3 ground = lerp(PaletteColor(band, 1.0), PaletteColor(band, _Mood < 0.0 ? 0.0 : 2.0), abs(_Mood));
                ground += texel.g - 128.0 / 255.0;

                float2 cell = floor(input.uv * _Pattern_TexelSize.zw);
                if (texel.r > 0.0 && _Mood < 0.0)
                    ground = Lava(ground, texel.r, length(input.uv - 0.5));
                if (texel.b > 0.0 && _Mood > 0.0)
                    ground = Growth(ground, texel.b, kind, cell);
                return half4(ground, 1.0) * input.color;
            }
            ENDHLSL
        }
    }
}
