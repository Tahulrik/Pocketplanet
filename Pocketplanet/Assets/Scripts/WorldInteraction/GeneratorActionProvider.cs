using System.Collections.Generic;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

sealed class GeneratorActionProvider : IContextActionProvider
{
	public bool Handles(GameObject target) => target.TryGetComponent<Generator>(out _);

	public IEnumerable<ContextAction> ActionsFor(GameObject target)
	{
		var generator = target.GetComponent<Generator>();
		var city = PlanetDistricts.Current;
		if (city == null)
			yield break;
		if (generator.Health < generator.MaxHealth)
			yield return BuriedActions.Repair(generator, Generator.Price);
		yield return BuriedActions.Info(generator, () => Describe(generator, city));
		yield return BuriedActions.Demolish(() => city.Generators.Remove(generator));
	}

	static string Describe(Generator generator, PlanetDistricts city)
	{
		if (!generator.Standing)
			return "Collapsed\nRebuild it for backup power";
		int buildings = BuildingsAround(generator, city);
		return $"Health {Mathf.CeilToInt(generator.Health)} / {generator.MaxHealth:0}\n" +
			$"Fuel {Mathf.CeilToInt(generator.Fuel)} / {Generator.FullTank:0} s\nBuildings in reach {buildings}";
	}

	static int BuildingsAround(Generator generator, PlanetDistricts city)
	{
		int count = 0;
		foreach (var building in Object.FindObjectsByType<Building>())
			if (building.Ready && building is not UtilityPlant && city.Generators.Reaches(generator, city.Planet.Frame.ToCoord(building.transform.position).Arc))
				count++;
		return count;
	}
}
