using UnityEngine;

/// <summary>Where the camera looks: how far it is turned around the planet, its zoom level and its height above the street.</summary>
internal readonly struct CameraView
{
    public readonly Quaternion Turn;
    public readonly float Zoom;
    public readonly float Height;

    public CameraView(Quaternion turn, float zoom, float height)
    {
        Turn = turn;
        Zoom = zoom;
        Height = height;
    }

    public static CameraView Between(CameraView from, CameraView to, float share) =>
        new(Quaternion.Slerp(from.Turn, to.Turn, share), Mathf.Lerp(from.Zoom, to.Zoom, share), Mathf.Lerp(from.Height, to.Height, share));
}
