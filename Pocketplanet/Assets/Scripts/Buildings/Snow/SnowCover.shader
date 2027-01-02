Shader "PocketPlanet/SnowCover"
{
    Properties
    {
        [PerRendererData] _MainTex ("Facade", 2D) = "white" {}
        [PerRendererData] _PictureArea ("Part of the texture", Vector) = (0, 0, 1, 1)
        [PerRendererData] _FacadeSize ("Size", Vector) = (1, 1, 0, 0)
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

            static const float Block = 0.01;
            static const half3 Snow = half3(0.96, 0.98, 1.0);
            static const half3 Shade = half3(0.74, 0.83, 0.94);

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

            bool IsWall(float2 place)
            {
                float2 share = place / _FacadeSize.xy;
                if (any(share < 0) || any(share > 1))
                    return false;
                return SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_PointClamp, _PictureArea.xy + share * _PictureArea.zw, 0).a > .5;
            }

            half4 Painted(bool isLowest, half3 tint)
            {
                return half4((isLowest ? Shade : Snow) * tint, 1);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 cell = floor(input.place.xy / Block);
                float wave = sin(cell.x * .43) + .8 * sin(cell.x * .97 + 1.3);

                if (input.place.z > .5)
                {
                    clip(1.5 + step(-.3, wave) - cell.y);
                    return Painted(cell.y < 1, input.tint.rgb);
                }

                // Snow lies from a little above the edge of the roof to a little below it.
                float2 place = (cell + .5) * Block;
                float below = Block * (4 + round(wave));
                float above = Block * (2 + step(.2, sin(cell.x * .19 + .6)));
                bool lies = IsWall(place - float2(0, above)) && !IsWall(place + float2(0, below));
                clip(lies ? 1 : -1);
                return Painted(IsWall(place + float2(0, below - Block)), input.tint.rgb);
            }
            ENDHLSL
        }
    }
}
