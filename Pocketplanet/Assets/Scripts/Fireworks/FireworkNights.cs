using System.Collections.Generic;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Now and then sets off fireworks over the city, where it is night. Some of them go wrong.</summary>
internal sealed class FireworkNights : MonoBehaviour
{
    const float CheckSeconds = 30f;
    const float Chance = .05f;
    const float BadShare = 1f / 3f;

    /// <summary>Tests switch it off, so that nothing happens in the middle of one.</summary>
    internal static bool IsOn { get; set; } = true;

    readonly List<Building> inTheDark = new();
    FireworkShow show;
    float untilCheck = CheckSeconds;
    bool isPlanned;

    static PlanetFrame Frame => PlanetHost.Active.Planet.Frame;

    void Update()
    {
        if (!IsOn || Saving.CitySaver.IsLoading || CityInterior.IsOpen)
            return;
        untilCheck -= Time.deltaTime;
        if (untilCheck > 0f)
            return;
        untilCheck += CheckSeconds;
        isPlanned |= show == null && Random.value < Chance;
        if (!isPlanned || BuildingInTheDark() is not { } building)
            return;
        isPlanned = false;
        Begin(Frame.ToCoord(building.transform.position).Arc, Random.value < BadShare);
    }

    /// <summary>For the events menu: fireworks where the camera looks, whatever the hour.</summary>
    internal void Summon(bool goesWrong) =>
        Begin(Frame.ToCoord(Frame.Center + (Vector2)Camera.main.transform.up).Arc, goesWrong);

    internal bool TryCelebrate()
    {
        if (show != null || PlanetDistricts.IsUnderground)
            return false;
        foreach (var home in Building_Normal_Residence.All)
            if (home != null && home.Ready && home.Inhabitants.Count > 0)
            {
                Begin(Frame.ToCoord(home.transform.position).Arc, false);
                return true;
            }
        return false;
    }

    void Begin(float arc, bool goesWrong)
    {
        if (show != null)
            Destroy(show.gameObject);
        show = FireworkShow.Begin(Frame, arc, goesWrong);
        EventJingles.Play(goesWrong ? Jingle.BadFireworks : Jingle.Festival);
    }

    Building BuildingInTheDark()
    {
        inTheDark.Clear();
        var daylight = Daylight.For(PlanetHost.Active);
        foreach (var building in FindObjectsByType<Building>())
            if (!daylight.IsDay(building.transform.position))
                inTheDark.Add(building);
        return inTheDark.Count == 0 ? null : inTheDark[Random.Range(0, inTheDark.Count)];
    }
}
