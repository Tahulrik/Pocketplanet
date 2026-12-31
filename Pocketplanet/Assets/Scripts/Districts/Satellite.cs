using PocketPlanet.Planet;
using UnityEngine;

internal sealed class Satellite : IMeteorTarget
{
    internal const float Speed = .55f;
    const float UnfoldSeconds = .6f;
    const float FoldedScale = .34f;
    const float FullScale = 1.25f;

    readonly PlanetFrame frame;
    readonly Transform body;
    readonly float altitude;
    float arc;
    float unfolded;

    public Vector2 Position => body.position;

    internal Satellite(PlanetFrame frame, PlanetCoord release)
    {
        this.frame = frame;
        arc = release.Arc;
        altitude = release.Height;
        var obj = new GameObject("Communications satellite");
        body = obj.transform;
        var renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sprite = DistrictArt.Tile(11);
        renderer.sortingOrder = 161;
        Move(0);
        obj.AddComponent<AirborneAgent>().SetTags("Satellite");
    }

    internal void Move(float delta)
    {
        unfolded = Mathf.Min(1, unfolded + delta / UnfoldSeconds);
        arc = ArcRange.Wrap(arc + delta * Speed, frame.Circumference);
        body.SetPositionAndRotation(frame.ToWorld(new PlanetCoord(arc, altitude)), frame.UprightRotation(arc));
        body.localScale = Vector3.one * Mathf.Lerp(FoldedScale, FullScale, unfolded);
    }

    public void Remove()
    {
        if (body == null)
            return;
        body.gameObject.SetActive(false);
        Object.Destroy(body.gameObject);
    }
}
