using Saving;

namespace Buildings
{
	// Goods a factory delivered. They make customers happier until they run out.
	internal sealed class FactoryGoods
	{
		const float LastsSeconds = 90f;
		int bonus;
		float soldOut;

		public void Fill(int happiness, float now)
		{
			bonus = happiness;
			soldOut = now + LastsSeconds;
		}

		public void Save(SavedValues to, float now)
		{
			if (now >= soldOut)
				return;
			to.Set("goods", bonus);
			to.Set("stockLeft", soldOut - now);
		}

		public void Load(SavedValues from, float now)
		{
			bonus = from.Whole("goods");
			soldOut = now + from.Number("stockLeft");
		}

		public int BonusAt(float now) => now < soldOut ? bonus : 0;
	}
}
