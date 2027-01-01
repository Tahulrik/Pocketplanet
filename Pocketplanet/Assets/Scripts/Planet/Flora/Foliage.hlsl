#ifndef POCKETPLANET_FOLIAGE
#define POCKETPLANET_FOLIAGE

// Needs Core2D.hlsl. The globals are set by Foliage.cs.
TEXTURE2D(_MainTex);
SAMPLER(sampler_MainTex);
float _FoliageDryness;
float _FoliageCharring;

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

// Not from _MainTex_TexelSize: with that, Unity takes the shader for one it cannot batch, and then still batches
// sprites with different pictures together, so a mountain is drawn as a tree.
float2 PictureSize()
{
    float2 size;
    _MainTex.GetDimensions(size.x, size.y);
    return size;
}

float Hash(float2 cell)
{
    return frac(sin(dot(cell, float2(12.9898, 78.233))) * 43758.5453);
}

half Greenness(half3 color)
{
    return saturate((color.g - max(color.r, color.b)) * 6.0);
}

// Green turns brown, then everything chars. Luck is a fixed random number of the drawn block.
half3 Withered(half3 color, float luck)
{
    half green = Greenness(color);
    half3 dry = lerp(half3(0.50, 0.33, 0.13), half3(0.66, 0.46, 0.18), luck) * (0.25 + 1.1 * color.g);
    color = lerp(color, dry, green * _FoliageDryness);
    return lerp(color, color * half3(0.38, 0.30, 0.30), max(green, 0.5) * _FoliageCharring);
}

#endif
