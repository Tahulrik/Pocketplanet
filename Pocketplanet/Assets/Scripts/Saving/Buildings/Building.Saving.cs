using Saving;
using UnityEngine;

namespace Buildings
{
	public abstract partial class Building
	{
		float plainMaxHealth;

		internal void Save(SavedValues to)
		{
			SaveUpgrades(to);
			if (this is Building_Normal { Hideout: { Active: true } site })
				to.Set("criminalRoom", site.Room);
			InteriorRoom.Save(InteriorRooms, to);
			Staff?.Save(to);
			SaveHealth(to);
			Wealth.Save(to);
			to.Set("repairing", IsUnderRepair);
			to.Set("burning", IsOnFire);
			to.Set("abandoned", IsAbandoned);
			Sale?.Save(to);
		}

		// Before its first frame it is new, so it has nothing to remember yet.
		void SaveHealth(SavedValues to)
		{
			if (plainMaxHealth <= 0f)
				return;
			to.Set("extraHealth", MaxHealth - plainMaxHealth);
			to.Set("health", Health);
			SettleRooms();
			to.Set("losses", roomDamage.Losses);
		}

		/// <summary>For what has to be known before the building first appears.</summary>
		internal virtual void Prepare(SavedValues from) { }

		/// <summary>For a building that has been placed and has started.</summary>
		internal void Load(SavedValues from, GameHandler game)
		{
			LoadUpgrades(from);
			if (this is Building_Normal normal && this is Building_Normal_Residence or Building_Normal_Service_Restaurant
				&& from.Has("criminalRoom") && InteriorRooms.Count > 0)
				CriminalHideout.Establish(normal, Mathf.Clamp(from.Whole("criminalRoom"), 0, InteriorRooms.Count - 1));
			InteriorRoom.Load(InteriorRooms, from, game);
			Citizens.Jobs.Staff.Load(this, from);
			LoadCondition(from);
			ResumeWork(from);
			if (from.Flag("repairing") && Health < MaxHealth)
				repair = BuildingRepair.Begin(this);
			if (from.Flag("burning"))
				StartFire();
			Sale?.Load(from);
			if (from.Flag("abandoned"))
				TryAbandon();
			RefreshActions();
			RefreshCondition();
		}

		/// <summary>Everything that makes this building more than its prefab, apart from the levels of its rooms.</summary>
		private protected virtual void SaveUpgrades(SavedValues to) { }
		private protected virtual void LoadUpgrades(SavedValues from) { }

		/// <summary>Upgrades that were under way. They are paid already.</summary>
		private protected virtual void ResumeWork(SavedValues from) { }

		private protected virtual float ExtraHealthIn(SavedValues from) => from.Number("extraHealth");

		void LoadCondition(SavedValues from)
		{
			Wealth.Load(from);
			MaxHealth = plainMaxHealth + ExtraHealthIn(from);
			Health = TakesDamage ? Mathf.Clamp(from.Number("health", MaxHealth), 1f, MaxHealth) : MaxHealth;
			SettleRooms();
			roomDamage.Resume(from.Numbers("losses"), MaxHealth);
			SettleRooms();
			if (Health < MaxHealth && cracks == null)
				cracks = FacadeCracks.Follow(this);
		}
	}
}
