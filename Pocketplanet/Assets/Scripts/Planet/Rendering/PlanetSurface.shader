Shader "PocketPlanet/PlanetSurface"
{
    Properties
    {
        [NoScaleOffset] _BiomeMap ("Biome Map", 2D) = "black" {}
        [NoScaleOffset] _Palette ("Palette", 2D) = "white" {}
        [NoScaleOffset] _RoadMap ("Road frontage", 2D) = "black" {}
        [NoScaleOffset] _SnowMap ("Snow on the road", 2D) = "black" {}
        [NoScaleOffset] _WealthMap ("Wealth along the street", 2D) = "gray" {}
        [NoScaleOffset] _Cracks ("Cracks from below", 2D) = "black" {}
        _PlanetRadius ("Planet radius", Float) = 1
        _BiomeCount ("Biome Count", Float) = 1
        _Mood ("Mood", Range(-1, 1)) = 0
        _Doom ("How bad the mood is, for the cracks", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "PlanetSurface"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Lava.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float2 disc : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 disc : TEXCOORD1;
                float gridScale : TEXCOORD2;
            };

            TEXTURE2D(_BiomeMap);
            TEXTURE2D(_Palette);
            TEXTURE2D(_RoadMap);
            TEXTURE2D(_SnowMap);
            TEXTURE2D(_WealthMap);
            TEXTURE2D(_Cracks);

            CBUFFER_START(UnityPerMaterial)
                float4 _BiomeMap_TexelSize;
                float _BiomeCount;
                float _Mood;
                float _Doom;
                float _PlanetRadius;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.disc = input.disc;
                // Quad corners have disc.x = ±1. The square biome grid extends past those corners.
                output.gridScale = rcp(abs(input.uv.x - 0.5));
                return output;
            }

            half4 PaletteColor(float u, float row)
            {
                return SAMPLE_TEXTURE2D(_Palette, sampler_PointClamp, float2(u, (row + 0.5) / 3.0));
            }

            half3 Street(float depth, float turn, float pixelWidth)
            {
                float dash = frac(turn * round(TWO_PI * _PlanetRadius / 0.22));
                half3 paving = dash < 0.07 ? half3(0.60, 0.62, 0.67) : half3(0.95, 0.88, 0.72);
                half3 curb = half3(0.59, 0.60, 0.65);
                half3 asphalt = half3(0.25, 0.31, 0.42);
                float stripe = 1.0 - smoothstep(0.005, 0.008 + pixelWidth, abs(depth - 0.18));
                float marking = stripe * step(dash, 0.51) * saturate(0.019 / pixelWidth);
                asphalt = lerp(asphalt, half3(1.0, 0.85, 0.49), marking);
                if (depth < 0.062) return paving;
                if (depth < 0.087) return curb;
                if (depth < 0.264) return asphalt;
                if (depth < 0.279) return paving;
                return curb;
            }

            float Scatter(float2 cell)
            {
                return frac(sin(dot(cell, float2(12.9898, 78.233))) * 43758.5453);
            }

            // A poor street loses slabs and lane markings and gets potholes, weeds and litter.
            half3 PoorStreet(half3 street, float depth, float2 cell, float poverty)
            {
                float2 clump = floor(cell / float2(3.0, 2.0));
                float chance = Scatter(clump + 17.0);
                bool walk = depth < 0.087 || depth >= 0.264;
                half3 worn = street * (walk ? half3(0.66, 0.62, 0.56) : half3(0.92, 0.84, 0.74));
                street = lerp(street, worn, poverty);
                if (!walk)
                {
                    if (street.r > 0.5 && chance < 0.8 * poverty) street = half3(0.28, 0.30, 0.36);
                    if (chance > 1.0 - 0.06 * poverty) return half3(0.13, 0.12, 0.14);
                    if (Scatter(clump - float2(0.0, 1.0) + 17.0) > 1.0 - 0.06 * poverty) return half3(0.42, 0.40, 0.38);
                    return street;
                }
                if (chance > 1.0 - 0.14 * poverty) return half3(0.34, 0.29, 0.24);
                float litter = Scatter(cell + 5.0);
                if (litter > 1.0 - 0.02 * poverty) return half3(0.86, 0.84, 0.76);
                if (litter < 0.06 * poverty) return half3(0.34, 0.44, 0.20);
                return street;
            }

            // A rich street has polished slabs in two colours, a gilded curb and lines along both sides.
            half3 RichStreet(half3 street, float depth, float turn, float riches, float pixelWidth)
            {
                float slab = floor(turn * round(TWO_PI * _PlanetRadius / 0.11));
                bool walk = depth < 0.062 || depth >= 0.264 && depth < 0.279;
                half3 fine;
                if (walk) fine = frac(slab * 0.5) < 0.25 ? half3(1.0, 0.97, 0.90) : half3(0.84, 0.62, 0.58);
                else if (depth < 0.087 || depth >= 0.279) fine = half3(0.95, 0.73, 0.28);
                else
                {
                    float side = min(abs(depth - 0.098), abs(depth - 0.253));
                    fine = lerp(half3(0.96, 0.95, 0.92), street * half3(0.80, 0.84, 0.98), smoothstep(0.003, 0.004 + pixelWidth, side));
                }
                return lerp(street, fine, saturate(riches * 1.3));
            }

            half3 WealthyStreet(half3 street, float depth, float turn, float pixelWidth)
            {
                float wealth = SAMPLE_TEXTURE2D_LOD(_WealthMap, sampler_LinearRepeat, float2(turn, 0.5), 0).r * 2.0 - 1.0;
                if (wealth > 0.02) return RichStreet(street, depth, turn, wealth, pixelWidth);
                float2 cell = floor(float2(turn * round(TWO_PI * _PlanetRadius / 0.016), depth / 0.012));
                return wealth < -0.02 ? PoorStreet(street, depth, cell, -wealth) : street;
            }

            // Snow covers the street except for the tracks of the cars. Where the snow zone ends it gets patchy.
            half3 SnowyStreet(half3 street, float depth, float turn, float cover)
            {
                float2 cell = floor(float2(turn * round(TWO_PI * _PlanetRadius / 0.03), depth / 0.012));
                if (Scatter(float2(floor(cell.x / 3.0), cell.y)) >= cover) return street;

                half3 snow = half3(0.94, 0.97, 1.0);
                float ragged = (Scatter(float2(cell.x, 0.0)) - 0.5) * 0.008;
                float fromLane = abs(abs(depth - 0.1755) - 0.044);
                bool track = abs(fromLane - 0.019) + ragged < 0.009;
                bool gutter = depth >= 0.062 && depth < 0.087 || depth >= 0.279;
                if (track) snow = lerp(street, half3(0.60, 0.67, 0.78), 0.55);
                else if (gutter) snow = half3(0.76, 0.84, 0.94);
                return snow * lerp(1.0, 0.6, saturate(-_Mood));
            }

            half3 ShadePlanet(half3 color, float2 uv, float gridScale)
            {
                // Sample the hemisphere on quarter-block tiles so the light follows the biome grid.
                float tiles = max(1.0, _BiomeMap_TexelSize.z) * 4.0;
                float2 tile = (floor(uv * tiles) + 0.5) / tiles - 0.5;
                float2 xy = tile * gridScale;
                float z = sqrt(saturate(1.0 - dot(xy, xy)));
                float sun = dot(float3(xy, z), float3(-0.36, 0.48, 0.8));
                float rim = 1.0 - smoothstep(0.0, 0.55, z);
                float diffuse = saturate(0.4 + 0.6 * sun - 0.22 * rim);
                half light = floor(diffuse * 10.0 + 0.5) * 0.1h;
                half3 shade = lerp(half3(0.53, 0.61, 0.77), half3(1.04, 1.04, 1.0), light);
                return color * shade + half3(0.03, 0.05, 0.10) * (1.0 - z);
            }

            half3 SurfaceDetail(half3 ground, float2 disc, float radius, float edge)
            {
                float depth = (1.0 - radius) * _PlanetRadius;
                if (depth >= 0.30) return ground;

                float turn = frac(atan2(disc.y, disc.x) / TWO_PI + 1.0);
                float road = SAMPLE_TEXTURE2D_LOD(_RoadMap, sampler_PointClamp, float2(turn, 0.5), 0).r;
                if (road < 0.5) return ground;
                half3 street = Street(depth, turn, edge * _PlanetRadius);
                street = WealthyStreet(street, depth, turn, edge * _PlanetRadius);
                float cover = SAMPLE_TEXTURE2D_LOD(_SnowMap, sampler_PointClamp, float2(turn, 0.5), 0).r;
                return cover > 0.0 ? SnowyStreet(street, depth, turn, cover) : street;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float distanceFromCenter = length(input.disc);
                float edge = max(fwidth(distanceFromCenter), 1e-4);
                float alpha = 1.0 - smoothstep(1.0 - edge, 1.0, distanceFromCenter);
                clip(alpha - 0.001);

                float biomeIndex = round(SAMPLE_TEXTURE2D(_BiomeMap, sampler_PointClamp, input.uv).r * 255.0);
                clip(254.5 - biomeIndex);

                float u = (biomeIndex + 0.5) / _BiomeCount;
                half4 doom = PaletteColor(u, 0);
                half4 normal = PaletteColor(u, 1);
                half4 hallowed = PaletteColor(u, 2);
                half4 color = _Mood < 0 ? lerp(normal, doom, -_Mood) : lerp(normal, hallowed, _Mood);
                half3 ground = ShadePlanet(color.rgb, input.uv, input.gridScale);
                ground *= lerp(half3(1.0, 1.0, 1.0), half3(0.66, 0.60, 0.62), smoothstep(0.5, 1.0, _Doom));
                float crack = SAMPLE_TEXTURE2D_LOD(_Cracks, sampler_PointClamp, input.disc * 0.5 + 0.5, 0).r;
                if (crack > 0.0 && _Doom > 0.0)
                    ground = CrackedGround(ground, crack, _Doom, distanceFromCenter * 0.5);
                return half4(SurfaceDetail(ground, input.disc, distanceFromCenter, edge), alpha);
            }
            ENDHLSL
        }
    }
}
