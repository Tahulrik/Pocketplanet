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
            #include "Foliage.hlsl"

            // The size of one drawn block in the tree sprites.
            static const float BlockPixels = 20.0;
            static const float MostLeavesLost = 0.34;

            half4 Frag(Varyings input) : SV_Target
            {
                half4 source = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                float luck = Hash(floor(input.uv * _MainTex_TexelSize.zw / BlockPixels));
                // Small sprites only: a mountain keeps its slopes.
                bool isLeaf = Greenness(source.rgb) > 0.5 && _MainTex_TexelSize.z < 600.0;
                if (isLeaf && luck < MostLeavesLost * _FoliageCharring) discard;
                return half4(Withered(source.rgb, luck), source.a) * input.tint;
            }
            ENDHLSL
        }
    }
}
