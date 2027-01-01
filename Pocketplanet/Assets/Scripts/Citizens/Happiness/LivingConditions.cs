using System;
using Buildings;
using UnityEngine;

namespace Citizens
{
	/// <summary>Notices what gets better or worse in the daily life of a resident: shops they never had before, and lasting problems.</summary>
	internal sealed partial class LivingConditions
	{
		enum Problem { Hunger, Smoke, Ruins, Damage, Fire, Utilities, Shelter, Overtime, Destruction }

		readonly Citizen_Civilian person;
		readonly Trouble[] troubles = new Trouble[Enum.GetValues(typeof(Problem)).Length];

		internal LivingConditions(Citizen_Civilian person) => this.person = person;

		/// <summary>The kinds of shop they have had near their home or work, as in ShopAppeal.</summary>
		internal int KnownShops { get; private set; }

		/// <summary>How much happiness the problems that began or got worse cost.</summary>
		internal int NoticeTroubles(float seconds)
		{
			int lost = 0;
			for (int i = 0; i < troubles.Length; i++)
				lost += troubles[i].Notice(LevelOf((Problem)i), seconds);
			return lost;
		}

		/// <summary>How much happiness new kinds of shop give.</summary>
		internal int NoticeShops()
		{
			int before = ShopAppeal.Bonus(KnownShops);
			if (before >= ShopAppeal.Most)
				return 0;
			KnownShops |= DailyPlaces.Of(person).ShopKinds;
			return ShopAppeal.Bonus(KnownShops) - before;
		}

		internal int SeeDestruction() => troubles[(int)Problem.Destruction].Notice(HappinessRules.NearbyDestruction, 0f);

		int LevelOf(Problem problem)
		{
			var home = person.HomeBuilding;
			return problem switch
			{
				Problem.Hunger => person.Needs.HungryFor >= HappinessRules.SecondsWithoutFood && !DailyPlaces.Of(person).HaveFood
					? HappinessRules.NoFood : 0,
				Problem.Shelter => person.CurrentAction is SeekShelter { Inside: true } stay
					? stay.IsOutOfFood ? HappinessRules.ShelteredWithoutFood : HappinessRules.Sheltered : 0,
				Problem.Overtime => person.Job?.Penalty ?? 0,
				_ => home != null ? LevelAt(home, problem) : 0
			};
		}

		static int LevelAt(Building home, Problem problem) => problem switch
		{
			Problem.Smoke => CityGuests.Soften(NeighbourNuisance.At(home)),
			Problem.Ruins => GameHandler.Instance.AbandonedLots.Unhappiness(home.transform.position),
			Problem.Damage => BuildingDamage.Unhappiness(home),
			Problem.Fire => home.IsOnFire ? HappinessRules.Burning : 0,
			Problem.Utilities => home.Ready && !home.IsOperational ? HappinessRules.NoUtilities : 0,
			_ => 0
		};
	}
}
