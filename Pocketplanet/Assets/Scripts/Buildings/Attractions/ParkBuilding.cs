using Saving;
using UnityEngine;

namespace Buildings
{
	public abstract class ParkBuilding : GrowingAttraction
	{
		const float AppealPerRank = .05f;
		internal const float SecondsPerRank = Citizens.Citizen_Guest.SecondsPerVisit * AppealPerRank;
		TimedWork exhibitWork;
		int exhibitSlot;
		Exhibit exhibit;
		internal override IWorkInProgress Work => exhibitWork ?? base.Work;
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
			if (!Editable || cost <= 0 || !UpgradePrice.CanPay(payer, cost))
				return false;
			UpgradePrice.Pay(payer, cost);
			if (GodMode.Enabled)
				BeginExhibit(slot, choice, 0);
			else
				Install(slot, choice);
			return true;
		}

		void BeginExhibit(int slot, Exhibit choice, float progress)
		{
			exhibitSlot = slot;
			exhibit = choice;
			exhibitWork = new TimedWork(6, progress);
			RefreshActions();
		}

		protected override void Update()
		{
			base.Update();
			if (exhibitWork == null || IsOnFire || !Ready || CitySaver.IsLoading)
				return;
			exhibitWork.Advance(Time.deltaTime);
			if (!exhibitWork.IsDone)
				return;
			exhibitWork = null;
			Install(exhibitSlot, exhibit);
		}

		void Install(int slot, Exhibit choice)
		{
			Plan.Install(slot, choice);
			ShowParts();
			RefreshActions();
		}

		internal void Feature(int slot, int outside)
		{
			if (Editable && Plan.Feature(slot, outside))
				ShowParts();
		}

		internal override void Expanded() => Plan.Expand(Growth.Level);
		internal override void Reduced() => Plan.Shrink(Growth.Level);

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
			if (exhibitWork == null)
				return;
			to.Set("exhibitWork", exhibitWork.Progress);
			to.Set("exhibitSlot", exhibitSlot);
			to.Set("exhibitChoice", exhibit.ToString());
		}

		private protected override void ResumeWork(SavedValues from)
		{
			base.ResumeWork(from);
			if (!from.Has("exhibitWork") || IsUnderWork)
				return;
			int slot = from.Whole("exhibitSlot", -1);
			var choice = from.Choice("exhibitChoice", Exhibit.Empty);
			if (Plan.CanInstall(slot, choice))
				BeginExhibit(slot, choice, from.Number("exhibitWork"));
		}

		internal override void Prepare(SavedValues from)
		{
			base.Prepare(from);
			Plan.Read(from, Growth.Level);
		}
	}
}
