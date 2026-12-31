using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

sealed class SelectionNameplate
{
	readonly RectTransform panel;
	readonly Text label;

	public float Width => panel.sizeDelta.x;

	public SelectionNameplate(Transform parent)
	{
		var background = OverlayFactory.CreateImage(parent, "Name", null, Vector2.zero, Color.white);
		HudFrame.Apply(background, HudFrame.Dark, 2.5f);
		background.raycastTarget = false;
		panel = background.rectTransform;
		label = OverlayFactory.CreateText(panel, "", 23);
		label.color = HudFrame.Cream;
		label.supportRichText = false;
		label.horizontalOverflow = HorizontalWrapMode.Wrap;
		label.verticalOverflow = VerticalWrapMode.Truncate;
		label.resizeTextForBestFit = true;
		label.resizeTextMinSize = 12;
		label.resizeTextMaxSize = label.fontSize;
		label.rectTransform.offsetMin = new Vector2(8f, 0f);
		label.rectTransform.offsetMax = new Vector2(-8f, 0f);
		label.rectTransform.anchoredPosition = Vector2.up * 1.5f;
	}

	public void Show(GameObject target)
	{
		label.text = NameOf(target);
		panel.sizeDelta = new Vector2(Mathf.Clamp(label.preferredWidth + 26f, 88f, 204f), ActionArchFit.NameHeight);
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
		if (target.TryGetComponent<Bunker>(out var bunker))
			return bunker.Standing ? "Bunker" : "Collapsed bunker";
		if (target.TryGetComponent<Vault>(out var vault))
			return vault.Standing ? "Vault" : "Collapsed vault";
		if (target.TryGetComponent<Generator>(out var generator))
			return generator.Standing ? "Backup generator" : "Collapsed generator";
		if (target.TryGetComponent<Tunnel>(out var tunnel))
			return tunnel.Passage.Open ? "Tunnel" : "Sealed tunnel";
		if (target.TryGetComponent<BlockZillaBehaviour>(out _))
			return "Blockzilla";
		if (target.TryGetComponent<Building_ConstructionSite>(out var site))
			return site.IsUpgrade ? "Renovation" : "Construction site";
		if (target.TryGetComponent<MeteorImpact>(out _))
			return "Meteor";
		if (target.TryGetComponent<MissileBehaviour>(out _))
			return "Missile";
		return target.name.Replace("(Clone)", "").Trim();
	}

	static string Condition(Building building)
	{
		if (building is Building_Normal_Service_Store { Upcoming: not null })
			return " · Upgrading";
		if (building is Bridge { IsAddingWalkway: true })
			return " · Upgrading";
		var stage = BuildingDamage.StageOf(building);
		return building.IsUnderRepair ? " · Under repair" : stage == DamageStage.Intact ? "" : " · " + BuildingDamage.NameOf(stage);
	}

	internal static string BuildingName(Building building) => building switch
	{
		Building_Normal_Residence home => home.buildingSize + " house",
		Building_Normal_Service_Bank => "Planet Bank",
		Building_Normal_Service_Restaurant => "Restaurant",
		Building_Normal_Service_Store shop => shop.DisplayName,
		Building_PublicService_MissileSilo => "Missile silo",
		Building_PublicService_Hospital => "Hospital",
		Building_PublicService_FireDepartment => "Fire station",
		Building_PublicService_PoliceStation => "Police station",
		Resort resort => resort.DisplayName,
		SubwayStation => "Subway station",
		Harbor => "Harbor",
		Bridge bridge => BridgeKinds.NameOf(bridge.Kind),
		Factory => "Factory",
		Airport => "Airport",
		BunkerEntrance => "Bunker entrance",
		UtilityPlant plant => plant.Service + " plant",
		_ => "Building"
	};
}
