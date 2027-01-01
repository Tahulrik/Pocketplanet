Shader "PocketPlanet/Volcano"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        [NoScaleOffset] _LavaMap ("Lava for each block", 2D) = "black" {}
        _Eruption ("Eruption", Range(0, 1)) = 0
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
            #include "../Flora/Foliage.hlsl"
            #include "../Rendering/Lava.hlsl"

            TEXTURE2D(_LavaMap);
            float4 _LavaMap_TexelSize;
            float _Eruption;

            // The crater opens first, then lava runs down block by block while the rock darkens.
            half4 Frag(Varyings input) : SV_Target
            {
                half4 source = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                float2 block = floor(input.uv * _LavaMap_TexelSize.zw);
                half4 map = SAMPLE_TEXTURE2D_LOD(_LavaMap, sampler_PointClamp, input.uv, 0);
                if (map.g > 0.0 && _Eruption + map.g > 1.0) discard;

                float luck = Hash(block);
                half3 rock = Withered(source.rgb, luck) * lerp(half3(1.0, 1.0, 1.0), half3(0.55, 0.45, 0.46), saturate(_Eruption * 2.0));
                float heat = map.r > 0.0 ? _Eruption + map.r - 1.0 : -1.0;
                if (heat <= 0.0) return half4(rock * (heat > -0.1 ? 0.6 : 1.0), source.a) * input.tint;
                float flow = 0.22 * sin(_Time.y * 1.8 + block.y * 0.9 + luck * 3.0);
                return half4(LavaColor(0.42 + heat * 0.6 + flow), source.a) * input.tint;
            }
            ENDHLSL
        }
    }
}
