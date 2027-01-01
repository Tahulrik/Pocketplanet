Shader "PocketPlanet/WindowGlass"
{
    Properties
    {
        [PerRendererData] _MainTex ("Facade", 2D) = "white" {}
    }
    SubShader
    {
        // A later queue would draw the glass over everything in the building's layer, such as planes and buildings in front of it.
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
            SAMPLER(sampler_MainTex);

            // The colours every facade paints its glass with. The last two are the airport's.
            static const int Lights = 5;
            static const int Glasses = 7;
            static const half3 Lit[Glasses] =
            {
                half3(255, 229, 149) / 255, half3(255, 190, 74) / 255, half3(255, 246, 216) / 255,
                half3(237, 146, 82) / 255, half3(186, 102, 68) / 255,
                half3(255, 190, 74) / 255, half3(255, 229, 149) / 255
            };
            static const half3 Dark[Glasses] =
            {
                half3(171, 230, 223) / 255, half3(119, 201, 214) / 255, half3(202, 246, 238) / 255,
                half3(66, 119, 152) / 255, half3(54, 87, 119) / 255,
                half3(96, 170, 200) / 255, half3(170, 222, 232) / 255
            };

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

            // Closer than the glass is to its frame, and wide enough for texture compression.
            bool Same(half3 a, half3 b)
            {
                half3 gap = a - b;
                return dot(gap, gap) < .002;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half3 source = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).rgb;
                bool on = input.tint.a > .5;
                int count = on ? Glasses : Lights;
                for (int i = 0; i < count; i++)
                    if (Same(source, on ? Dark[i] : Lit[i]))
                        return half4((on ? Lit[i] : Dark[i]) * input.tint.rgb, 1);
                return 0;
            }
            ENDHLSL
        }
    }
}
