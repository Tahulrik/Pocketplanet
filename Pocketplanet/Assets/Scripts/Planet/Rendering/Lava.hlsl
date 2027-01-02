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

// Opens from the middle of a crack to its sides as the mood drops: a warm glow, a dark split, then lava.
half3 CrackedGround(half3 ground, float earliness, float doom, float distanceFromCore)
{
    float heat = doom + earliness - 1.0;
    float pulse = 0.07 * sin(_Time.y * 1.6 + distanceFromCore * 60.0 + earliness * 9.0);
    ground += half3(0.16, 0.03, 0.0) * saturate((heat + 0.35) * 3.0) * saturate(doom * 3.0);
    ground *= heat > -0.10 && doom > 0.04 ? 0.45 : 1.0;
    return heat > 0.0 ? LavaColor(0.1 + (heat + pulse) * 1.7) : ground;
}

#endif
