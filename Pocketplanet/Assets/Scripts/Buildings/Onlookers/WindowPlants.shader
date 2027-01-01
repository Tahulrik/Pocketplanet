Shader "PocketPlanet/WindowPlants"
{
    Properties
    {
        [PerRendererData] _MainTex ("Facade", 2D) = "white" {}
    }
    SubShader
    {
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

            // The colours every facade paints the plants on its window sills with.
            static const int Count = 4;
            static const half3 Plants[Count] =
            {
                half3(65, 165, 102) / 255, half3(148, 223, 113) / 255, half3(33, 101, 86) / 255, half3(255, 119, 114) / 255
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

            half4 Frag(Varyings input) : SV_Target
            {
                half3 source = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).rgb;
                for (int i = 0; i < Count; i++)
                {
                    half3 gap = source - Plants[i];
                    if (dot(gap, gap) < .002)
                        return half4(source * input.tint.rgb, 1);
                }
                return 0;
            }
            ENDHLSL
        }
    }
}
