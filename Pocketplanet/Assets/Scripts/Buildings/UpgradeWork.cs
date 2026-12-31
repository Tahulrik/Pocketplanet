using System;
using UnityEngine;

namespace Buildings
{
    // Reports true when the work is done, false when the building was lost first.
    internal sealed class UpgradeWork : MonoBehaviour
    {
        const float SecondsPerPoint = 6f;

        Building building;
        IWorkCover scaffold;
        Action<bool> ended;
        float seconds;
        float worked;

        public float Progress => Mathf.Min(1, worked / seconds);

        /// <summary>Goes on from where the work was when the city was saved.</summary>
        public void Resume(float progress)
        {
            worked = Mathf.Clamp01(progress) * seconds;
            scaffold.CatchUp(worked);
        }

        public static float SecondsFor(int points) => points * SecondsPerPoint;

        public static UpgradeWork Begin(Building building, float seconds, Action<bool> ended)
        {
            var work = building.gameObject.AddComponent<UpgradeWork>();
            work.building = building;
            work.seconds = seconds;
            work.ended = ended;
            work.scaffold = building.RaiseCover(ScaffoldPurpose.Upgrade);
            return work;
        }

        void Update()
        {
            if (!building.Ready)
                End(false);
            else if (!building.IsOnFire)
                Work();
        }

        void Work()
        {
            worked += Time.deltaTime;
            // The open interior shows the old rooms, so the result waits until the player steps out.
            if (Progress >= 1 && HouseInterior.Observed != building)
                End(true);
        }

        void End(bool completed)
        {
            scaffold.TakeDown(completed);
            Destroy(this);
            ended(completed);
        }
    }
}
