namespace Buildings
{
    internal enum DamageStage { Intact, Light, Heavy }

    internal static class BuildingDamage
    {
        const float LightBelow = .70f;
        const float HeavyBelow = .35f;

        public static DamageStage StageOf(Damageable target) => StageFor(target.Health, target.MaxHealth);

        public static string NameOf(DamageStage stage) => stage switch
        {
            DamageStage.Heavy => "Wrecked",
            DamageStage.Light => "Damaged",
            _ => "Good condition"
        };

        public static int Unhappiness(Building building) => StageOf(building) switch
        {
            DamageStage.Heavy => 10,
            DamageStage.Light => 5,
            _ => 0
        };

        public static DamageStage StageFor(float health, float maxHealth)
        {
            float left = health / maxHealth;
            if (left < HeavyBelow)
                return DamageStage.Heavy;
            return left < LightBelow ? DamageStage.Light : DamageStage.Intact;
        }
    }
}
