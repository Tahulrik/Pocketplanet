using Saving;
using UnityEngine;

namespace Buildings
{
	public abstract class ParkBuilding : GrowingAttraction
	{
		const float AppealPerRank = .05f;
		internal const float SecondsPerRank = Citizens.Citizen_Guest.SecondsPerVisit * AppealPerRank;
		ParkPlan plan;
		ParkFront front;
		internal ParkPlan Plan => plan ??= new ParkPlan(this is Zoo);
		internal override float Appeal => base.Appeal + AppealPerRank * Plan.ExtraAppeal;
		internal override string Benefit
		{
			get
			{
				bool gift = Growth.Level == 1 && !Plan.Contains(this is Zoo ? Exhibit.Penguins : Exhibit.Coaster);
				float extra = Citizens.Citizen_Guest.SecondsPerVisit * .5f + (gift ? SecondsPerRank : 0);
				return WhatComesNext + $"\nGuests stay {extra:0.#} seconds longer";
			}
		}
		internal bool Editable => Ready && !IsOnFire && !IsUnderWork && !CitySaver.IsLoading;

		internal bool Buy(int slot, Exhibit choice, GameHandler payer)
		{
			int cost = Plan.Price(slot, choice);
			if (!Editable || cost <= 0 || !payer || payer.gamePoints < cost)
				return false;
			payer.SpendGamePoint(cost);
			Plan.Install(slot, choice);
			ShowParts();
			RefreshActions();
			return true;
		}

		internal void Feature(int slot, int outside)
		{
			if (Editable && Plan.Feature(slot, outside))
				ShowParts();
		}

		internal override void Expanded() => Plan.Expand(Growth.Level);

		internal override void ShowParts()
		{
			front ??= new ParkFront(this);
			front.Arrange(Plan, Growth.Level);
			GetComponent<AttractionCrowd>()?.RefreshRides();
		}

		private protected override void SaveUpgrades(SavedValues to)
		{
			base.SaveUpgrades(to);
			Plan.Save(to);
		}

		internal override void Prepare(SavedValues from)
		{
			base.Prepare(from);
			Plan.Read(from, Growth.Level);
		}
	}
}
