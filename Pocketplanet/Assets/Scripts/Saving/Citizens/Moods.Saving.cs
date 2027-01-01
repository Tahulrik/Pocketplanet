using Saving;
using UnityEngine;

namespace Citizens
{
	internal sealed partial class FadingMood
	{
		public void Save(SavedValues to, string name, float now)
		{
			if (BonusAt(now) > 0)
				to.Set(name, new[] { gained, now - start });
		}

		public void Load(SavedValues from, string name, float now)
		{
			var felt = from.Numbers(name);
			if (felt.Length != 2)
				return;
			gained = (int)felt[0];
			start = now - felt[1];
		}
	}

	public partial class PersonMood
	{
		const string Saved = "happinessPoints";
		const string SavedFromZero = "happiness";
		const int OldStart = 50;

		internal void Save(SavedValues to)
		{
			float now = Time.time;
			to.Set(Saved, happiness);
			holiday.Save(to, nameof(holiday), now);
			chat.Save(to, nameof(chat), now);
			robbery.Save(to, nameof(robbery), now);
			overtime.Save(to, nameof(overtime), now);
			if (!IsBackFromSpace)
				return;
			to.Set("space", spaceBoost);
			to.Set("spaceLeft", spaceUntil - now);
		}

		internal void Load(SavedValues from)
		{
			float now = Time.time;
			happiness = Mathf.Clamp(SavedHappiness(from), CityScale.Lowest, HappiestFromVisits);
			holiday.Load(from, nameof(holiday), now);
			chat.Load(from, nameof(chat), now);
			robbery.Load(from, nameof(robbery), now);
			overtime.Load(from, nameof(overtime), now);
			if (!from.Has("space"))
				return;
			spaceBoost = from.Whole("space");
			spaceUntil = now + from.Number("spaceLeft");
			TravellerStar.Show(GetComponent<CitizenBehaviour>());
		}

		// Older saves went from 0 to 100.
		int SavedHappiness(SavedValues from) => !from.Has(Saved) && from.Has(SavedFromZero)
			? from.Whole(SavedFromZero) - OldStart + CityScale.Start
			: from.Whole(Saved, happiness);
	}

	public sealed partial class ShoppingNeeds
	{
		internal void Save(SavedValues to)
		{
			to.Set("nextMeal", Mathf.Max(0f, nextMeal - Time.time));
			to.Set("car", OwnsCar);
		}

		internal void Load(SavedValues from)
		{
			nextMeal = Time.time + from.Number("nextMeal", nextMeal - Time.time);
			OwnsCar = from.Flag("car");
		}
	}
}
