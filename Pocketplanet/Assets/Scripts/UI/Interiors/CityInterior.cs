using Buildings;
using UnityEngine;

internal static class CityInterior
{
	public static bool IsOpen => HouseInterior.IsOpen || BankDialog.IsOpen || CharacterEditor.IsOpen || PlaceMenu.IsOpen || TipDialog.IsOpen;

	public static bool HasInside(GameObject target) =>
		target != null && (target.TryGetComponent<Building>(out var building) && HouseInterior.Supports(building)
			|| target.TryGetComponent<Building_ConstructionSite>(out var site) && SitePlan.Exists(site));

	public static bool Open(GameObject target)
	{
		if (IsOpen || target == null)
			return false;
		if (target.TryGetComponent<Building_Normal_Service_Bank>(out var bank))
			return BankDialog.Open(bank);
		if (target.TryGetComponent<Building_ConstructionSite>(out var site))
			return HouseInterior.Open(site);
		return target.TryGetComponent<Building>(out var building) && HouseInterior.Open(building);
	}
}
