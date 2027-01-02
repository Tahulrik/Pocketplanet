using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

sealed class SelectionNameplate
{
	const float TitleHeight = 42f;
	const float NeedsSeconds = .5f;
	const float TagHeight = 34f;
	static readonly BuildingNeed[] none = { };

	readonly RectTransform panel;
	readonly Text label;
	readonly NeedRow needs;
	readonly RectTransform guestTag;
	Building building;
	float needsAge;

	public float Width => panel.sizeDelta.x;
	public float Height => panel.sizeDelta.y;

	public SelectionNameplate(Transform parent)
	{
		var background = OverlayFactory.CreateImage(parent, "Name", null, Vector2.zero, Color.white);
		HudFrame.Apply(background, HudFrame.Dark, 3f);
		background.raycastTarget = false;
		panel = background.rectTransform;
		label = OverlayFactory.CreateText(panel, "", 28);
		label.color = HudFrame.Cream;
		label.supportRichText = false;
		label.horizontalOverflow = HorizontalWrapMode.Wrap;
		label.verticalOverflow = VerticalWrapMode.Truncate;
		label.resizeTextForBestFit = true;
		label.resizeTextMinSize = 12;
		label.resizeTextMaxSize = label.fontSize;
		label.rectTransform.anchorMin = Vector2.up;
		label.rectTransform.offsetMin = new Vector2(10f, -TitleHeight + 3f);
		label.rectTransform.offsetMax = new Vector2(-10f, -1f);
		needs = new NeedRow(panel);
		guestTag = GuestTag.Create(panel, new Vector2(84f, TagHeight), 20, 2.5f);
		guestTag.anchorMin = guestTag.anchorMax = new Vector2(.5f, 0f);
		guestTag.anchoredPosition = Vector2.up * (TagHeight * .5f + 7f);
	}

	public void Show(GameObject target)
	{
		label.text = NameOf(target);
		building = target.GetComponent<Building>();
		guestTag.gameObject.SetActive(target.TryGetComponent<Citizens.Citizen_Guest>(out _));
		ShowNeeds();
	}

	/// <summary>Needs change while the menu is open, for example when the worker arrives.</summary>
	public void Refresh()
	{
		needsAge += Time.unscaledDeltaTime;
		if (building != null && needsAge >= NeedsSeconds)
			ShowNeeds();
	}

	void ShowNeeds()
	{
		needsAge = 0f;
		needs.Show(building != null ? BuildingNeeds.Of(building) : none);
		float width = Mathf.Max(Mathf.Clamp(label.preferredWidth + 30f, 96f, 240f), needs.Width + 20f);
		panel.sizeDelta = new Vector2(width, TitleHeight + (needs.Count > 0 ? NeedRow.Height : 0f) + (guestTag.gameObject.activeSelf ? TagHeight + 6f : 0f));
	}

	public void Place(float offset, bool upsideDown)
	{
		panel.anchoredPosition = Vector2.up * offset;
		panel.localRotation = Quaternion.Euler(0f, 0f, upsideDown ? 180f : 0f);
	}

	static string NameOf(GameObject target)
	{
		if (target.TryGetComponent<Building>(out var building))
			return building.IsAbandoned ? "Abandoned" : BuildingName(building) + Condition(building);
		if (target.TryGetComponent<WorldActor>(out var actor))
			return actor.DisplayName;
		if (target.TryGetComponent<VesselTarget>(out var vessel) && vessel.Available)
			return vessel.Journey.IsShip ? "Ship" : "Plane";
		if (target.TryGetComponent<Bunker>(out var bunker))
			return bunker.HasCollapsed ? "Collapsed bunker" : "Bunker";
		if (target.TryGetComponent<Vault>(out var vault))
			return vault.HasCollapsed ? "Collapsed vault" : $"Vault · max +{vault.Room}";
		if (target.TryGetComponent<Generator>(out var generator))
			return generator.HasCollapsed ? "Collapsed generator" : "Backup generator";
		if (target.TryGetComponent<Tunnel>(out var tunnel))
			return tunnel.Passage.Open ? "Tunnel" : "Sealed tunnel";
		if (target.TryGetComponent<BlockZillaBehaviour>(out _))
			return "Blockzilla";
		if (target.TryGetComponent<Building_ConstructionSite>(out var site))
			return site.IsUpgrade ? "Renovation" : "Construction site";
		if (target.TryGetComponent<MoveStand>(out _))
			return "Moving here";
		if (target.TryGetComponent<MeteorImpact>(out _))
			return "Meteor";
		if (target.TryGetComponent<MissileBehaviour>(out _))
			return "Missile";
		return CharacterNames.Of(target);
	}

	static string Condition(Building building)
	{
		if (building.Move != null)
			return " · Moving";
		if (building.IsUnderWork && !building.IsUnderRepair)
			return " · Upgrading";
		if (building is Bridge { IsBroken: true, IsUnderRepair: false })
			return " · Broken";
		if (building is Building_Normal_Service_Bank { IsSpare: false } bank)
			return $" · max {bank.PointRoom}";
		var stage = BuildingDamage.StageOf(building);
		return building.IsUnderRepair ? " · Under repair" : stage == DamageStage.Intact ? "" : " · " + BuildingDamage.NameOf(stage);
	}

	internal static string BuildingName(Building building) => building switch
	{
		Building_Normal_Residence home => home.DisplayName,
		Building_Normal_Service_Bank => "Planet Bank",
		Building_Normal_Service_Restaurant => "Restaurant",
		Building_Normal_Service_Store shop => shop.DisplayName,
		Building_PublicService_MissileSilo => "Missile silo",
		Building_PublicService_Hospital => "Hospital",
		Building_PublicService_FireDepartment => "Fire station",
		Building_PublicService_PoliceStation => "Police station",
		Building_PublicService_MilitaryBase => "Military base",
		Resort resort => resort.DisplayName,
		SubwayStation => "Subway station",
		Harbor => "Harbor",
		Bridge bridge => BridgeKinds.NameOf(bridge.Kind),
		Office => "Office",
		CleanFactory => "Clean factory",
		Factory => "Factory",
		TimeMachine => "Time machine",
		AlienShip ship => ship.Hostile ? "Hostile UFO" : "Alien ship",
		VillainLair => "Block Luthor’s lair",
		BlockulaMansion => "Blockula’s mansion",
		RobotHangar => "Robot hangar",
		CleanPlant plant => plant.Title,
		AttractionBuilding attraction => attraction.Title,
		Airport => "Airport",
		BunkerEntrance => "Bunker entrance",
		UtilityPlant plant => plant.Service + " plant",
		_ => "Building"
	};
}
