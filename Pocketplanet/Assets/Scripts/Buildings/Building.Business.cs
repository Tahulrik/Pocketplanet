using UnityEngine;

namespace Buildings
{
	public abstract partial class Building
	{
		BusinessSale sale;

		/// <summary>Null for a building that nobody can buy.</summary>
		internal BusinessSale Sale => sale ??= this is IBusiness business and not ITemporaryBuilding ? new BusinessSale(this, business) : null;

		/// <summary>It is smaller now, and what was damaged stays damaged.</summary>
		internal void LoseStrength(float amount)
		{
			SettleRooms();
			MaxHealth -= amount;
			Health = Mathf.Max(1f, Health - amount);
			SettleRooms();
		}
	}
}
