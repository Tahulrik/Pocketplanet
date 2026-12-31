using UnityEngine;

namespace Saving
{
	/// <summary>The bank day that was played last, so that it gives its points only once.</summary>
	internal sealed class BankDayPart : ISavedPart
	{
		BankEventHandler bank;
		BankEventHandler Bank => bank != null ? bank : bank = Object.FindAnyObjectByType<BankEventHandler>();

		public string Name => "Bank day";

		public void Save(SavedSection to, SavedLinks links)
		{
			if (Bank != null)
				Bank.Save(to.Values);
		}

		public void Place(SavedSection from, CityLoad load)
		{
			if (Bank != null)
				Bank.Load(from.Values);
		}

		public void Restore(SavedSection from, CityLoad load) { }
	}
}
