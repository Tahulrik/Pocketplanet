using System;
using System.Linq;
using Buildings;
using Citizens;
using Citizens.Jobs;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>Whether the city already has what a tip would suggest. What is being built counts as well.</summary>
internal sealed class TipAnswers
{
	readonly TipProgress progress;

	internal TipAnswers(TipProgress progress) => this.progress = progress;

	internal bool IsHandled(TipKind kind, Component subject) => kind switch
	{
		TipKind.Layers => progress.HasSwiped,
		TipKind.Crime => Has<Building_PublicService_PoliceStation>(),
		TipKind.Blockzilla => Has<Building_PublicService_MilitaryBase>(),
		TipKind.Meteor => Stands<Building_PublicService_MissileSilo>(silo => silo.HasLauncher),
		TipKind.Fainting => Has<Building_PublicService_Hospital>(),
		TipKind.Fire => Has<Building_PublicService_FireDepartment>(),
		TipKind.Shop => subject is Building_Normal_Service shop && Stands<Factory>(factory => Supplies(factory, shop)),
		TipKind.Factory => !LabourMarket.StaffNeeded || Workplaces.All().All(place => place.Staff is { AnyoneHired: true } or { IsClosed: true }),
		_ => false
	};

	internal bool HasPlant(UtilityKind service) =>
		Has<UtilityPlant>(plant => plant.Service == service) || Has<CleanPlant>(plant => plant.Service == service);

	// A general store sells nothing in particular, so any factory shows that the player knows about them.
	static bool Supplies(Factory factory, Building_Normal_Service shop) => shop.Products == Goods.None
		|| (factory.Product & shop.Products) != 0 && factory.WouldReach(Reach.ArcOf(shop), Reach.ArcOf(factory));

	static bool Has<T>(Func<T, bool> matches = null) where T : Building => Stands(matches)
		|| Object.FindObjectsByType<Building_ConstructionSite>().Any(site => site.buildingPrefab != null
			&& site.buildingPrefab.TryGetComponent<T>(out var planned) && (matches == null || matches(planned)));

	static bool Stands<T>(Func<T, bool> matches) where T : Building =>
		Object.FindObjectsByType<T>().Any(building => building.Plot != null && (matches == null || matches(building)));
}
