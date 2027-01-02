using Citizens;
using Citizens.Actions;
using Saving;
using UnityEngine;

namespace Buildings
{
    internal sealed class AlienRaid
    {
        const float Warning = 3f;
        const float BetweenShots = 10f;
        const float Damage = 25f;
        const int Shots = 4;
        readonly AlienShip ship;
        float untilShot = 9f;
        int shots;
        bool aimed;
        Citizen_Civilian person;
        Building building;
        MiniFigure lifted;
        Vector3 impact;
        float glow;

        internal AlienRaid(AlienShip ship) => this.ship = ship;

        internal string Report => GodMode.ProtectCity ? "City protected" : person != null ? "Tractor beam charging"
            : building != null ? "Laser charging" : $"{Shots - shots} attacks left";
        internal bool Tractor => person != null || lifted != null;
        internal bool Firing => glow > 0;
        internal Vector3? Target => Firing ? impact : person != null ? person.transform.position
            : building != null ? building.Facade.bounds.center : null;

        internal void Advance(float seconds)
        {
            if (Firing)
                Afterglow(seconds);
            if (shots == Shots)
                return;
            untilShot -= seconds;
            if (!aimed && untilShot <= Warning)
            {
                aimed = true;
                Aim();
            }
            if (untilShot > 0)
                return;
            if (!GodMode.ProtectCity)
                Fire();
            person = null;
            building = null;
            aimed = false;
            shots++;
            untilShot = BetweenShots;
        }

        void Aim()
        {
            if (GodMode.ProtectCity)
                return;
            if (shots % 2 == 0)
                person = ClosestPedestrian();
            if (person == null)
                building = ClosestBuilding();
            if (Target.HasValue)
                CityAudio.Current?.At(CityCue.Relay, ship.Lens, .22f, 1f);
        }

        Citizen_Civilian ClosestPedestrian()
        {
            float best = float.PositiveInfinity;
            Citizen_Civilian found = null;
            foreach (var citizen in WorldObjects.People)
            {
                if (citizen is not Citizen_Civilian resident || !Exposed(resident))
                    continue;
                float distance = (resident.transform.position - ship.Lens).sqrMagnitude;
                if (distance >= best)
                    continue;
                best = distance;
                found = resident;
            }
            return found;
        }

        Building ClosestBuilding()
        {
            float best = float.PositiveInfinity;
            Building found = null;
            foreach (var place in GameHandler.Instance.GetComponent<WealthGrowth>().Buildings)
            {
                if (!Vulnerable(place))
                    continue;
                float distance = (place.transform.position - ship.Lens).sqrMagnitude;
                if (distance >= best)
                    continue;
                best = distance;
                found = place;
            }
            return found;
        }

        bool AboveHorizon(Transform target) => Vector3.Dot(ship.Lens - target.position, target.up) > 0f;

        bool Exposed(Citizen_Civilian resident) =>
            resident != null && resident.HomeBuilding != null && resident.HomeBuilding.Ready
            && resident.CurrentAction is FreeTime or WaitAction && !resident.inBuilding && !resident.isStunned
            && !resident.IsInvited && !resident.HiddenOnBridge && !resident.Travel.Riding && resident.Travel.Vehicle == null
            && resident.stats.CurrentStatus == Status.Alive && resident.transform.GetChild(0).gameObject.activeInHierarchy
            && AboveHorizon(resident.transform);

        bool Vulnerable(Building place) => place != null && place.Ready && place.TakesDamage
            && place.Health > 0 && !place.IsOnFire && place.Facade != null && AboveHorizon(place.transform);

        void Fire()
        {
            if (Exposed(person))
            {
                impact = person.transform.position;
                lifted = new MiniFigure(ship.transform, person.gameObject, "Tractor beam passenger", 40, null);
                lifted.Root.GetComponent<UnityEngine.Rendering.SortingGroup>().sortAtRoot = true;
                lifted.Root.position = impact;
                lifted.Show(true);
                Rehousing.Abduct(person);
                EventJingles.Play(Jingle.Raid);
                glow = 1f;
                ArrivalNotice.Show(ship, "A resident was abducted", "The UFO took them from the city");
                CityAudio.Current?.At(CityCue.Evacuate, impact, .24f, 1f);
            }
            else if (Vulnerable(building))
            {
                impact = building.Facade.bounds.center;
                building.TakeDamage(Damage);
                Military.Blast.At(impact, .18f, 40);
                glow = .38f;
            }
        }

        void Afterglow(float seconds)
        {
            glow = Mathf.Max(0, glow - seconds);
            if (lifted == null)
                return;
            lifted.Root.position = Vector3.Lerp(ship.Lens, impact, glow * glow);
            lifted.Root.localScale = Vector3.one * Mathf.Sqrt(glow);
            if (!Firing)
            {
                lifted.Remove();
                lifted = null;
            }
        }

        internal void Save(SavedValues to)
        {
            to.Set("shots", shots);
            to.Set("untilShot", untilShot);
        }

        internal void Load(SavedValues from)
        {
            shots = from.Whole("shots");
            untilShot = Mathf.Max(Warning, from.Number("untilShot", untilShot));
        }
    }
}
