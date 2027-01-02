using System.Collections.Generic;
using Citizens;
using UnityEngine;

namespace Buildings
{
	internal enum StationModule { Garage, Helipad }

	/// <summary>The garages and helipads of one station, each with a vehicle of its own.</summary>
	internal sealed class StationFleet
	{
		internal const int ModuleCost = 3;
		internal const float DriveRange = 8f;

		readonly List<StationModule> modules = new();
		readonly List<StationVehicle> vehicles = new();

		public int Count => modules.Count;
		public IReadOnlyList<StationModule> Modules => modules;
		public IReadOnlyList<StationVehicle> Vehicles => vehicles;
		public bool Has(StationModule module) => modules.Contains(module);

		public bool HasPlaceFor(StationModule module, int level) =>
			modules.Count < LevelRules.At(LevelRules.StationModules, level)
			&& (module != StationModule.Helipad || level >= LevelRules.HelipadLevel)
			&& NumberOf(module) < LevelRules.MostOfOneModule;

		int NumberOf(StationModule module)
		{
			int number = 0;
			foreach (var one in modules)
				if (one == module)
					number++;
			return number;
		}

		public void Add(StationModule module, StationVehicle vehicle)
		{
			modules.Add(module);
			vehicles.Add(vehicle);
		}

		public Vehicle Free(bool flies)
		{
			foreach (var vehicle in vehicles)
				if (vehicle is Vehicle { IsFree: true } free && free.Model.Flies == flies)
					return free;
			return null;
		}

		/// <summary>Takes a vehicle back once its crew is home, or gone.</summary>
		public void Settle(List<GameObject> resting)
		{
			foreach (var vehicle in vehicles)
				if (!vehicle.IsFree && (vehicle.Driver == null || resting.Contains(vehicle.Driver.gameObject)))
					vehicle.TakeBack();
		}

		public void Retire()
		{
			foreach (var vehicle in vehicles)
				if (vehicle != null)
					vehicle.Retire();
			vehicles.Clear();
		}
	}
}
