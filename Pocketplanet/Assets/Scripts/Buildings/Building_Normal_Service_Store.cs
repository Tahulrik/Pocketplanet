using Buildings;
using UnityEngine;

public partial class Building_Normal_Service_Store : Building_Normal_Service
{
	[SerializeField] Goods originalTrade;
	ShopFront front;
	UpgradeWork conversion;
	ShopUpgrade commitment = ShopUpgrade.Root;
	internal ShopUpgrade Upcoming { get; private set; }
	internal float UpgradeProgress => conversion == null ? 0 : conversion.Progress;
	internal override IWorkInProgress Work => conversion != null ? conversion : base.Work;
	internal ShopUpgrade Branch { get; private set; } = ShopUpgrade.Root;
	internal override int UpgradeSteps => base.UpgradeSteps + Branch.Depth;
	internal override Goods Products => ProductsOf(Branch);
	internal Goods FutureProducts => ProductsOf(Upcoming ?? Branch);
	internal string DisplayName => Branch == ShopUpgrade.Root ? Facade.sprite.name : Branch.Name;

	internal bool Offers(ShopUpgrade next) => next != null && next.Parent == Branch &&
		!(next.IsTrade && next.Products == originalTrade) &&
		(commitment == Branch || next.LeadsTo(commitment));

	Goods ProductsOf(ShopUpgrade branch) => branch == ShopUpgrade.Root ? originalTrade :
		branch.IsTrade ? branch.Products : branch.Products | (originalTrade & Goods.Food);

	internal bool TryUpgrade(ShopUpgrade next, GameHandler payer = null)
	{
		if (!Open || IsUnderWork || !Offers(next))
			return false;
		if (payer != null && payer.gamePoints < next.Cost)
			return false;
		Upcoming = next;
		conversion = UpgradeWork.Begin(this, next.WorkSeconds, EndUpgrade);
		RefreshActions();
		if (payer != null)
			payer.SpendGamePoint(next.Cost);
		return true;
	}

	void EndUpgrade(bool completed)
	{
		var target = Upcoming;
		Upcoming = null;
		conversion = null;
		if (completed)
		{
			commitment = target.LeadsTo(commitment) ? commitment : target;
			ChangeBranch(target);
			AudioManager.Active?.At(Cue.Build, transform.position, .42f);
		}
		RefreshCondition();
	}

	internal bool TryDemote()
	{
		if (!Open || IsUnderWork || Branch.Parent == null)
			return false;
		ChangeBranch(Branch.Parent);
		return true;
	}

	void ChangeBranch(ShopUpgrade branch)
	{
		if (branch.IsTrade || Branch.IsTrade)
		{
			front ??= new ShopFront(this);
			front.ChangeTo(branch);
		}
		Branch = branch;
		BuildingSign.Show(this, branch == ShopUpgrade.Root || branch.IsTrade ? Facade.sprite.name : branch.Name);
		RefreshActions();
	}
}
