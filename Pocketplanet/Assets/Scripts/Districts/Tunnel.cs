using System;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Makes the passage between two bunkers something the player can select.</summary>
internal sealed class Tunnel : MonoBehaviour, IBuried
{
    internal const float Depth = .715f;
    internal const float Height = .206f;
    internal Passage Passage { get; private set; }
    public PlanetCoord Foot => new(Passage.Gap.Center, -Depth - Height / 2);
    public Vector2 Size => new(Mathf.Max(Passage.Gap.Length, Height), Height);
    public int ActionState => Passage.Open ? 1 : 0;
    internal event Action Changed;

    internal static Tunnel For(Passage passage, PlanetFrame frame)
    {
        var tunnel = new GameObject("Tunnel").AddComponent<Tunnel>();
        tunnel.Passage = passage;
        tunnel.transform.position = frame.ToWorld(tunnel.Foot);
        return tunnel;
    }

    internal void Toggle()
    {
        Passage.Open = !Passage.Open;
        Changed?.Invoke();
    }
}
