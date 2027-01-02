using PocketPlanet.Planet;
using UnityEngine;

/// <summary>A helicopter or jet that was shot out of the sky: how it falls, and how long its station waits for a new one.</summary>
internal sealed class SmallCrash
{
    const float ReplacementSeconds = 60f;

    CrashDive dive;
    SmokeTrail smoke;
    float replacedAt;
    bool isLost;

    internal bool IsFalling => dive != null;
    internal bool IsLost => isLost;
    internal PlanetCoord Coord => dive.Coord;

    internal void Begin(PlanetFrame frame, Vector2 place, float glide)
    {
        dive = new CrashDive(frame, place, glide);
        smoke = SmokeTrail.Create(null, frame);
        isLost = true;
        AudioManager.Active?.At(Cue.Impact, place, .3f);
    }

    /// <summary>Moves the picture on its way down. True once it has hit the ground.</summary>
    internal bool Fall(Transform picture, PlanetFrame frame, float seconds)
    {
        dive.Tick(seconds);
        picture.SetPositionAndRotation(dive.Place, frame.UprightRotation(dive.Coord.Arc) * Quaternion.Euler(0f, 0f, dive.Tilt));
        smoke.Emit(dive.Place, burns: true);
        if (!dive.HasLanded)
            return false;
        CrashSite.Burn(dive.Place);
        Object.Destroy(smoke.gameObject, 2f);
        dive = null;
        replacedAt = Time.time + ReplacementSeconds;
        return true;
    }

    /// <summary>True once, when the new one is there.</summary>
    internal bool IsReplacedNow()
    {
        if (!isLost || IsFalling || Time.time < replacedAt)
            return false;
        isLost = false;
        return true;
    }
}
