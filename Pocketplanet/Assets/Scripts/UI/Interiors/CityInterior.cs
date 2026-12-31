using Buildings;
using UnityEngine;

internal static class CityInterior
{
	public static bool IsOpen => HouseInterior.IsOpen || BankDialog.IsOpen;

	public static bool HasInside(GameObject target) =>
		target != null && target.TryGetComponent<Building>(out var building) && HouseInterior.Supports(building);

	public static bool Open(GameObject target)
	{
		if (IsOpen || target == null)
			return false;
		if (target.TryGetComponent<Building_Normal_Service_Bank>(out var bank))
			return BankDialog.Open(bank);
		return target.TryGetComponent<Building>(out var building) && HouseInterior.Open(building);
	}
}
