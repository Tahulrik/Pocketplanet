#ifndef POCKETPLANET_STREET
#define POCKETPLANET_STREET

// The street along the rim, for the planet and for bridges. Depth is measured down from the rim and turn is the share of a full circle.

float Scatter(float2 cell)
{
    return frac(sin(dot(cell, float2(12.9898, 78.233))) * 43758.5453);
}

half3 Street(float depth, float turn, float radius, float pixelWidth)
{
    float dash = frac(turn * round(TWO_PI * radius / 0.22));
    half3 paving = dash < 0.07 ? half3(0.60, 0.62, 0.67) : half3(0.95, 0.88, 0.72);
    half3 curb = half3(0.59, 0.60, 0.65);
    half3 asphalt = half3(0.25, 0.31, 0.42);
    float stripe = 1.0 - smoothstep(0.005, 0.008 + pixelWidth, abs(depth - 0.18));
    float marking = stripe * step(dash, 0.51) * saturate(0.019 / pixelWidth);
    asphalt = lerp(asphalt, half3(1.0, 0.85, 0.49), marking);
    if (depth < 0.062) return paving;
    if (depth < 0.087) return curb;
    if (depth < 0.264) return asphalt;
    if (depth < 0.279) return paving;
    return curb;
}

bool IsRoadway(float depth)
{
    return depth >= 0.087 && depth < 0.264;
}

// A poor street loses slabs and lane markings and gets potholes, weeds and litter.
half3 PoorStreet(half3 street, float depth, float2 cell, float poverty)
{
    float2 clump = floor(cell / float2(3.0, 2.0));
    float chance = Scatter(clump + 17.0);
    bool walk = !IsRoadway(depth);
    half3 worn = street * (walk ? half3(0.66, 0.62, 0.56) : half3(0.92, 0.84, 0.74));
    street = lerp(street, worn, poverty);
    if (!walk)
    {
        if (street.r > 0.5 && chance < 0.8 * poverty) street = half3(0.28, 0.30, 0.36);
        if (chance > 1.0 - 0.06 * poverty) return half3(0.13, 0.12, 0.14);
        if (Scatter(clump - float2(0.0, 1.0) + 17.0) > 1.0 - 0.06 * poverty) return half3(0.42, 0.40, 0.38);
        return street;
    }
    if (chance > 1.0 - 0.14 * poverty) return half3(0.34, 0.29, 0.24);
    float litter = Scatter(cell + 5.0);
    if (litter > 1.0 - 0.02 * poverty) return half3(0.86, 0.84, 0.76);
    if (litter < 0.06 * poverty) return half3(0.34, 0.44, 0.20);
    return street;
}

// A rich street has polished slabs in two colours, a gilded curb and lines along both sides.
half3 RichStreet(half3 street, float depth, float turn, float radius, float riches, float pixelWidth)
{
    float slab = floor(turn * round(TWO_PI * radius / 0.11));
    bool walk = depth < 0.062 || depth >= 0.264 && depth < 0.279;
    half3 fine;
    if (walk) fine = frac(slab * 0.5) < 0.25 ? half3(1.0, 0.97, 0.90) : half3(0.84, 0.62, 0.58);
    else if (depth < 0.087 || depth >= 0.279) fine = half3(0.95, 0.73, 0.28);
    else
    {
        float side = min(abs(depth - 0.098), abs(depth - 0.253));
        fine = lerp(half3(0.96, 0.95, 0.92), street * half3(0.80, 0.84, 0.98), smoothstep(0.003, 0.004 + pixelWidth, side));
    }
    return lerp(street, fine, saturate(riches * 1.3));
}

half3 Blossom(float2 cell)
{
    float kind = Scatter(floor(cell / 2.0) + 31.0);
    return kind < 0.34 ? half3(0.98, 0.45, 0.62) : kind < 0.67 ? half3(1.0, 0.84, 0.30) : half3(0.98, 0.96, 0.94);
}

// Happy people plant flower beds along the near side of the road and leave chalk drawings on the pavement.
half3 HappyStreet(half3 street, float depth, float2 cell, float joy)
{
    float bed = floor(cell.x / 14.0);
    float within = cell.x - bed * 14.0;
    if (depth >= 0.252 && within > 0.5 && within < 12.5 && Scatter(float2(bed, 3.0)) < joy * 1.1)
    {
        if (depth >= 0.288) return half3(0.50, 0.33, 0.22);
        if (Scatter(floor(cell / 2.0) + 9.0) > 0.52) return Blossom(cell);
        return Scatter(cell + 2.0) > 0.5 ? half3(0.36, 0.66, 0.28) : half3(0.25, 0.52, 0.24);
    }
    float drawing = floor(cell.x / 22.0);
    float2 place = float2(cell.x - drawing * 22.0 - 8.0, cell.y - 2.0);
    if (depth < 0.062 && Scatter(float2(drawing, 21.0)) < joy * 0.6)
    {
        float2 from = abs(place - float2(0.5, 0.5));
        bool petals = from.x + from.y > 0.9 && from.x + from.y < 2.1;
        if (petals) return Blossom(float2(drawing * 2.0, 5.0));
        if (from.x + from.y <= 0.9) return half3(1.0, 0.80, 0.25);
    }
    return street;
}

// Unhappy people spray the pavement, nobody mends the cracks, and dead weeds stand along the road.
half3 GloomyStreet(half3 street, float depth, float2 cell, float gloom)
{
    street *= lerp(half3(1.0, 1.0, 1.0), half3(0.80, 0.80, 0.86), gloom);
    float stretch = floor(cell.x / 24.0);
    if (IsRoadway(depth))
    {
        float crack = 12.0 + 7.0 * (Scatter(float2(stretch, 11.0)) - 0.5) + round(2.5 * sin(cell.y * 0.9 + stretch * 2.0));
        float across = cell.x - stretch * 24.0;
        if (Scatter(float2(stretch, 13.0)) < gloom * 0.9 && abs(across - crack) < 0.6) return half3(0.09, 0.09, 0.13);
        return street;
    }
    if (depth >= 0.264 && Scatter(float2(cell.x, 7.0)) < gloom * 0.4) return half3(0.42, 0.34, 0.18);
    float tag = floor(cell.x / 18.0);
    float stroke = cell.x - tag * 18.0;
    if (depth < 0.062 && stroke < 13.0 && Scatter(float2(tag, 19.0)) < gloom * 0.8)
    {
        float wave = floor(2.0 + 1.9 * sin(stroke * 1.15 + tag));
        if (abs(cell.y - wave) < 0.6) return Scatter(float2(tag, 23.0)) < 0.5 ? half3(0.56, 0.20, 0.52) : half3(0.16, 0.44, 0.46);
    }
    return street;
}

// Look is wealth and happiness, each from -1 to 1.
half3 KeptStreet(half3 street, float depth, float turn, float radius, float2 look, float pixelWidth)
{
    float2 cell = floor(float2(turn * round(TWO_PI * radius / 0.016), depth / 0.012));
    if (look.x > 0.02) street = RichStreet(street, depth, turn, radius, look.x, pixelWidth);
    else if (look.x < -0.02) street = PoorStreet(street, depth, cell, -look.x);
    if (look.y > 0.02) return HappyStreet(street, depth, cell, look.y);
    return look.y < -0.02 ? GloomyStreet(street, depth, cell, -look.y) : street;
}

#endif
