using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Irregular plates that cover a surface, as the cells around scattered points.</summary>
    internal sealed class CrustPlates
    {
        internal readonly struct Spot
        {
            internal Spot(float seam, uint plate, uint neighbour)
            {
                Seam = seam;
                PlateShare = Share(plate);
                SeamShare = Share(plate ^ neighbour);
            }

            /// <summary>Distance to the nearest seam, in plates: 0 on it.</summary>
            internal float Seam { get; }

            /// <summary>A fixed random number of the plate, from 0 to 1.</summary>
            internal float PlateShare { get; }

            /// <summary>A fixed random number of the nearest seam, the same from both sides.</summary>
            internal float SeamShare { get; }
        }

        readonly uint seed;
        readonly float plateSize;

        internal CrustPlates(int seed, float plateSize)
        {
            this.seed = unchecked((uint)seed * 0x9E3779B1u);
            this.plateSize = plateSize;
        }

        internal Spot At(Vector2 position)
        {
            position /= plateSize;
            int column = Mathf.FloorToInt(position.x), row = Mathf.FloorToInt(position.y);
            float nearest = float.MaxValue, second = float.MaxValue;
            uint plate = 0, neighbour = 0;
            for (int y = row - 1; y <= row + 1; y++)
                for (int x = column - 1; x <= column + 1; x++)
                {
                    uint id = Hash(x, y);
                    float dx = x + Share(id) - position.x;
                    float dy = y + Share(id * 0x2C1B3C6Du) - position.y;
                    float distance = dx * dx + dy * dy;
                    if (distance < nearest)
                    {
                        second = nearest;
                        neighbour = plate;
                        nearest = distance;
                        plate = id;
                    }
                    else if (distance < second)
                    {
                        second = distance;
                        neighbour = id;
                    }
                }
            return new Spot(Mathf.Sqrt(second) - Mathf.Sqrt(nearest), plate, neighbour);
        }

        uint Hash(int x, int y)
        {
            unchecked
            {
                uint h = (seed ^ (uint)x) * 0x85EBCA6Bu;
                h = (h ^ (h >> 13) ^ (uint)y) * 0xC2B2AE35u;
                return h ^ (h >> 16);
            }
        }

        static float Share(uint id)
        {
            unchecked
            {
                id = (id ^ (id >> 15)) * 0x2C1B3C6Du;
                return ((id ^ (id >> 12)) & 0xFFFFFF) / 16777215f;
            }
        }
    }
}
