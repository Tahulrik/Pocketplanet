Shader "Hidden/PocketPlanet/SelectionOutline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Mask", 2D) = "black" {}
        _Thickness ("Thickness", Float) = 0.01
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        Pass
        {
            Cull Off ZWrite Off ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Thickness;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings Vert(appdata_full input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.uv = input.texcoord.xy;
                output.color = input.color;
                return output;
            }

            half Edge(float2 uv, float radius)
            {
                float2 d = float2(radius, 0);
                half sides = max(tex2D(_MainTex, uv + d).r, tex2D(_MainTex, uv - d).r);
                half ends = max(tex2D(_MainTex, uv + d.yx).r, tex2D(_MainTex, uv - d.yx).r);
                return max(sides, ends);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                half body = tex2D(_MainTex, uv).r;
                half edge = Edge(uv, _Thickness);
                half glow = Edge(uv, 1.8 * _Thickness);
                half alpha = saturate(max(edge, glow * 0.28) - body);
                return half4(input.color.rgb, alpha * input.color.a);
            }
            ENDHLSL
        }
    }
}
