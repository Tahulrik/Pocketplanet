using System.Collections.Generic;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Brings the passengers of a spaceplane down when they can't fly home with it.</summary>
internal sealed class EscapeCapsule
{
    const float Seconds = 3f;
    const float OrbitScale = 3f;
    const float LandedScale = 1f;
    const int FlightOrder = 161;

    readonly PlanetFrame frame;
    readonly PlanetCoord from;
    readonly PlanetCoord to;
    readonly List<SpaceTrip> passengers;
    readonly int boost;
    readonly SpriteRenderer picture;
    float fallen;

    internal EscapeCapsule(PlanetFrame frame, PlanetCoord from, PlanetCoord to, List<SpaceTrip> passengers, int boost)
    {
        this.frame = frame;
        this.from = from;
        this.to = to;
        this.passengers = passengers;
        this.boost = boost;
        picture = new GameObject("Escape capsule").AddComponent<SpriteRenderer>();
        picture.sprite = SiloParts.Art("EscapeCapsule");
        picture.sortingOrder = FlightOrder;
        Place();
    }

    // Returns false once everyone is back on the street.
    internal bool Fall(float seconds)
    {
        fallen = Mathf.Min(1, fallen + seconds / Seconds);
        Place();
        if (fallen < 1)
            return true;
        foreach (var passenger in passengers)
            passenger.End(boost);
        Remove();
        return false;
    }

    void Place()
    {
        float share = Mathf.SmoothStep(0, 1, fallen);
        var coord = new PlanetCoord(
            ArcRange.Wrap(from.Arc + ArcRange.SignedDelta(from.Arc, to.Arc, frame.Circumference) * share, frame.Circumference),
            Mathf.Lerp(from.Height, to.Height, share));
        picture.transform.SetPositionAndRotation(frame.ToWorld(coord), frame.UprightRotation(coord.Arc));
        picture.transform.localScale = Vector3.one * Mathf.Lerp(OrbitScale, LandedScale, share);
    }

    internal void Remove()
    {
        if (picture != null)
            Object.Destroy(picture.gameObject);
    }
}
