Shader "PocketPlanet/PlanetCrust"
{
    Properties
    {
        [NoScaleOffset] _Pattern ("Pattern", 2D) = "black" {}
        [NoScaleOffset] _RoadMap ("Road frontage", 2D) = "black" {}
        _PlanetRadius ("Planet radius", Float) = 1
        _Mood ("Mood", Range(-1, 1)) = 0
    }

    SubShader
    {
        // One step after the planet's face, which has the same sorting order.
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+1" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "PlanetCrust"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Lava.hlsl"

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_Pattern);
            TEXTURE2D(_RoadMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _Pattern_TexelSize;
                float _PlanetRadius;
                float _Mood;
            CBUFFER_END

            static const half3 Basalt = half3(0.17, 0.13, 0.14);
            static const float StreetDepth = 0.30;

            Varyings Vert(float3 position : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(position);
                output.uv = uv;
                return output;
            }

            bool IsStreet(float2 disc)
            {
                if ((1.0 - length(disc)) * _PlanetRadius >= StreetDepth) return false;
                float turn = frac(atan2(disc.y, disc.x) / TWO_PI + 1.0);
                return SAMPLE_TEXTURE2D_LOD(_RoadMap, sampler_PointClamp, float2(turn, 0.5), 0).r > 0.5;
            }

            float Flow(float2 cell)
            {
                return sin(cell.x * 0.13 + _Time.y * 0.9) * sin(cell.y * 0.11 - _Time.y * 0.7) * 0.14;
            }

            // Scorched slabs first, then seams that glow, split open and fill with lava.
            half4 Land(half3 texel, float doom, float flow)
            {
                float heat = texel.r > 0.0 ? doom + texel.r - 1.0 : -1.0;
                if (heat > 0.0) return half4(LavaColor(0.15 + heat * 1.9 + flow), 1.0);

                float scorch = floor(saturate((doom + texel.g - 1.0) * 3.5) * 5.0 + 0.5) / 5.0;
                half4 rock = half4(Basalt * (0.35 + 1.1 * texel.b), 0.94 * scorch);
                if (heat > -0.04) return half4(Basalt * 0.3, 1.0);
                float glow = saturate(1.0 + heat * 3.2) * saturate(doom * 2.0) * 0.55;
                half3 glowing = half3(0.72, 0.16, 0.03);
                float alpha = max(rock.a, glow);
                return half4(lerp(rock.rgb, glowing, glow / max(alpha, 1e-3) * (1.0 - 0.45 * rock.a)), alpha);
            }

            // Dark floes drift on a sea of lava. They melt away towards the worst mood.
            half4 Sea(half3 texel, float doom, float flow)
            {
                float molten = smoothstep(0.45, 0.8, doom);
                float crusted = lerp(0.95, 0.42, molten) + texel.b * 0.25;
                float heat = texel.r + flow - crusted;
                half3 color = heat > 0.0 ? LavaColor(0.25 + heat * 1.8) : lerp(Basalt * 1.1, half3(0.42, 0.08, 0.03), saturate(1.0 + heat * 2.5));
                return half4(color, molten);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 texel = SAMPLE_TEXTURE2D_LOD(_Pattern, sampler_PointClamp, input.uv, 0);
                float2 disc = input.uv * 2.0 - 1.0;
                clip(texel.a - 0.25);
                if (IsStreet(disc)) discard;

                float flow = Flow(floor(input.uv * _Pattern_TexelSize.zw));
                float doom = -_Mood;
                half4 color = texel.a > 0.75 ? Sea(texel.rgb, doom, flow) : Land(texel.rgb, doom, flow);
                clip(color.a - 0.004);
                return color;
            }
            ENDHLSL
        }
    }
}
