using Saving;
using UnityEngine;

namespace Buildings
{
	/// <summary>What a shop still has to sell. Every customer takes one item, and the workers bring in new ones.</summary>
	internal sealed class ShopStock
	{
		public const int Basic = 10;
		public const int PerPick = 5;
		/// <summary>How long one worker needs for one item.</summary>
		public const float SecondsPerItem = 15f;
		const string Items = "stock";

		float worked;

		public int Count { get; private set; } = Basic;
		public bool IsEmpty => Count == 0;

		public void Take() => Count = Mathf.Max(0, Count - 1);

		public void Refill(float seconds, int workers, int capacity)
		{
			if (Count >= capacity)
			{
				worked = 0f;
				return;
			}
			worked += seconds * workers;
			int brought = Mathf.FloorToInt(worked / SecondsPerItem);
			worked -= brought * SecondsPerItem;
			Count = Mathf.Min(capacity, Count + brought);
		}

		public void Save(SavedValues to) => to.Set(Items, Count);

		public void Load(SavedValues from) => Count = Mathf.Max(0, from.Whole(Items, Basic));
	}
}
