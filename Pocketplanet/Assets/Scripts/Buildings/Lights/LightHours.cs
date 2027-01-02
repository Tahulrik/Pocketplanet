namespace Buildings
{
    // When one window is lit, in degrees of the sun's turn since noon.
    internal readonly struct LightHours
    {
        const float FirstOn = 82f;
        const float LastOn = 115f;
        const float FirstOff = 252f;
        const float LastOff = 302f;
        const double DarkAllNight = .25;
        const int FewWindows = 5;

        readonly float on;
        readonly float off;

        LightHours(float on, float off)
        {
            this.on = on;
            this.off = off;
        }

        public bool Include(float hour) => hour >= on && hour < off;

        /// <summary>Every window gets its own hours. In larger buildings a few stay dark all night, but never the first.</summary>
        public static LightHours[] Plan(int windows, int seed)
        {
            var random = new System.Random(seed);
            var plan = new LightHours[windows];
            for (int i = 0; i < windows; i++)
            {
                bool dark = random.NextDouble() < DarkAllNight && i > 0 && windows > FewWindows;
                float on = Between(random, FirstOn, LastOn);
                float off = Between(random, FirstOff, LastOff);
                plan[i] = dark ? default : new LightHours(on, off);
            }
            return plan;
        }

        static float Between(System.Random random, float from, float to) => from + (to - from) * (float)random.NextDouble();
    }
}
