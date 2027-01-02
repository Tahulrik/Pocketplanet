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
		TipKind.Hero => subject is Citizen_Blockman { Identity: { Known: true } },
		TipKind.Villain => HeroIdentity.Count > 0,
		TipKind.Hideout => subject is Building den && Stands<Building_PublicService_PoliceStation>(station => station.CoversRaids(den)),
		TipKind.Guest => Resort.ActiveResorts.Any(resort => resort.Suites.All.Any(suite => suite.IsReady)),
		_ => false
	};

	internal bool HasPlant(UtilityKind service) =>
		Has<UtilityPlant>(plant => plant.Service == service) || Has<CleanPlant>(plant => plant.Service == service);

	static bool Supplies(Factory factory, Building_Normal_Service shop) =>
		factory.HasGoodsFor(shop) && factory.WouldReach(Reach.ArcOf(shop), Reach.ArcOf(factory));

	static bool Has<T>(Func<T, bool> matches = null) where T : Building => Stands(matches)
		|| Object.FindObjectsByType<Building_ConstructionSite>().Any(site => site.buildingPrefab != null
			&& site.buildingPrefab.TryGetComponent<T>(out var planned) && (matches == null || matches(planned)));

	static bool Stands<T>(Func<T, bool> matches) where T : Building =>
		Object.FindObjectsByType<T>().Any(building => building.Plot != null && (matches == null || matches(building)));
}
