#ifndef POCKETPLANET_LAVA
#define POCKETPLANET_LAVA

// From a dull crust at 0 to the white-hot middle at 1, in flat steps.
half3 LavaColor(float heat)
{
    float level = floor(saturate(heat) * 5.0 + 0.5) / 5.0;
    half3 dull = half3(0.50, 0.05, 0.01);
    half3 flowing = half3(0.95, 0.24, 0.0);
    half3 core = half3(1.0, 0.66, 0.08);
    return level < 0.5 ? lerp(dull, flowing, level * 2.0) : lerp(flowing, core, level * 2.0 - 1.0);
}

#endif
