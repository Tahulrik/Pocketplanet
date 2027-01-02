using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

public partial class Building_Normal_Service_Store : Building_Normal_Service, IHasRange
{
	const Goods Needed = Goods.Food | Goods.Cars;
	const float SecondsToDecline = 120f;

	[SerializeField] Goods originalTrade;
	readonly ShopPast past = new();
	ShopFront front;
	UpgradeWork conversion;
	ShopType type;
	// Set while it belongs to somebody who will ruin it.
	float? untilDecline;
	// Shops from before there were plots kept the food counter of their doughnut days.
	bool foodCounter;

	internal ShopType Type => type ??= ShopType.Selling(originalTrade);
	internal ShopType Upcoming { get; private set; }
	internal float UpgradeProgress => conversion == null ? 0 : conversion.Progress;
	internal override IWorkInProgress Work => conversion != null ? conversion : base.Work;
	internal override Goods Products => foodCounter ? Type.Products | Goods.Food : Type.Products;
	internal override bool IsShop => true;
	ArcRange IHasRange.ReachedFrom(float arc) => GroundServedFrom(arc);
	internal Goods FutureProducts => Upcoming?.Products ?? Products;
	internal string DisplayName => Type.Name;
	internal bool IsBroad => originalTrade is Goods.Food or Goods.Electronics;
	/// <summary>The rooms from the highest level it has had. It keeps them as a smaller trade.</summary>
	internal int RoomsEarned => PlotRules.For(this).RoomsFor(past.Best);
	PlotSize Footprint => PlotRules.SizeOf(this);
	private protected override string Sign => Type.Sign;

	protected override void Start()
	{
		past.Add(Type);
		ShowFront();
		base.Start();
	}

	internal string Missing(ShopType next) => next.Missing(Footprint, past.Types);
	internal int PriceOf(ShopType next) => next.PriceAfter(past.Types);
	internal bool Offers(ShopType next) => next != null && next != Type && next.IsOpenTo(Footprint, past.Types);

	/// <summary>Whether it gains a level or goods by becoming this, and the city loses neither food nor cars.</summary>
	internal bool GainsFrom(ShopType next, Goods missing) => Offers(next) && !past.Contains(next) &&
		(next.Level > Type.Level || (next.Products & missing) != 0) && (Products & Needed & ~next.Products) == 0;

	internal bool TryUpgrade(ShopType next, GameHandler payer = null)
	{
		if (!CanConvert || !Offers(next))
			return false;
		int price = PriceOf(next);
		if (payer != null && !UpgradePrice.CanPay(payer, price))
			return false;
		Convert(next);
		RefreshActions();
		if (payer != null)
			UpgradePrice.Pay(payer, price);
		return true;
	}

	void Convert(ShopType next)
	{
		Upcoming = next;
		conversion = UpgradeWork.Begin(this, next.WorkSeconds, EndUpgrade);
	}

	void EndUpgrade(bool completed)
	{
		var target = Upcoming;
		Upcoming = null;
		conversion = null;
		if (completed)
		{
			past.Add(target);
			ChangeTo(target);
		}
		RefreshCondition();
	}

	/// <summary>It needs no power or water for this, so a new shop can be set up before they are there.</summary>
	internal bool CanConvert => Ready && !IsOnFire && !IsUnderWork;
	internal bool CanLoseLevel => Open && !IsUnderWork && past.Best.Level > 1;

	/// <summary>Takes away the highest type it has had, also while it is something else at the moment.</summary>
	internal ShopType LoseLevel()
	{
		if (!CanLoseLevel)
			return null;
		var lost = past.LoseBest(Type);
		if (lost == Type)
			ChangeTo(past.Best);
		else
			RefreshActions();
		return lost;
	}

	protected override void Update()
	{
		base.Update();
		if (untilDecline is not { } left)
			return;
		untilDecline = left - Time.deltaTime;
		if (untilDecline <= 0f && CanConvert)
			Decline();
	}

	/// <summary>The new owner lets it go to ruin, which shows after a while.</summary>
	internal bool TrySell()
	{
		if (IsAbandoned || untilDecline != null)
			return false;
		untilDecline = SecondsToDecline;
		return true;
	}

	// It loses this level for good, or closes when there is none to lose.
	void Decline()
	{
		untilDecline = null;
		if (Type.Level == 1)
			TryAbandon();
		else
		{
			past.LoseFrom(Type.Level);
			ChangeTo(past.Best);
		}
	}

	void ChangeTo(ShopType next)
	{
		type = next;
		foodCounter = false;
		ShowFront();
		ShowSign();
		RefreshActions();
	}

	void ShowFront()
	{
		front ??= new ShopFront(this);
		front.Show(Type, Footprint);
	}
}
