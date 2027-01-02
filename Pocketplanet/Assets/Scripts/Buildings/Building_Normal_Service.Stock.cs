using Buildings;

public partial class Building_Normal_Service
{
	const float SecondsBetweenRestocks = .5f;

	float sinceRestock;

	internal ShopStock Stock { get; } = new();
	internal int StockLimit => ShopStock.Basic + Given(RoomPick.Stock);
	/// <summary>The bank has nothing that runs out.</summary>
	internal bool HasStock => !IsShop || !Stock.IsEmpty;
	bool IsManned => DoesBusiness && IsStaffed;

	internal bool Sells(Goods product) => product == Goods.None || (Products & product) != 0;

	/// <summary>One customer is served, if there is still something for them.</summary>
	internal bool TrySell(Goods product)
	{
		if (!Trading || !Sells(product))
			return false;
		if (IsShop && !IsLookingAround(product))
			Stock.Take();
		return true;
	}

	// Cars only leave with somebody who came for one.
	bool IsLookingAround(Goods product) => product == Goods.None && Products == Goods.Cars;

	void Restock(float seconds)
	{
		sinceRestock += seconds;
		if (sinceRestock < SecondsBetweenRestocks)
			return;
		if (IsShop && IsManned)
			Stock.Refill(sinceRestock, Citizens.Jobs.LabourMarket.StaffNeeded ? Staff.Present : Posts, StockLimit);
		sinceRestock = 0f;
	}

	/// <summary>What the picks for its rooms add together. Nobody has picked anything before its rooms are first looked at.</summary>
	int Given(RoomPick pick)
	{
		if (Workplace == null)
			return 0;
		int given = 0;
		for (int i = 0; i < Workplace.All.Count; i++)
			if (Workplace.All[i] is ShopRoom shopRoom)
				given += shopRoom.Given(pick);
		return given;
	}
}
