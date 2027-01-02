Shader "Hidden/PocketPlanet/SelectionMask"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
    }
    SubShader
    {
        Pass
        {
            Cull Off ZWrite Off ZTest Always
            Blend One One
            BlendOp Max
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            float4x4 _ToMask;
            sampler2D _MainTex;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(appdata_base input)
            {
                Varyings output;
                float2 p = mul(_ToMask, mul(unity_ObjectToWorld, input.vertex)).xy;
                #if UNITY_UV_STARTS_AT_TOP
                p.y = -p.y;
                #endif
                output.position = float4(p, 0, 1);
                output.uv = input.texcoord.xy;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                return tex2D(_MainTex, input.uv).aaaa;
            }
            ENDHLSL
        }
    }
}
