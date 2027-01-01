Shader "PocketPlanet/Foliage"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float4 _MainTex_TexelSize;
            float _FoliageDryness;
            float _FoliageCharring;

            // The size of one drawn block in the nature sprites.
            static const float BlockPixels = 20.0;
            static const float MostLeavesLost = 0.34;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 tint : COLOR;
            };

            Varyings Vert(float3 position : POSITION, float2 uv : TEXCOORD0, half4 color : COLOR)
            {
                Varyings output;
                output.position = TransformObjectToHClip(UnityFlipSprite(position, unity_SpriteProps.xy));
                output.uv = uv;
                output.tint = color * unity_SpriteColor;
                return output;
            }

            float Hash(float2 cell)
            {
                return frac(sin(dot(cell, float2(12.9898, 78.233))) * 43758.5453);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 source = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                half green = saturate((source.g - max(source.r, source.b)) * 6.0);
                float luck = Hash(floor(input.uv * _MainTex_TexelSize.zw / BlockPixels));
                // Small sprites only: a mountain keeps its slopes.
                bool isLeaf = green > 0.5 && _MainTex_TexelSize.z < 600.0;
                if (isLeaf && luck < MostLeavesLost * _FoliageCharring) discard;

                half3 dry = lerp(half3(0.50, 0.33, 0.13), half3(0.66, 0.46, 0.18), luck) * (0.25 + 1.1 * source.g);
                half3 color = lerp(source.rgb, dry, green * _FoliageDryness);
                color = lerp(color, color * half3(0.38, 0.30, 0.30), max(green, 0.5) * _FoliageCharring);
                return half4(color, source.a) * input.tint;
            }
            ENDHLSL
        }
    }
}
