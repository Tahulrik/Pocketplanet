using System;

namespace PocketPlanet.Planet
{
    [Flags]
    public enum CritterHome
    {
        Meadow = 1,
        Snow = 2,
        Desert = 4,
        Shore = 8,
        Water = 16
    }

    public sealed class CritterKind
    {
        CritterKind(string name, int art, CritterHome home, float speed, float stride)
        {
            Name = name;
            Art = art;
            Home = home;
            Speed = speed;
            Stride = stride;
        }

        public static readonly CritterKind[] All =
        {
            new CritterKind("Rabbit", 0, CritterHome.Meadow, 0.34f, 0.2f) { Most = 8, Hop = 0.06f },
            new CritterKind("Snow hare", 1, CritterHome.Snow, 0.34f, 0.2f) { Most = 4, Hop = 0.06f },
            new CritterKind("Drake", 2, CritterHome.Shore | CritterHome.Water, 0.12f, 0.05f) { Most = 4, Flies = true },
            new CritterKind("Duck family", 3, CritterHome.Shore | CritterHome.Water, 0.1f, 0.05f) { Most = 3, Young = 4, YoungArt = 4 },
            new CritterKind("Bluebird", 5, CritterHome.Meadow, 0.2f, 0.07f) { Most = 5, Hop = 0.025f, Flies = true },
            new CritterKind("Robin", 6, CritterHome.Meadow | CritterHome.Snow, 0.2f, 0.07f) { Most = 5, Hop = 0.025f, Flies = true },
            new CritterKind("Gull", 7, CritterHome.Shore | CritterHome.Water, 0.13f, 0.05f) { Most = 4, Flies = true },
            new CritterKind("Penguin", 8, CritterHome.Snow, 0.1f, 0.05f) { Most = 4, Waddle = 7f },
            new CritterKind("Tortoise", 9, CritterHome.Desert, 0.035f, 0.04f) { Most = 3 }
        };

        public string Name { get; }
        /// <summary>Its row in the picture with all animals.</summary>
        public int Art { get; }
        public CritterHome Home { get; }
        public float Speed { get; }
        public float Stride { get; }
        public float Hop { get; private set; }
        public float Waddle { get; private set; }
        public bool Flies { get; private set; }
        public int Young { get; private set; }
        public int YoungArt { get; private set; }
        public int Most { get; private set; }
    }
}
