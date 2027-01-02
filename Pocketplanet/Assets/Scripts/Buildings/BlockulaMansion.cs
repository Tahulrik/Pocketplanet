using Citizens;
using Military;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;

namespace Buildings
{
    public sealed class BlockulaMansion : Building, ILandmark
    {
        const float Patrol = 4;
        Transform count;
        Daylight clock;
        float heading = 1;
        float nextEncounter;
        float arc;

        internal string Report => (count && count.gameObject.activeSelf ? "Blockula is out" : "Blockula is resting")
            + "\nPatrols at night · Frightens passersby\nStops criminals, zombies and raiders";

        protected override void Start()
        {
            base.Start();
            clock = Daylight.For(PlanetHost.Active);
            count = new GameObject("Count Blockula").transform;
            count.SetParent(transform, false);
            var order = count.gameObject.AddComponent<SortingGroup>();
            order.sortAtRoot = true;
            order.sortingOrder = 4002;
            count.gameObject.AddComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Night/Blockula");
            count.gameObject.SetActive(false);
        }

        protected override void Update()
        {
            if (!Ready || IsOnFire || Move != null || Saving.CitySaver.IsLoading || clock.IsDay(transform.position))
            {
                count.gameObject.SetActive(false);
                return;
            }
            if (!count.gameObject.activeSelf)
            {
                arc = Reach.ArcOf(this);
                count.gameObject.SetActive(true);
            }
            PatrolStreet();
            if (count.gameObject.activeSelf && Time.time >= nextEncounter)
            {
                nextEncounter = Time.time + 1;
                Fright.Scare(count.position, false);
                Defend();
            }
        }

        void PatrolStreet()
        {
            var frame = Reach.Frame;
            float next = ArcRange.Wrap(arc + heading * Time.deltaTime * .65f, frame.Circumference);
            if (ArcRange.Distance(next, Reach.ArcOf(this), frame.Circumference) > Patrol || Reach.Land.IsSea(next)
                || clock.IsDay(frame.ToWorld(new PlanetCoord(next, 0))))
                heading *= -1;
            else
                arc = next;
            var point = frame.ToWorld(new PlanetCoord(arc, .11f + .025f * Mathf.Sin(Time.time * 4)));
            if (clock.IsDay(point))
            {
                count.gameObject.SetActive(false);
                return;
            }
            count.SetPositionAndRotation(point, frame.UprightRotation(arc));
            count.localScale = new Vector3(-heading, 1, 1);
        }

        void Defend()
        {
            if (ZombieSickness.Nearest(count.position, 1f) is { } zombie)
            {
                zombie.Sickness.KnockOut();
                return;
            }
            foreach (var actor in WorldObjects.People)
                if (actor is Citizen_Criminal { committedCrime: true, inBuilding: false, Protected: false } criminal
                    && !criminal.Travel.Riding && criminal.stats.CurrentStatus != Status.Arrested
                    && (criminal.transform.position - count.position).sqrMagnitude < 1)
                {
                    ComicPunch.Show(criminal.transform.position, criminal.transform.up);
                    Destroy(criminal.gameObject);
                    return;
                }
            if (AlienShip.NearestThreat(count.position) is { } ship && (ship.Centre - count.position).sqrMagnitude < 6.25f)
                ship.Repel(2);
            else
                foreach (var monster in Threats.Loose)
                    if (Threats.IsInSight(monster) && (monster.transform.position - count.position).sqrMagnitude < 2.25f)
                    {
                        ComicPunch.Show(monster.transform.position, monster.transform.up);
                        ArmyRules.Hurt(monster, 2);
                        return;
                    }
        }
    }
}
