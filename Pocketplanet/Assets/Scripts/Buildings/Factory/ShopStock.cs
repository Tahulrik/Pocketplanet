namespace Buildings
{
	// Goods a factory delivered. They raise what a shop earns until they run out.
	internal sealed class ShopStock
	{
		const float LastsSeconds = 90f;
		int bonus;
		float soldOut;

		public void Fill(int salesBonus, float now)
		{
			bonus = salesBonus;
			soldOut = now + LastsSeconds;
		}

		public int BonusAt(float now) => now < soldOut ? bonus : 0;
	}
}
