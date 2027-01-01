namespace Buildings
{
	public enum RoomBenefit { Comfort, Happiness, Sales, Reserves, Durability, Protection, Capacity, Chairs, Guests, Stock, CleanAir, Places, Crew, Water, Firepower }

	public partial class InteriorRoom
	{
		public const int Price = 1;
		public const int MaxLevel = 3;
		readonly string[] upgrades;
		readonly int[] bonuses;

		public int Index { get; }
		public string Name { get; }
		public string Activity { get; }
		public RoomBenefit Benefit { get; }
		public int Level { get; protected set; } = 1;
		public bool Complete => Level == MaxLevel;
		public int Bonus => bonuses[Level - 1];
		protected int Increase => Bonus - bonuses[Level - 2];
		public int NextBonus => Complete ? Bonus : bonuses[Level];
		/// <summary>Why this room is not in use yet.</summary>
		public virtual string LockReason => null;
		/// <summary>Why it can't get its next level now.</summary>
		public virtual string UpgradeLock => LockReason;
		public string UpgradeName => upgrades[Complete ? Level - 2 : Level - 1];

		internal InteriorRoom(int index, string name, string activity, RoomBenefit benefit,
			string first, int firstBonus, string second, int secondBonus)
		{
			Index = index;
			Name = name;
			Activity = activity;
			Benefit = benefit;
			upgrades = new[] { first, second };
			bonuses = new[] { 0, firstBonus, secondBonus };
		}

		bool closed;
		float worked;
		float firstWork;
		public float WorkNeeded => IsPlanned ? firstWork : WorkTimes.ForRoomAfter(Level);
		public bool IsUnderConstruction { get; private set; }
		public float Progress => IsUnderConstruction ? worked / WorkNeeded : 0;
		public float SecondsLeft => IsUnderConstruction ? (WorkNeeded - worked) / WorkTimes.Pace(WorkNeeded) : 0;
		protected virtual bool IsGone => false;

		internal void Close()
		{
			closed = true;
			IsUnderConstruction = false;
		}

		public bool TryUpgrade(GameHandler game)
		{
			if (closed || IsUnderConstruction || UpgradeLock != null || Complete || game == null || game.gamePoints < Price)
				return false;
			IsUnderConstruction = true;
			worked = 0;
			RoomWorks.Begin(game, this);
			game.SpendGamePoint(Price);
			return true;
		}

		internal void Work(float seconds)
		{
			if (IsGone)
				Close();
			if (!IsUnderConstruction)
				return;
			worked += seconds * WorkTimes.Pace(WorkNeeded);
			if (worked >= WorkNeeded)
				FinishWork();
		}

		/// <summary>It comes with a building that is not there yet, and so takes no upgrade.</summary>
		public bool IsPlanned => firstWork > 0;

		internal void PlanWork(float seconds) => firstWork = seconds;

		internal void WorkedFor(float seconds)
		{
			worked = seconds;
			IsUnderConstruction = worked < firstWork;
		}

		public void FinishWork()
		{
			if (!IsUnderConstruction)
				return;
			IsUnderConstruction = false;
			Level++;
			ApplyUpgrade();
		}

		protected void StopWork() => IsUnderConstruction = false;

		protected virtual void ApplyUpgrade() { }
	}
}
