using System;
using System.Linq;
using Saving;
using UnityEngine;

namespace Citizens
{
	public partial class PersonMood
	{
		const string SavedBuffs = "buffs";
		const string SavedSetbacks = "setbacks";
		const string FromBudget = "fromBudget";
		const string FromHome = "homeTrouble";
		const string StarLeft = "spaceLeft";

		OldMood old;

		internal void Save(SavedValues to)
		{
			MeetLife();
			to.Set(SavedBuffs, Buffs.Write());
			to.Set(SavedSetbacks, Setbacks);
			to.Set(FromBudget, Budget);
			to.Set(FromHome, (int)HomeTrouble);
			if (IsBackFromSpace)
				to.Set(StarLeft, starUntil - Time.time);
			life?.Save(to);
		}

		internal void Load(SavedValues from)
		{
			MeetLife();
			life?.Load(from);
			Budget = from.Whole(FromBudget);
			HomeTrouble = (HomeTrouble)from.Whole(FromHome);
			Setbacks = from.Whole(SavedSetbacks);
			if (from.Has(SavedBuffs))
				Buffs.Read(from.Text(SavedBuffs));
			else
				old = new OldMood(from);
			if (!from.Has(StarLeft))
				return;
			starUntil = Time.time + from.Number(StarLeft);
			TravellerStar.Show(GetComponent<CitizenBehaviour>());
		}

		/// <summary>In older saves happiness was one number. It is split up into buffs and setbacks, so that it stays the same.</summary>
		internal void KeepOldHappiness(int morale, OrbitFleet orbit)
		{
			if (old == null || life == null)
				return;
			int happiness = old.Happiness;
			int satellites = orbit?.Satellites ?? 0;
			life.KeepShops(Buffs);
			life.NoticeShops(Buffs);
			life.NoticeSatellites(satellites, Buffs);
			if (old.IsLive)
			{
				Budget = morale;
				happiness += morale + Buffs.Total + (orbit is { Stations: { Any: true } } ? HappinessRules.Satellite : 0) - life.NoticeTroubles(0f);
			}
			int rest = Mathf.Clamp(happiness, CityScale.Lowest, HappinessRules.SpaceLimit) - Sum;
			if (old.WasInSpace)
			{
				int trip = Mathf.Clamp(rest, 0, Spaceport.Boost);
				Buffs.Set(BuffKind.SpaceStation, "", trip);
				rest -= trip;
			}
			Buffs.Set(BuffKind.Earlier, "", rest);
			Setbacks = Mathf.Max(0, -rest);
			old = null;
		}
	}

	/// <summary>Happiness from a save without buffs.</summary>
	internal sealed class OldMood
	{
		const string Points = "happinessPoints";
		const string PointsFromZero = "happiness";
		const string SpaceTraveller = "beenToSpace";
		const string SpaceBoost = "space";
		const int OldStart = 50;

		internal int Happiness { get; }
		internal bool WasInSpace { get; }
		/// <summary>Whether shops, budget and problems were only felt while they lasted, and are not part of the number.</summary>
		internal bool IsLive { get; }

		internal OldMood(SavedValues from)
		{
			IsLive = !LivingConditions.IsIn(from);
			WasInSpace = from.Flag(SpaceTraveller) || from.Has(SpaceBoost);
			// The oldest saves went from 0 to 100.
			Happiness = !from.Has(Points) && from.Has(PointsFromZero)
				? from.Whole(PointsFromZero) - OldStart + CityScale.Start
				: from.Whole(Points, CityScale.Start) + from.Whole(SpaceBoost);
		}
	}

	internal static class SavedBuffs
	{
		const char Between = '|';
		const char Inside = ':';

		internal static string Write(this Buffs buffs) =>
			string.Join(Between, buffs.All.Select(buff => $"{buff.kind}{Inside}{buff.source}{Inside}{buff.strength}"));

		internal static void Read(this Buffs buffs, string text)
		{
			buffs.Clear();
			foreach (string one in text.Split(Between))
				if (one.Split(Inside) is { Length: 3 } parts && Enum.TryParse(parts[0], out BuffKind kind) && int.TryParse(parts[2], out int strength))
					buffs.Set(kind, parts[1], strength);
		}
	}

	internal sealed partial class LivingConditions
	{
		const string Shops = "knownShops";
		const string LostShops = "lostShops";
		const string Satellites = "knownSatellites";
		const string Felt = "troubles";
		const string BetterFor = "troublesBetter";

		internal static bool IsIn(SavedValues from) => from.Has(Shops);

		internal void Save(SavedValues to)
		{
			to.Set(Shops, shops);
			to.Set(LostShops, lostShops);
			to.Set(Satellites, satellites);
			to.Set(Felt, Array.ConvertAll(troubles, trouble => trouble.Felt));
			to.Set(BetterFor, Array.ConvertAll(troubles, trouble => trouble.Better));
		}

		internal void Load(SavedValues from)
		{
			shops = from.Whole(Shops);
			lostShops = from.Whole(LostShops);
			satellites = from.Whole(Satellites);
			Array.Clear(troubles, 0, troubles.Length);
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
