namespace PocketPlanet.Planet
{
    public readonly struct RainbowPath
    {
        public RainbowPath(float arc, float speed, float radius, float lifetime)
        {
            Arc = arc;
            Speed = speed;
            Radius = radius;
            Lifetime = lifetime;
        }

        public float Arc { get; }
        public float Speed { get; }
        public float Radius { get; }
        public float Lifetime { get; }
    }
}
