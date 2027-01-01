Shader "PocketPlanet/BridgeSurface"
{
    Properties
    {
        [PerRendererData] _MainTex ("Bridge", 2D) = "white" {}
        [PerRendererData] _StreetMap ("Wealth and happiness along the street", 2D) = "gray" {}
        [PerRendererData] _Area ("Left, bottom, width and height", Vector) = (0, 0, 1, 1)
        [PerRendererData] _Break ("Half the gap, water line, how far it has fallen", Vector) = (1, -0.84, 0, 0)
        [PerRendererData] _Bridge ("Planet radius, place on the rim as a turn, half the span, walkway", Vector) = (1, 0, 1, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "../../Planet/Rendering/Street.hlsl"

        TEXTURE2D(_MainTex);
        TEXTURE2D(_StreetMap);
        float4 _Area;
        float4 _Bridge;
        float4 _Break;

        static const float Block = 0.01;
        static const float Rail = 0.1;
        static const float RoadBottom = -0.30;
        static const float Underside = -0.38;
        static const float Barrier = -0.087;

        struct Varyings
        {
            float4 position : SV_POSITION;
            float2 uv : TEXCOORD0;
            half4 tint : COLOR;
        };

        Varyings Vert(float3 position : POSITION, float2 uv : TEXCOORD0, half4 color : COLOR)
        {
            Varyings output;
            output.position = TransformObjectToHClip(position);
            output.uv = uv;
            output.tint = color;
            return output;
        }

        // The same bend as BridgeCurve, from the middle of the bridge along the rim and up from it.
        float2 Straighten(float2 uv)
        {
            float2 fromCentre = _Area.xy + uv * _Area.zw + float2(0.0, _Bridge.x);
            return float2(atan2(fromCentre.x, fromCentre.y) * _Bridge.x, length(fromCentre) - _Bridge.x);
        }

        half4 PictureAt(float2 place)
        {
            float angle = place.x / _Bridge.x;
            float2 local = float2(sin(angle), cos(angle)) * (_Bridge.x + place.y) - float2(0.0, _Bridge.x);
            float2 uv = (local - _Area.xy) / _Area.zw;
            return any(uv != saturate(uv)) ? 0.0 : SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_PointClamp, uv, 0);
        }

        float Blotches(float2 at)
        {
            float2 corner = floor(at);
            float2 within = smoothstep(0.0, 1.0, at - corner);
            return lerp(lerp(Scatter(corner), Scatter(corner + float2(1.0, 0.0)), within.x),
                lerp(Scatter(corner + float2(0.0, 1.0)), Scatter(corner + 1.0), within.x), within.y);
        }

        float Shine(half3 color)
        {
            return dot(color, half3(0.30, 0.59, 0.11));
        }

        // Rust eats the steel and runs down from it. Stone below the deck gets damp instead.
        half3 Poor(half3 color, float2 cell, bool isStone, float poverty)
        {
            float patch = Blotches(cell / float2(7.0, 5.0) + 40.0);
            float streak = Scatter(float2(floor(cell.x / 2.0), 7.0)) > 0.62 ? 0.16 : 0.0;
            float rot = saturate((patch + streak - 1.05 + 0.75 * poverty) * 6.0);
            half3 rust = Scatter(cell) > 0.6 ? half3(0.56, 0.31, 0.14) : half3(0.41, 0.22, 0.13);
            half3 damp = half3(0.27, 0.30, 0.22);
            half3 stain = isStone ? damp * (0.6 + 0.6 * Shine(color)) : rust * (0.55 + 0.9 * Shine(color));
            color = lerp(color, color * half3(0.72, 0.68, 0.64), poverty);
            return lerp(color, stain, rot * 0.9);
        }

        // Fresh paint first, then golden edges, and in the end the whole frame is gilded.
        half3 Rich(half3 color, float2 place, bool isStone, float riches)
        {
            float shine = Shine(color);
            half3 marble = lerp(half3(0.62, 0.60, 0.66), half3(1.0, 0.98, 0.94), saturate(shine * 1.2));
            half3 gold = shine > 0.52 ? half3(1.0, 0.90, 0.52) : shine > 0.33 ? half3(0.94, 0.71, 0.26) : half3(0.70, 0.45, 0.15);
            if (isStone) return lerp(color, marble, riches * 0.9);
            bool trim = place.y > Rail - 0.035 && place.y < Rail || place.y < RoadBottom && place.y > RoadBottom - 0.025
                || frac(place.y / 0.42) < 0.12 && place.y > 0.2;
            float gilding = trim ? saturate(riches * 2.5 - 0.3) : smoothstep(0.55, 1.0, riches);
            return lerp(lerp(color, color * 1.10 + 0.03, riches), gold, gilding);
        }

        half3 Sprayed(half3 color, float2 cell, float height, float gloom)
        {
            color *= lerp(half3(1.0, 1.0, 1.0), half3(0.80, 0.80, 0.86), gloom);
            if (height > 0.0 || height < Underside - 0.30) return color;
            float tag = floor(cell.x / 34.0);
            float stroke = cell.x - tag * 34.0;
            if (stroke > 24.0 || Scatter(float2(tag, 19.0)) > gloom * 0.9) return color;
            float middle = height > RoadBottom ? -5.0 : -34.0;
            float wave = middle + round(3.0 * sin(stroke * 0.75 + tag * 1.7));
            if (abs(cell.y - wave) > 1.1) return color;
            return Scatter(float2(tag, 23.0)) < 0.5 ? half3(0.66, 0.24, 0.60) : half3(0.18, 0.56, 0.58);
        }

        // Flower boxes hang on the railing, or on the barrier of a bridge without a walkway.
        half4 FlowerBox(float2 place, float2 cell, float joy)
        {
            float foot = _Bridge.w > 0.5 ? 0.03 : -0.03;
            float up = place.y - foot;
            float box = floor(cell.x / 30.0);
            float within = cell.x - box * 30.0;
            if (up < 0.0 || up > 0.11 || within < 3.0 || within > 25.0 || abs(place.x) > _Bridge.z - 0.1) return 0.0;
            if (Scatter(float2(box, 3.0)) > joy * 1.1 || PictureAt(float2(place.x, -0.05)).a < 0.5) return 0.0;
            if (up < 0.04) return half4(up < 0.01 ? half3(0.42, 0.26, 0.17) : half3(0.66, 0.43, 0.27), 1.0);
            float2 clump = floor(cell / 2.0);
            float leaf = Scatter(clump + 9.0);
            if (up > 0.085 && leaf < 0.55) return 0.0;
            if (leaf > 0.5) return half4(Blossom(cell), 1.0);
            return half4(leaf > 0.25 ? half3(0.36, 0.66, 0.28) : half3(0.25, 0.52, 0.24), 1.0);
        }

        bool IsLamp(half3 color, float height)
        {
            return height > 0.2 && color.r > 0.95 && color.g > 0.85 && color.b < 0.65;
        }

        // Broken rails: short pieces of the railing are gone.
        bool IsMissing(float2 place, float2 cell, float poverty)
        {
            return place.y > 0.005 && place.y < Rail + 0.025 && _Bridge.w > 0.5 && Scatter(float2(floor(cell.x / 11.0), 29.0)) < poverty * 0.45
                && PictureAt(float2(place.x, Rail + 0.06)).a < 0.5;
        }

        float TornEdge(float height)
        {
            return _Break.x + 0.2 * max(height, 0.0) + 0.08 * (Scatter(float2(floor(height / 0.03), 43.0)) - 0.5);
        }

        bool IsTorn(float2 place)
        {
            return _Break.z > 0.0 && (abs(abs(place.x) - TornEdge(place.y)) < 0.025 || abs(place.x) < 0.025 && place.y > Underside);
        }

        // Swings the place back to where its piece of the deck was. Both halves hang from the torn edges and dip into the water,
        // and whatever stood over the gap drops straight down.
        bool FindPiece(inout float2 place)
        {
            float fall = _Break.z * _Break.z;
            if (fall <= 0.0 || abs(place.x) > TornEdge(place.y)) return true;
            float side = place.x < 0.0 ? -1.0 : 1.0;
            float tilt = fall * asin(min(0.95, (Underside - _Break.y + 0.16) / _Break.x)) * (side > 0.0 ? 1.0 : 0.86);
            float2 hung = float2(_Break.x - side * place.x, place.y - Underside);
            float2 piece = float2(hung.x * cos(tilt) - hung.y * sin(tilt), hung.x * sin(tilt) + hung.y * cos(tilt));
            float2 before = float2(side * (_Break.x - piece.x), Underside + piece.y);
            if (place.y > _Break.y && piece.x > 0.0 && piece.x < _Break.x && piece.y > 0.0 && before.y < Rail && PictureAt(before).a > 0.5)
            {
                place = before;
                return true;
            }
            if (place.y < Underside) return true;
            place.y += fall * 3.0;
            return _Break.z < 1.0 && place.y > Rail && abs(place.x) < TornEdge(place.y);
        }

        half4 Frag(Varyings input) : SV_Target
        {
            float2 place = Straighten(input.uv);
            float2 now = place;
            if (!FindPiece(place)) discard;
            half4 picture = all(place == now) ? SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_PointClamp, input.uv, 0) : PictureAt(place);
            bool isWhole = _Break.z <= 0.0 || abs(place.x) > _Break.x + 0.1;
            float turn = frac(_Bridge.y - place.x / (TWO_PI * _Bridge.x) + 1.0);
            float2 look = SAMPLE_TEXTURE2D_LOD(_StreetMap, sampler_LinearRepeat, float2(turn, 0.5), 0).rg * 2.0 - 1.0;
            float2 cell = floor(place / Block);

            half4 flowers = look.y > 0.02 && isWhole ? FlowerBox(place, cell, look.y) : 0.0;
            if (flowers.a > 0.0) return flowers * input.tint;
            clip(picture.a - 0.01);
            if (look.x < -0.02 && IsMissing(place, cell, -look.x)) discard;

            half3 color = picture.rgb;
            if (now.y < _Break.y + 0.025 && place.y > now.y) return half4(0.83, 0.96, 0.94, 1.0) * input.tint;
            if (IsTorn(place)) return half4(color * 0.3, picture.a) * input.tint;
            bool isDeck = place.y <= (_Bridge.w > 0.5 ? 0.0 : Barrier) && place.y > RoadBottom;
            // Outlines and soot stay as they are, so damage shows through any look.
            if (Shine(color) < 0.2) return picture * input.tint;
            if (isDeck)
                color = KeptStreet(color, -place.y, turn, _Bridge.x, look, fwidth(place.y));
            else if (IsLamp(color, place.y))
                color = look.y < -0.2 && Scatter(float2(floor(place.x / 0.55 + 0.5), 37.0)) < -look.y ? half3(0.30, 0.31, 0.36) : color;
            else
            {
                bool isStone = place.y < Underside;
                if (look.x > 0.02) color = Rich(color, place, isStone, look.x);
                else if (look.x < -0.02) color = Poor(color, cell, isStone, -look.x);
                if (look.y < -0.02) color = Sprayed(color, cell, place.y, -look.y);
            }
            return half4(color, picture.a) * input.tint;
        }

        // Drawn by the highlight of the selected building, which has its own view of the world.
        float4x4 _ToMask;

        Varyings VertMask(float3 position : POSITION, float2 uv : TEXCOORD0)
        {
            Varyings output;
            float2 place = mul(_ToMask, float4(TransformObjectToWorld(position), 1.0)).xy;
            #if UNITY_UV_STARTS_AT_TOP
            place.y = -place.y;
            #endif
            output.position = float4(place, 0.0, 1.0);
            output.uv = uv;
            output.tint = 1.0;
            return output;
        }

        half4 FragMask(Varyings input) : SV_Target
        {
            return Frag(input).aaaa;
        }
        ENDHLSL

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            ENDHLSL
        }

        Pass
        {
            Name "SelectionMask"
            Tags { "LightMode" = "SelectionMask" }
            ZTest Always
            Blend One One
            BlendOp Max

            HLSLPROGRAM
            #pragma vertex VertMask
            #pragma fragment FragMask
            ENDHLSL
        }
    }
}
