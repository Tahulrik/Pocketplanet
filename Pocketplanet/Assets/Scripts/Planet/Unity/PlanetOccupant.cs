using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace PocketPlanet.Planet
{
    public interface IHoveringBuilding { }

    public class PlanetOccupant : MonoBehaviour, IPlanetOccupant, IShoreOccupant
    {
        // Half as wide as the narrowest building.
        const float SlimWidth = 0.3f;
        // Nearer than the scaffolding of a move, which has the same sorting order.
        const float InFrontDepth = -0.02f;

        [SerializeField] OccupantKind kind;
        [SerializeField] string[] tags = new string[0];

        OccupancyTrack track;
        OccupancyTrack foundation;
        SurfaceRow row;
        bool onMountain;
        bool overlaps;

        public string Id => GetEntityId().ToString();
        public IReadOnlyCollection<string> Tags => tags;

        public OccupantKind Kind
        {
            get => kind;
            set => kind = value;
        }

        public static PlanetOccupant On(GameObject target, OccupantKind kind)
        {
            var occupant = target.GetComponent<PlanetOccupant>();
            if (occupant == null)
                occupant = target.AddComponent<PlanetOccupant>();
            occupant.Kind = kind;
            return occupant;
        }

        public static void ReleaseFrom(GameObject target)
        {
            var occupant = target.GetComponent<PlanetOccupant>();
            if (occupant != null)
                occupant.Release();
        }

        public bool IsReserved => track != null;
        public bool HasHarbor => TryGetComponent<IHarborSite>(out var site) && site.IsHarbor;
        public bool OnMountain => onMountain;
        public SurfaceRow Row => row;
        /// <summary>A visitor that shares its ground with the buildings there.</summary>
        public bool Overlaps => IsReserved && overlaps;
        /// <summary>Narrow enough to stand in front of a building without hiding it. Anything wider stands behind.</summary>
        public bool OverlapsInFront => Overlaps && Placement is { } plot && plot.Range.Length < SlimWidth;

        /// <summary>The ground it has reserved, or null.</summary>
        public PlacementResult? Placement => track != null && track.TryGetRange(this, out var range)
            ? new PlacementResult(PlacementReason.None, row, range, foundation != null, onMountain, overlaps) : null;

        public bool SettleOnNearestValidSpot(Footprint footprint)
        {
            var planet = PlanetHost.Active.Planet;
            var placement = planet.Placement.FindAnywhere(footprint, planet.Frame.ToCoord(transform.position).Arc);
            return placement.HasValue && Settle(placement.Value);
        }

        public bool Settle(PlacementResult placement)
        {
            MoveTo(placement);
            return Reserve(placement);
        }

        public void MoveTo(PlacementResult placement)
        {
            var frame = PlanetHost.Active.Planet.Frame;
            var arc = placement.Range.Center;
            var surface = frame.ToWorld(new PlanetCoord(arc, 0f));
            transform.SetPositionAndRotation(
                new Vector3(surface.x, surface.y, transform.position.z), frame.UprightRotation(arc));
        }

        public bool Reserve(PlacementResult placement)
        {
            if (IsReserved || !placement.IsValid)
                return false;
            var planet = PlanetHost.Active.Planet;
            var rowTrack = TryGetComponent<IHoveringBuilding>(out _) ? planet.Surface.Airspace
                : placement.Overlaps ? planet.Surface.Overlays(placement.Row)
                : placement.OnMountain ? planet.Surface.Slopes(placement.Row) : planet.Surface.Row(placement.Row);
            if (placement.DeepFoundation)
            {
                var underground = planet.Underground.Track(0);
                if (!underground.TryAdd(this, placement.Range))
                    return false;
                foundation = underground;
            }
            if (!rowTrack.TryAdd(this, placement.Range))
            {
                Release();
                return false;
            }
            onMountain = placement.OnMountain;
            overlaps = placement.Overlaps;
            Occupy(rowTrack, placement.Row, placement.Range);
            return true;
        }

        public bool TransferTo(PlanetOccupant next)
        {
            if (Placement is not { } placement || next == null || next.IsReserved)
                return false;
            Release();
            if (next.Reserve(placement))
                return true;
            Reserve(placement);
            return false;
        }

        public void Release()
        {
            track?.Remove(this);
            track = null;
            foundation?.Remove(this);
            foundation = null;
        }

        void Occupy(OccupancyTrack rowTrack, SurfaceRow surfaceRow, ArcRange range)
        {
            track = rowTrack;
            row = surfaceRow;
            if (TryGetComponent<IHoveringBuilding>(out _))
            {
                if (!TryGetComponent<SortingGroup>(out var ship))
                    ship = gameObject.AddComponent<SortingGroup>();
                ship.sortingOrder = 32;
                return;
            }
            if (GetComponent<IStandsAcrossLayers>() != null)
            {
                StandAcrossLayers();
                return;
            }
            if (!onMountain && GetComponent<IShapesItsGround>() == null)
                BuildingFoundation.Ensure(gameObject, range.Length, PlanetHost.Active.Planet.Frame.Radius);
            RowDepthStyle.Apply(gameObject, surfaceRow, DepthKind);
            if (OverlapsInFront)
                transform.position = new Vector3(transform.position.x, transform.position.y, InFrontDepth);
        }

        void StandAcrossLayers()
        {
            if (!TryGetComponent<SortingGroup>(out var group))
                group = gameObject.AddComponent<SortingGroup>();
            group.sortingOrder = RowDepth.AcrossLayers;
            RoadLayer.Attach(gameObject);
        }

        // The orders right behind and in front of buildings are those of trees and scaffolding.
        RowDepthKind DepthKind => Overlaps ? OverlapsInFront ? RowDepthKind.Scaffold : RowDepthKind.Flora
            : kind == OccupantKind.ConstructionSite ? RowDepthKind.Scaffold : RowDepthKind.Building;

        void OnDestroy() => Release();
    }
}
