using System.Collections.Generic;
using Buildings;
using UnityEngine;

sealed class VaultActionProvider : IContextActionProvider
{
	public bool Handles(GameObject target) => target.TryGetComponent<Vault>(out _);

	public IEnumerable<ContextAction> ActionsFor(GameObject target)
	{
		var vault = target.GetComponent<Vault>();
		var city = PlanetDistricts.Current;
		if (city == null)
			yield break;
		if (vault.Health < vault.MaxHealth)
			yield return BuriedActions.Repair(vault, Vault.Price);
		if (vault.Standing && vault.Level < LevelRules.Highest)
			yield return BuriedActions.Grow(vault, "Upgrade");
		yield return BuriedActions.Info(vault, () => Describe(vault, city.Gold));
		yield return BuriedActions.Demolish(() => city.Vaults.Remove(vault));
	}

	static string Describe(Vault vault, GoldPile gold)
	{
		var game = GameHandler.Instance;
		string points = $"You have {(game.UnlimitedFunds ? "∞" : game.gamePoints.ToString())} points, with room for {game.Treasury.Capacity}";
		return vault.Standing
			? $"{Raise(vault)}\nHealth {Mathf.CeilToInt(vault.Health)} / {vault.MaxHealth:0}\nGold {gold.BarsIn(vault)} / {vault.Room}\n{points}"
			: $"Collapsed\nRebuild it to store {Treasury.VaultRoom} more points\n{points}";
	}

	static string Raise(Vault vault)
	{
		string now = $"Raises your maximum by {vault.Room} points";
		return vault.Level < LevelRules.Highest ? $"{now}\nLevel {vault.Level + 1} raises it by {Vault.RoomAt(vault.Level + 1)}" : now;
	}
}
