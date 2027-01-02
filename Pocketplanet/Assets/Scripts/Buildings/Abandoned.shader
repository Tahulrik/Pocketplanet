Shader "PocketPlanet/Abandoned"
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
				output.tint = color * unity_SpriteColor;
				return output;
			}

			half4 Frag(Varyings input) : SV_Target
			{
				half4 source = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
				half grey = dot(source.rgb, half3(.24, .62, .14));
				#ifdef UNITY_COLORSPACE_GAMMA
					grey = grey * .70 + .05;
				#else
					grey = grey * .50 + .008;
				#endif
				return half4(grey.xxx, source.a) * input.tint;
			}
			ENDHLSL
		}
	}
}
