using UnityEngine;

namespace Buildings
{
    internal sealed class BuildingRepair : MonoBehaviour
    {
        const float LightSeconds = 5f;
        const float HeavySeconds = 10f;

        Building building;
        IWorkCover scaffold;
        float healthPerSecond;
        float mended;

        public static int PriceOf(Building building) =>
            BuildingDamage.StageOf(building) == DamageStage.Heavy ? 2 : 1;

        public static BuildingRepair Begin(Building building)
        {
            var repair = building.gameObject.AddComponent<BuildingRepair>();
            repair.building = building;
            repair.Plan();
            repair.scaffold = building.RaiseCover(ScaffoldPurpose.Repair);
            return repair;
        }

        void Update()
        {
            if (!building.Ready)
                End(false);
            else if (!building.IsOnFire)
                Mend();
        }

        void Plan()
        {
            float seconds = BuildingDamage.StageOf(building) == DamageStage.Heavy ? HeavySeconds : LightSeconds;
            healthPerSecond = (building.MaxHealth - building.Health) / seconds;
            mended = building.Health;
        }

        void Mend()
        {
            if (building.Health < mended)
                Plan();
            building.Health = Mathf.MoveTowards(building.Health, building.MaxHealth, healthPerSecond * Time.deltaTime);
            mended = building.Health;
            if (building.Health >= building.MaxHealth)
                End(true);
        }

        void End(bool completed)
        {
            scaffold.TakeDown(completed);
            Destroy(this);
            building.EndRepair(completed);
        }
    }
}
