using System.Collections.Generic;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    internal sealed class AlienFlight
    {
        const float Speed = 3.5f;
        const float Clearance = 1f;
        const float PickupRadius = .2f;
        readonly AlienShip ship;
        readonly IReadOnlyList<Citizen_Guest> crew;
        readonly PlanetFrame frame;
        readonly SurfaceProfile ground;
        int beams;

        internal float Arc { get; private set; }
        internal bool OverLand => Dry(Arc);
        internal bool Hovering => beams > 0;

        internal AlienFlight(AlienShip ship, IReadOnlyList<Citizen_Guest> crew, float? savedArc)
        {
            this.ship = ship;
            this.crew = crew;
            frame = Reach.Frame;
            ground = PlanetHost.Active.Planet.Surface.Profile;
            FlyTo(savedArc ?? Reach.ArcOf(ship));
        }

        internal void BeginBeam() => beams++;
        internal void EndBeam() => beams--;

        internal bool Overhead(CitizenBehaviour guest) =>
            ArcRange.Distance(Arc, Reach.ArcOf(guest), frame.Circumference) <= PickupRadius;

        internal Vector2 Landing(int index)
        {
            float side = Arc + (index - 1.5f) * .17f;
            float spot = Dry(side) && Reach.Land.SameLand(Arc, side) ? side : Arc;
            return frame.ToWorld(new PlanetCoord(spot, 0));
        }

        bool Dry(float arc) => ground.TerrainAt(arc) == TerrainKind.Land;

        internal void Advance(float seconds)
        {
            if (!Hovering)
                FlyTo(Arc + Step(Speed * seconds));
            foreach (var passenger in ship.PeopleInside)
                if (passenger != null)
                    passenger.transform.SetPositionAndRotation(ship.Centre, ship.transform.rotation);
        }

        // Land exactly over waiting explorers even when a fast frame crosses the pickup point.
        float Step(float distance)
        {
            for (int i = 0; i < crew.Count; i++)
            {
                var guest = crew[i];
                if (guest == null || guest.inBuilding || guest.CurrentAction is not HomeStay { actionPaused: false }
                    || guest.isStunned || guest.Travel.Riding || guest.stats.CurrentStatus is not (Status.Alive or Status.Injured))
                    continue;
                float ahead = ArcRange.Wrap(Reach.ArcOf(guest) - Arc, frame.Circumference);
                if (ahead > 0 && ahead < distance)
                    distance = ahead;
            }
            return distance;
        }

        void FlyTo(float arc)
        {
            Arc = ArcRange.Wrap(arc, frame.Circumference);
            ship.transform.SetPositionAndRotation(frame.ToWorld(new PlanetCoord(Arc, Clearance)), frame.UprightRotation(Arc));
        }
    }
}
