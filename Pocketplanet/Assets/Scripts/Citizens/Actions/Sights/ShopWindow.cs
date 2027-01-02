namespace Citizens.Actions
{
	internal sealed class ShopWindow : Attraction
	{
		readonly Building_Normal_Service shop;

		internal ShopWindow(Building_Normal_Service shop) => this.shop = shop;

		internal override bool IsThere => shop != null && shop.Open;
		internal override float Arc => Reach.ArcOf(shop);
	}
}
