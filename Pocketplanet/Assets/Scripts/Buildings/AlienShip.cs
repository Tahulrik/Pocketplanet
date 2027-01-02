using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using Saving;
using UnityEngine;

namespace Buildings
{
    public sealed class AlienShip : Building, ILandmark, ITemporaryBuilding, IGuestHome, IShapesItsGround
    {
        const float VisitSeconds = 240f;
        const float RaidSeconds = 48f;
        const float Hull = 16f;
        static readonly List<AlienShip> ships = new();
        readonly List<Citizen_Guest> crew = new();
        float left = VisitSeconds;
        float hull = Hull;
        bool expected = true;
        AlienRaid raid;
        Transform saucer;
        AlienLights lights;
        float age;

        internal bool Hostile => raid != null;
        internal bool IsThreat => Hostile && Ready && hull > 0 && left > 0 && !CitySaver.IsLoading;
        internal Vector3 Centre => saucer.TransformPoint(Vector3.up * .22f);
        internal Vector3 Lens => saucer.position;
        internal string Report => Hostile
            ? $"UFO raid · {left:0}s\nHull {hull:0} / {Hull:0}\n{raid.Report}"
            : $"Friendly visit · {left:0}s\nMeeting an explorer gives +5 happiness";
        protected override bool CanBurn => false;
        internal override bool TakesDamage => false;
        internal override bool CanMove => false;
        internal override bool CanBeDemolished => false;
        public override bool IsOperational => Ready;

        Building IGuestHome.Building => this;
        InteriorRoom IGuestHome.Room => InteriorRooms[0];
        Citizen_Guest IGuestHome.Guest => crew.Find(person => person != null);
        bool IGuestHome.Stands => this != null && Ready && left > 0;
        bool IGuestHome.LetsIn => Ready && !Hostile;
        float IGuestHome.VisitSeconds => left;
        void IGuestHome.CheckIn(Citizen_Guest guest) => crew.Add(guest);
        void IGuestHome.CheckOut(Citizen_Guest guest) { }

        void OnEnable() => ships.Add(this);
        void OnDisable() => ships.Remove(this);

        internal static AlienShip NearestThreat(Vector3 from)
        {
            AlienShip nearest = null;
            float best = float.PositiveInfinity;
            foreach (var ship in ships)
            {
                if (!ship.IsThreat)
                    continue;
                float distance = (ship.Centre - from).sqrMagnitude;
                if (distance >= best)
                    continue;
                best = distance;
                nearest = ship;
            }
            return nearest;
        }

        void IComesByItself.Appear() => CityAudio.Current?.At(CityCue.Dock, transform.position, .25f, 1f);

        internal void BeginRaid()
        {
            expected = false;
            left = RaidSeconds;
            raid = new AlienRaid(this);
        }

        protected override void Start()
        {
            base.Start();
            saucer = Facade.transform;
            lights = new AlienLights(this, saucer);
        }

        protected override void Update()
        {
            if (!Ready || CitySaver.IsLoading || Hostile && CityInterior.IsOpen)
                return;
            if (expected)
            {
                expected = false;
                GuestArrival.ReceiveOwners(this);
            }
            age += Time.deltaTime;
            left = Mathf.Max(0, left - Time.deltaTime);
            if (left <= 0 && !CityInterior.IsOpen && (Hostile || crew.TrueForAll(person => person == null)))
            {
                Vanish();
                return;
            }
            raid?.Advance(Time.deltaTime);
        }

        void LateUpdate()
        {
            if (!Ready || CitySaver.IsLoading)
                return;
            saucer.localPosition = Vector3.up * (.95f + .035f * Mathf.Sin(age * 2.4f));
            lights.Show(age, raid);
        }

        internal void Repel(float damage)
        {
            if (!IsThreat)
                return;
            hull -= damage;
            Military.Blast.At(Centre, hull > 0 ? .12f : .45f, 4001);
            if (hull > 0)
                return;
            ArrivalNotice.Show(null, "UFO driven off", "The city is safe from this ship");
            Vanish();
        }

        private protected override void SaveUpgrades(SavedValues to)
        {
            to.Set("visitLeft", left);
            to.Set("crewExpected", expected);
            if (!Hostile)
                return;
            to.Set("hull", hull);
            raid.Save(to);
        }

        internal override void Prepare(SavedValues from)
        {
            if (from.Has("hull"))
            {
                BeginRaid();
                hull = from.Number("hull");
                raid.Load(from);
            }
            expected = from.Flag("crewExpected");
            left = from.Number("visitLeft", left);
        }
    }
}
