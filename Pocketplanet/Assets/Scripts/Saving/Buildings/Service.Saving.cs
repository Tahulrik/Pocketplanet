using System.Linq;
using Buildings;
using Saving;
using UnityEngine;

public partial class Building_Normal_Service
{
	private protected override void SaveUpgrades(SavedValues to)
	{
		Delivered.Save(to, Time.time);
		if (!IsShop)
			return;
		Stock.Save(to);
		to.Set(HomeRooms.SavedPicks, InteriorRooms.OfType<ShopRoom>().SelectMany(room => room.Picks.Write()));
	}

	private protected override void LoadUpgrades(SavedValues from)
	{
		Delivered.Load(from, Time.time);
		if (IsShop)
			LoadShop(from);
		// Its worker is still on the way.
		StayInService();
	}

	void LoadShop(SavedValues from)
	{
		Stock.Load(from);
		var written = from.Wholes(HomeRooms.SavedPicks);
		foreach (var room in InteriorRooms.OfType<ShopRoom>())
			room.Picks.Read(written, room.Index);
	}

	// A shop got it from its stockroom before the player could pick what a room adds.
	private protected override float ExtraHealthIn(SavedValues from) => IsShop ? 0f : base.ExtraHealthIn(from);
}
