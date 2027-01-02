using System.Collections;
using System.Linq;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Notices the moments in the city that come with a tip.</summary>
[RequireComponent(typeof(FirstTips))]
internal sealed class TipWatch : MonoBehaviour
{
	const int BuildingsForLayers = 2;
	const float SecondsWithoutUtilities = 120f;
	const float SecondsBetweenLooks = 1f;
	// High enough to be seen before a missile or a laser meets it.
	const float MeteorHeight = 15f;
	const float FallSeconds = 1.5f;
	const float FlameSeconds = 5f;
	const float HiringSeconds = 3f;
	const float TakeOffSeconds = .7f;

	FirstTips tips;
	float sinceLook;
	bool missedPlants;

	void Awake() => tips = GetComponent<FirstTips>();

	void OnEnable()
	{
		ObjectSpawner.Released += NoticePlacing;
		BuildRowSwipeInput.Swiped += NoticeSwipe;
		Citizen_Criminal.Arrived += NoticeCriminal;
		BlockZillaBehaviour.BlockZillaSpawned += NoticeMonster;
		MeteorHandler.MeteorFired += NoticeMeteor;
		CitizenStats.Incapacitated += NoticeFainting;
		Building.FireStarted += NoticeFire;
		Building_ConstructionSite.Finished += NoticeFinished;
		SecretIdentity.Appeared += NoticeCostume;
		CriminalHideout.Appeared += NoticeHideout;
		Citizen_Guest.Arrived += NoticeGuest;
	}

	void OnDisable()
	{
		ObjectSpawner.Released -= NoticePlacing;
		BuildRowSwipeInput.Swiped -= NoticeSwipe;
		Citizen_Criminal.Arrived -= NoticeCriminal;
		BlockZillaBehaviour.BlockZillaSpawned -= NoticeMonster;
		MeteorHandler.MeteorFired -= NoticeMeteor;
		CitizenStats.Incapacitated -= NoticeFainting;
		Building.FireStarted -= NoticeFire;
		Building_ConstructionSite.Finished -= NoticeFinished;
		SecretIdentity.Appeared -= NoticeCostume;
		CriminalHideout.Appeared -= NoticeHideout;
		Citizen_Guest.Arrived -= NoticeGuest;
	}

	void Update()
	{
		if (Saving.CitySaver.IsLoading || !tips.IsAwaited(TipKind.Utilities))
			return;
		sinceLook += Time.deltaTime;
		if (sinceLook < SecondsBetweenLooks)
			return;
		LookForPlants(sinceLook);
		sinceLook = 0f;
	}

	bool LacksPlants => !tips.Answers.HasPlant(UtilityKind.Power) || !tips.Answers.HasPlant(UtilityKind.Water);

	void LookForPlants(float seconds)
	{
		var progress = tips.Progress;
		progress.WithoutUtilities = LacksPlants ? progress.WithoutUtilities + seconds : 0f;
		bool isLong = progress.WithoutUtilities >= SecondsWithoutUtilities;
		if (isLong && !missedPlants)
			tips.Notice(new TipMoment(TipKind.Utilities, GameHandler.Instance.Treasury.Bank, () => LacksPlants));
		missedPlants = isLong;
	}

	void NoticeSwipe() => tips.Progress.HasSwiped = true;

	void NoticePlacing(EventCategory type, Vector2 place, GameObject prefab, bool fromPlayer)
	{
		if (type == EventCategory.Building && fromPlayer && tips.IsAwaited(TipKind.Layers))
			StartCoroutine(NoticeSite());
	}

	// The site only stands after everybody has heard of the release.
	IEnumerator NoticeSite()
	{
		yield return null;
		var newest = FindObjectsByType<Building_ConstructionSite>().Where(site => !site.IsUpgrade).OrderBy(site => site.Progress).FirstOrDefault();
		if (newest != null && ++tips.Progress.BuildingsPlaced >= BuildingsForLayers)
			tips.Notice(new TipMoment(TipKind.Layers, newest));
	}

	void NoticeCriminal(Citizen_Criminal criminal) => tips.Notice(new TipMoment(TipKind.Crime, criminal,
		() => criminal.stats.CurrentStatus is not (Status.Arrested or Status.Incapacitated), () => IsOutside(criminal)));

	void NoticeMonster(GameObject monster)
	{
		var blockzilla = monster.GetComponent<BlockZillaBehaviour>();
		tips.Notice(new TipMoment(TipKind.Blockzilla, blockzilla, () => blockzilla.IsThreat, () => !blockzilla.isSpawning));
	}

	void NoticeMeteor(GameObject rock)
	{
		var meteor = rock.GetComponent<MeteorImpact>();
		tips.Notice(new TipMoment(TipKind.Meteor, meteor, () => !meteor.isDestroyed, () => HeightOf(meteor) < MeteorHeight));
	}

	static float HeightOf(Component thing) => PlanetHost.Active.Planet.Frame.ToCoord(thing.transform.position).Height;

	void NoticeFainting(GameObject body)
	{
		if (body.TryGetComponent<CitizenBehaviour>(out var person) && person is not Citizen_Criminal)
			tips.Notice(new TipMoment(TipKind.Fainting, person,
				() => person.stats.CurrentStatus == Status.Incapacitated, () => IsOutside(person), FallSeconds));
	}

	void NoticeCostume(SecretIdentity identity)
	{
		var flyer = identity.Avatar;
		tips.Notice(new TipMoment(identity is VillainIdentity ? TipKind.Villain : TipKind.Hero, flyer,
			() => flyer.gameObject.activeInHierarchy, delay: TakeOffSeconds));
	}

	void NoticeHideout(CriminalHideout site) => tips.Notice(new TipMoment(TipKind.Hideout, site.Place, () => site.Active));

	// The circus and the aliens bring their own home too, and get no tip.
	void NoticeGuest(Citizen_Guest guest)
	{
		if (guest.Profile.TurnsBackTime || !guest.Profile.BringsHome)
			tips.Notice(new TipMoment(guest.Profile.TurnsBackTime ? TipKind.TimeTraveler : TipKind.Guest, guest,
				() => guest.IsStaying, () => IsOutside(guest)));
	}

	static bool IsOutside(CitizenBehaviour person) => !person.inBuilding && person.Travel.Ride == null;

	void NoticeFire(GameObject place)
	{
		var building = place.GetComponent<Building>();
		tips.Notice(new TipMoment(TipKind.Fire, building, () => building.IsOnFire, delay: FlameSeconds));
	}

	void NoticeFinished(Building building)
	{
		if (building is Building_Normal_Service { IsShop: true })
			tips.Notice(new TipMoment(TipKind.Shop, building, () => building.Ready));
		else if (building is Factory)
			tips.Notice(new TipMoment(TipKind.Factory, building, () => building.Ready, delay: HiringSeconds));
	}
}
