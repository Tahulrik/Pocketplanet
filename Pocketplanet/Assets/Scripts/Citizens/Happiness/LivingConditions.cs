using System;
using Buildings;
using UnityEngine;

namespace Citizens
{
	/// <summary>Notices what gets better or worse in the daily life of a resident: shops and satellites that are new to them, and lasting problems.</summary>
	internal sealed partial class LivingConditions
	{
		enum Problem { Hunger, Smoke, Ruins, Damage, Fire, Utilities, Shelter, Overtime, Destruction }

		readonly Citizen_Civilian person;
		readonly Trouble[] troubles = new Trouble[Enum.GetValues(typeof(Problem)).Length];

		internal LivingConditions(Citizen_Civilian person) => this.person = person;

		/// <summary>The kinds of shop whose buff they have, as in ShopAppeal.</summary>
		int shops;
		/// <summary>The kinds whose buff they lost. It comes back when they buy something there.</summary>
		int lostShops;
		int satellites;

		/// <summary>The kinds of shop that are nothing new to them.</summary>
		internal int KnownShops => shops | lostShops;

		/// <summary>How much happiness the problems that began or got worse cost.</summary>
		internal int NoticeTroubles(float seconds)
		{
			int lost = 0;
			for (int i = 0; i < troubles.Length; i++)
				lost += troubles[i].Notice(LevelOf((Problem)i), seconds);
			return lost;
		}

		internal HomeTrouble NoticeHome() => person.HomeNeed.Notice();

		internal void NoticeShops(Buffs buffs)
		{
			if (ShopAppeal.Bonus(shops) < ShopAppeal.Most)
				EnjoyShops(DailyPlaces.Of(person).ShopKinds & ~lostShops, buffs);
		}

		internal void BuyAt(int kinds, Buffs buffs)
		{
			EnjoyShops(kinds & lostShops, buffs);
			lostShops &= ~kinds;
		}

		void EnjoyShops(int kinds, Buffs buffs)
		{
			if ((kinds & ~shops) == 0)
				return;
			shops |= kinds;
			buffs.Set(BuffKind.Shops, "", ShopAppeal.Bonus(shops));
		}

		/// <summary>For saves that know the shops but have no buffs yet.</summary>
		internal void KeepShops(Buffs buffs) => buffs.Set(BuffKind.Shops, "", ShopAppeal.Bonus(shops));

		internal void LoseShops()
		{
			lostShops |= shops | DailyPlaces.Of(person).ShopKinds;
			shops = 0;
		}

		/// <summary>A new satellite lifts everybody, also those who move in later. One that is shot down takes that with it.</summary>
		internal void NoticeSatellites(int inOrbit, Buffs buffs)
		{
			if (inOrbit == satellites)
				return;
			buffs.Set(BuffKind.Satellites, "", buffs.Of(BuffKind.Satellites) + (inOrbit - satellites) * HappinessRules.Satellite);
			satellites = inOrbit;
		}

		internal void EnjoySatellites(Buffs buffs) => buffs.Set(BuffKind.Satellites, "", satellites * HappinessRules.Satellite);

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
