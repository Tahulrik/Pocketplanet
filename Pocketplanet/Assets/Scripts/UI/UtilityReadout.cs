using System.Collections.Generic;
using Buildings;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

public sealed class UtilityReadout : MonoBehaviour
{
	readonly List<MeteorImpact> incoming = new();
	PlanetUtilities utilities;
	Text population, power, water, activity;
	PopulationSign populationSign;
	int lastPopulation = -1;
	float nextRefresh;

	void Start()
	{
		utilities = PlanetUtilities.For(PlanetHost.Active);
		population = Label("Population", 0, 83, 68);
		populationSign = new PopulationSign(population);
		power = Label("Power", -151, 3, 43);
		water = Label("Water", 151, 3, 43);
		activity = Label("Activity", 0, -80, 43);
	}

	Text Label(string title, float x, float y, int size)
	{
		var label = OverlayFactory.CreateText(transform, "", size);
		label.name = title;
		label.color = HudFrame.Ink;
		label.rectTransform.anchoredPosition = new Vector2(x, y);
		return label;
	}

	void OnEnable() => MeteorHandler.MeteorFired += Track;

	void OnDisable() => MeteorHandler.MeteorFired -= Track;

	void Track(GameObject meteor)
	{
		if (meteor.TryGetComponent<MeteorImpact>(out var impact))
			incoming.Add(impact);
	}

	void LateUpdate()
	{
		if (Time.unscaledTime < nextRefresh || utilities == null || GameHandler.Instance == null)
			return;
		nextRefresh = Time.unscaledTime + 0.2f;
		var city = GameHandler.Instance.Finances;
		int count = city.Population;
		if (count != lastPopulation)
		{
			lastPopulation = count;
			population.text = count == 1 ? "1 citizen" : $"{count} citizens";
		}
		populationSign.Follow(city);
		bool powered = utilities.Has(UtilityKind.Power);
		bool supplied = utilities.Has(UtilityKind.Water);
		Show(power, powered, "Power on", utilities.OnBackup ? "Backup power" : "No power");
		Show(water, supplied, "Water on", "No water");
		var incident = Incident() ?? (powered && supplied ? null : utilities.LacksStaff ? "Plants need staff" : "Service outage");
		activity.text = incident ?? "City calm";
		activity.color = incident == null ? HudFrame.Mint : HudFrame.Gold;
	}

	string Incident()
	{
		incoming.RemoveAll(impact => impact == null || impact.isDestroyed);
		if (incoming.Count > 0)
			return "Meteor incoming";
		if (PlanetDistricts.Current?.Orbit.Wreckage.Warning is { } danger)
			return danger;
		if (PlanetDistricts.Current?.Orbit.Hazards.Status is { } warning)
			return warning;
		if (AirTraffic.HasPlaneInTrouble)
			return "Plane in trouble";
		foreach (var target in WorldObjects.BuildingsOnFire)
			if (target != null && target.TryGetComponent<Building>(out var building) && building.IsOnFire)
				return "Building on fire";
		foreach (var citizen in WorldObjects.People)
			if (citizen != null && citizen.CurrentAction is RobStoreAction)
				return "Shop robbery";
		return Building_ConstructionSite.ActiveCount > 0 ? "Construction" : null;
	}

	static void Show(Text label, bool supplied, string online, string offline)
	{
		label.text = supplied ? online : offline;
		label.color = supplied ? new Color32(17, 114, 91, 255) : new Color32(169, 50, 37, 255);
	}
}
