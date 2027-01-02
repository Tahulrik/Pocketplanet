using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Takes a building to another plot. It keeps working where it stands until the new place is ready.</summary>
	internal sealed class BuildingMove : MonoBehaviour, IWorkInProgress
	{
		Building building;
		MoveStand origin;
		MoveStand destination;
		float seconds;
		float worked;

		public float Progress => Mathf.Min(1f, worked / seconds);
		public float SecondsLeft => Mathf.Max(0f, seconds - worked) / WorkTimes.Pace(seconds);
		public PlanetOccupant Plot => destination.Plot;
		public MoveStand Destination => destination;

		/// <summary>The stand must have its plot already.</summary>
		public static BuildingMove Begin(Building building, MoveStand destination, float progress = 0f)
		{
			var move = building.gameObject.AddComponent<BuildingMove>();
			move.building = building;
			move.seconds = MoveRules.SecondsFor(building);
			move.worked = Mathf.Clamp01(progress) * move.seconds;
			move.destination = destination;
			move.origin = MoveStand.Around(building);
			move.origin.Raise(move, building.Plot.Value, move.worked);
			destination.Raise(move, destination.Plot.Placement.Value, move.worked);
			return move;
		}

		void Update()
		{
			if (building.Plot == null)
				End(false);
			else if (!building.IsOnFire && !Saving.CitySaver.IsLoading)
				Work();
		}

		void Work()
		{
			worked += Time.deltaTime * WorkTimes.Pace(seconds);
			if (worked < seconds)
				AudioManager.Active?.ConstructionAt(transform.position);
			// Nothing jumps away from under the eyes of a player who looks inside.
			else if (HouseInterior.Observed != building && building.CanLeaveNow)
				Arrive();
		}

		void Arrive()
		{
			var plot = destination.Plot.Placement.Value;
			destination.Plot.Release();
			End(building.Relocate(plot));
		}

		void End(bool completed)
		{
			origin.TakeDown(completed);
			destination.TakeDown(completed);
			Destroy(this);
			building.EndMove(completed);
		}
	}
}
