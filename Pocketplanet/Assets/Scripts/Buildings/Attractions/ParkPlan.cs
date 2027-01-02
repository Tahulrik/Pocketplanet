using System;
using Saving;

namespace Buildings
{
	internal enum Exhibit
	{
		Empty, Giraffes, Elephants, Penguins, Lions, Monkeys, Crocodiles, PolarBears, Flamingos,
		FerrisWheel, Carousel, Coaster, PirateShip, DropTower, BumperCars, LogFlume, HauntedHouse
	}

	internal sealed class ParkPlan
	{
		internal const int MaxRank = 3;
		internal const int Capacity = 6;
		readonly Exhibit[] slots = new Exhibit[Capacity];
		readonly int[] ranks = new int[Capacity];
		readonly bool zoo;

		internal ParkPlan(bool zoo)
		{
			this.zoo = zoo;
			Install(0, zoo ? Exhibit.Giraffes : Exhibit.FerrisWheel);
			Install(1, zoo ? Exhibit.Elephants : Exhibit.Carousel);
		}

		internal Exhibit First => zoo ? Exhibit.Giraffes : Exhibit.FerrisWheel;
		internal Exhibit this[int slot] => slots[slot];
		internal int Rank(int slot) => ranks[slot];
		internal int Count { get; private set; } = 2;
		internal int Featured => Count == 2 ? 2 : 3;
		internal int Revision { get; private set; }
		internal int ExtraAppeal
		{
			get
			{
				int stars = -2;
				for (int i = 0; i < Count; i++)
					stars += ranks[i];
				return Math.Max(0, stars);
			}
		}

		internal void Expand(int level)
		{
			Count = level * 2;
			if (level == 2 && slots[2] == Exhibit.Empty)
			{
				var gift = zoo ? Exhibit.Penguins : Exhibit.Coaster;
				if (!Contains(gift))
					Install(2, gift);
			}
			Revision++;
		}

		/// <summary>What stood on the slots that are gone is gone too, and can be bought again.</summary>
		internal void Shrink(int level)
		{
			Count = level * 2;
			Array.Clear(slots, Count, Capacity - Count);
			Array.Clear(ranks, Count, Capacity - Count);
			Revision++;
		}

		internal bool Contains(Exhibit choice) => Array.IndexOf(slots, choice) >= 0;

		bool IsExhibit(Exhibit choice) => (uint)((int)choice - (int)First) < 8;

		internal bool CanInstall(int slot, Exhibit choice) =>
			slot >= 0 && slot < Count && IsExhibit(choice)
			&& (slots[slot] == choice ? ranks[slot] < MaxRank : !Contains(choice));

		internal int Price(int slot, Exhibit choice)
		{
			if (!CanInstall(slot, choice))
				return 0;
			if (slots[slot] == choice)
				return 4 * (ranks[slot] + 1);
			return choice == Exhibit.Coaster && Count < 4 && !GodMode.Enabled ? 0 : 6;
		}

		internal void Install(int slot, Exhibit choice)
		{
			ranks[slot] = slots[slot] == choice ? ranks[slot] + 1 : 1;
			slots[slot] = choice;
			Revision++;
		}

		internal bool Feature(int slot, int outside)
		{
			if (slot < Featured || slot >= Count || slots[slot] == Exhibit.Empty || outside < 0 || outside >= Featured)
				return false;
			(slots[slot], slots[outside]) = (slots[outside], slots[slot]);
			(ranks[slot], ranks[outside]) = (ranks[outside], ranks[slot]);
			Revision++;
			return true;
		}

		internal void Save(SavedValues to)
		{
			for (int i = 0; i < Count; i++)
			{
				to.Set("exhibit" + i, slots[i].ToString());
				to.Set("rank" + i, ranks[i]);
			}
		}

		internal void Read(SavedValues from, int level)
		{
			if (level == 3 && !from.Has("exhibit0"))
				Expand(2);
			Expand(level);
			if (!from.Has("exhibit0"))
				return;
			Array.Clear(slots, 0, Capacity);
			Array.Clear(ranks, 0, Capacity);
			for (int i = 0; i < Count; i++)
			{
				var choice = from.Choice("exhibit" + i, Exhibit.Empty);
				if (!IsExhibit(choice) || Contains(choice))
					continue;
				slots[i] = choice;
				ranks[i] = Math.Clamp(from.Whole("rank" + i, 1), 1, MaxRank);
			}
		}
	}
}
