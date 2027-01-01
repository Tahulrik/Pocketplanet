using UnityEngine;

namespace PocketPlanet.Planet
{
    public enum CrustGround { None, Land, Sea }

    /// <summary>
    /// One texel of the planet's face, packed for the PlanetCrust shader.
    /// Lava and Scorch say how early they show: 0 never, 1 as soon as the mood leaves the middle.
    /// </summary>
    public struct CrustTexel
    {
        const byte LandMark = 128;

        public float Lava;
        public float Scorch;
        public float Tone;
        public CrustGround Ground;

        public Color32 Pack() => new Color32(ToByte(Lava), ToByte(Scorch), ToByte(Tone),
            Ground == CrustGround.None ? (byte)0 : Ground == CrustGround.Land ? LandMark : byte.MaxValue);

        static byte ToByte(float share) => (byte)Mathf.RoundToInt(Mathf.Clamp01(share) * 255f);
    }
}
