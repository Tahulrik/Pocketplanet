using Saving;
using UnityEngine;

namespace Citizens
{
	public partial class PersonMood
	{
		const string Saved = "happinessPoints";
		const string SavedFromZero = "happiness";
		const string FromBudget = "fromBudget";
		const string SpaceTraveller = "beenToSpace";
		const string StarLeft = "spaceLeft";
		const string OldSpaceBoost = "space";
		const int OldStart = 50;

		bool isFromLiveMoods;

		internal void Save(SavedValues to)
		{
			to.Set(Saved, happiness);
			to.Set(FromBudget, fromBudget);
			to.Set(SpaceTraveller, hasBeenToSpace);
			if (IsBackFromSpace)
				to.Set(StarLeft, starUntil - Time.time);
			MeetLife();
			life?.Save(to);
		}

		internal void Load(SavedValues from)
		{
			MeetLife();
			isFromLiveMoods = !LivingConditions.IsIn(from);
			life?.Load(from);
			happiness = Mathf.Clamp(SavedHappiness(from), CityScale.Lowest, HappinessRules.SpaceLimit);
			fromBudget = from.Whole(FromBudget);
			hasBeenToSpace = from.Flag(SpaceTraveller) || from.Has(OldSpaceBoost);
			if (!from.Has(StarLeft))
				return;
			starUntil = Time.time + from.Number(StarLeft);
			TravellerStar.Show(GetComponent<CitizenBehaviour>());
		}

		/// <summary>In older saves most moods were only felt while their cause lasted. Whatever is felt now becomes lasting, so nobody's happiness jumps.</summary>
		internal void KeepLiveMoods(int budget, int orbit)
		{
			if (!isFromLiveMoods || life == null)
				return;
			isFromLiveMoods = false;
			life.NoticeShops();
			fromBudget = budget;
			int change = budget + orbit + DailyPlaces.Of(GetComponent<Citizen_Civilian>()).ShopBonus - life.NoticeTroubles(0f);
			happiness = Mathf.Clamp(happiness + change, CityScale.Lowest, CityScale.Highest);
		}

		// Older saves went from 0 to 100.
		int SavedHappiness(SavedValues from) => !from.Has(Saved) && from.Has(SavedFromZero)
			? from.Whole(SavedFromZero) - OldStart + CityScale.Start
			: from.Whole(Saved, happiness) + from.Whole(OldSpaceBoost);
	}

	internal sealed partial class LivingConditions
	{
		const string Shops = "knownShops";
		const string Felt = "troubles";
		const string BetterFor = "troublesBetter";

		internal static bool IsIn(SavedValues from) => from.Has(Shops);

		internal void Save(SavedValues to)
		{
			to.Set(Shops, KnownShops);
			to.Set(Felt, System.Array.ConvertAll(troubles, trouble => trouble.Felt));
			to.Set(BetterFor, System.Array.ConvertAll(troubles, trouble => trouble.Better));
		}

		internal void Load(SavedValues from)
		{
			KnownShops = from.Whole(Shops);
			var felt = from.Wholes(Felt);
			var better = from.Numbers(BetterFor);
			for (int i = 0; i < Mathf.Min(troubles.Length, felt.Length, better.Length); i++)
				troubles[i] = new Trouble(felt[i], better[i]);
		}
	}

	public sealed partial class ShoppingNeeds
	{
		internal void Save(SavedValues to)
		{
			to.Set("nextMeal", nextMeal - Time.time);
			to.Set("car", OwnsCar);
		}

		internal void Load(SavedValues from)
		{
			nextMeal = Time.time + from.Number("nextMeal", nextMeal - Time.time);
			OwnsCar = from.Flag("car");
		}
	}
}
