using Saving;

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

		public void Save(SavedValues to, float now)
		{
			if (now >= soldOut)
				return;
			to.Set("stock", bonus);
			to.Set("stockLeft", soldOut - now);
		}

		public void Load(SavedValues from, float now)
		{
			bonus = from.Whole("stock");
			soldOut = now + from.Number("stockLeft");
		}

		public int BonusAt(float now) => now < soldOut ? bonus : 0;
	}
}
