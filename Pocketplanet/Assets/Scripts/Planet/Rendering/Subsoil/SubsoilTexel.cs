using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>
    /// One texel of the ground below the street, packed for the PlanetSubsoil shader.
    /// Lava and Crystal say how early they show: 0 never, 1 as soon as the mood leaves the middle.
    /// </summary>
    public struct SubsoilTexel
    {
        const int KindsPerBand = 8;
        const int PlainGrain = 128;
        static readonly Color32 Outside = new Color32(0, PlainGrain, 0, 255);

        public float Lava;
        public float Crystal;
        public int Grain;
        public int Band;
        public int Kind;
        public bool IsGround;

        public Color32 Pack() => IsGround
            ? new Color32(ToByte(Lava), (byte)(PlainGrain + Grain), ToByte(Crystal), (byte)(Band * KindsPerBand + Kind))
            : Outside;

        static byte ToByte(float share) => (byte)Mathf.RoundToInt(Mathf.Clamp01(share) * 255f);
    }
}
