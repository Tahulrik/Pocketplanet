using System;
using UnityEngine;

namespace Buildings
{
    // Reports true when the work is done, false when the building was lost first.
    internal sealed class UpgradeWork : MonoBehaviour, IWorkInProgress
    {
        Building building;
        IWorkCover scaffold;
        Action<bool> ended;
        float seconds;
        float worked;

        public float Progress => Mathf.Min(1, worked / seconds);
        public float SecondsLeft => Mathf.Max(0, seconds - worked) / WorkTimes.Pace(seconds);

        /// <summary>Goes on from where the work was when the city was saved.</summary>
        public void Resume(float progress)
        {
            worked = Mathf.Clamp01(progress) * seconds;
            scaffold.CatchUp(worked);
        }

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
            worked += Time.deltaTime * WorkTimes.Pace(seconds);
            if (worked < seconds)
                AudioManager.Active?.ConstructionAt(transform.position);
            // The open interior shows the old rooms, so the result waits until the player steps out.
            if (Progress < 1)
                return;
            if (HouseInterior.Observed != building)
                End(true);
            else if (GodMode.Enabled)
                HouseInterior.FinishUpgrade(building);
        }

        void End(bool completed)
        {
            scaffold.TakeDown(completed);
            Destroy(this);
            if (completed)
            {
                if (building is Building_Normal_Residence home && home.Planned && HomeCatalog.LevelOf(home.Planned) <= HomeCatalog.LevelOf(home))
                    AudioManager.Active?.At(Cue.Build, transform.position, .42f);
                else
                    CityAudio.Current?.At(CityCue.Celebrate, transform.position, .24f, 1.8f);
            }
            ended(completed);
        }
    }
}
