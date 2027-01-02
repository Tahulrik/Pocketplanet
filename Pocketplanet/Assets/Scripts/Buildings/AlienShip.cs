using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using Saving;
using UnityEngine;

namespace Buildings
{
    public sealed class AlienShip : Building, ILandmark, IComesByItself, IGuestHome, IHoveringBuilding, IAircraft
    {
        const float RaidSeconds = 48f;
        const float Hull = 16f;
        static readonly List<AlienShip> ships = new();
        readonly List<Citizen_Guest> crew = new();
        float left;
        float hull = Hull;
        bool settled;
        [SerializeField] bool raider;
        AlienRaid raid;
        Transform saucer;
        AlienLights lights;
        float age;
        float? savedArc;

        internal AlienFlight Flight { get; private set; }
        internal bool Hostile => raider;
        internal bool IsThreat => Hostile && Ready && saucer != null && hull > 0 && left > 0 && !CitySaver.IsLoading;
        internal Vector3 Centre => saucer.TransformPoint(Vector3.up * .22f);
        internal Vector3 Lens => saucer.position;
        internal string Report => Hostile
            ? $"UFO raid · {left:0}s\nHull {hull:0} / {Hull:0}\n{raid.Report}"
            : $"Airborne home · {crew.Count} / 4 explorers\nLaser pistols defend the city\nMeeting an explorer gives +5 happiness";
        protected override bool CanBurn => false;
        internal override bool TakesDamage => false;
        internal override bool CanMove => false;
        internal override bool CanBeDemolished => !Hostile;
        public override bool IsOperational => Ready;

        Building IGuestHome.Building => this;
        InteriorRoom IGuestHome.Room => InteriorRooms[0];
        Citizen_Guest IGuestHome.Guest => crew.Find(person => person != null);
        bool IGuestHome.Stands => this != null && Ready && !Hostile;
        bool IGuestHome.LetsIn => Ready && !Hostile;
        void IGuestHome.CheckIn(Citizen_Guest guest)
        {
            crew.Add(guest);
            guest.gameObject.AddComponent<AlienPistol>();
        }

        void IGuestHome.CheckOut(Citizen_Guest guest) => crew.Remove(guest);
        internal bool HasExplorer(string key) => crew.Exists(guest => guest != null && guest.name == key);

        Vector2? IAircraft.InTheAir => Ready && !Hostile && saucer != null && !CitySaver.IsLoading ? Centre : null;
        void IAircraft.Strike() => BringDown();
        void IAircraft.BringDown() => BringDown();

        void BringDown()
        {
            if (Ready && !Hostile && !GodMode.ProtectCity)
                Kill();
        }

        public override void Kill()
        {
            if (Ready && !Hostile)
                Vanish();
        }

        internal void Beam(CitizenBehaviour person, bool down)
        {
            if (this == null || !Ready || Hostile)
                return;
            if (down && person is Citizen_Guest guest)
                person.transform.position = Flight.Landing(crew.IndexOf(guest));
            AlienTransport.Begin(this, person, down);
        }

        void OnEnable()
        {
            if (Hostile && raid == null)
                BeginRaid();
            ships.Add(this);
            AirTraffic.Enter(this);
            OnDestroyed += LeaveShip;
        }

        void OnDisable()
        {
            ships.Remove(this);
            AirTraffic.Leave(this);
            OnDestroyed -= LeaveShip;
        }

        void LeaveShip(GameObject lost)
        {
            if (lost != gameObject || Hostile)
                return;
            Military.Blast.At(Centre, .46f, 4001);
            foreach (var guest in crew)
                if (guest != null)
                    guest.LeaveAtOnce();
            crew.Clear();
            PeopleInside.Clear();
        }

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

        void BeginRaid()
        {
            raider = true;
            left = RaidSeconds;
            raid = new AlienRaid(this);
        }

        protected override void Start()
        {
            base.Start();
            saucer = Facade.transform;
            if (!Hostile)
                Flight = new AlienFlight(this, crew, savedArc);
            lights = new AlienLights(this, saucer);
        }

        protected override void Update()
        {
            if (!Ready || CitySaver.IsLoading || Hostile && CityInterior.IsOpen)
                return;
            age += Time.deltaTime;
            if (!Hostile)
            {
                if (!settled)
                {
                    settled = true;
                    GuestArrival.ReceiveOwners(this);
                }
                return;
            }
            left = Mathf.Max(0, left - Time.deltaTime);
            if (left <= 0)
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
            if (Hostile)
                saucer.localPosition = new Vector3(.16f * Mathf.Sin(age * .48f), 1.25f + .06f * Mathf.Sin(age * 1.7f), 0);
            else if (settled && HouseInterior.Observed != this)
                Flight.Advance(Time.deltaTime);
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
            EventJingles.Play(Jingle.Foiled);
            ArrivalNotice.Show(null, "UFO driven off", "The city is safe from this ship");
            Vanish();
        }

        private protected override void SaveUpgrades(SavedValues to)
        {
            if (!Hostile)
            {
                if (Flight != null)
                    to.Set("flightArc", Flight.Arc);
                return;
            }
            to.Set("visitLeft", left);
            to.Set("hull", hull);
            raid.Save(to);
        }

        internal override void Prepare(SavedValues from)
        {
            if (from.Has("flightArc"))
                savedArc = from.Number("flightArc");
            if (from.Has("hull"))
            {
                BeginRaid();
                hull = from.Number("hull");
                raid.Load(from);
            }
            left = from.Number("visitLeft", left);
        }
    }
}
