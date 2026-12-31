namespace Buildings
{
	public enum RoomBenefit { Comfort, Happiness, Sales, Reserves, Durability, Protection, Capacity, Chairs, Guests, Stock, CleanAir, Places, Crew, Water }

	public partial class InteriorRoom
	{
		public const int Price = 1;
		public const int MaxLevel = 3;
		const float SecondsPerLevel = 6f;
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
		public virtual string LockReason => null;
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
		public float WorkNeeded => Level * SecondsPerLevel;
		public bool IsUnderConstruction { get; private set; }
		public float Progress => IsUnderConstruction ? worked / WorkNeeded : 0;
		protected virtual bool IsGone => false;

		internal void Close()
		{
			closed = true;
			IsUnderConstruction = false;
		}

		public bool TryUpgrade(GameHandler game)
		{
			if (closed || IsUnderConstruction || LockReason != null || Complete || game == null || game.gamePoints < Price)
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
			worked += seconds;
			if (worked >= WorkNeeded)
				FinishWork();
		}

		public void FinishWork()
		{
			if (!IsUnderConstruction)
				return;
			IsUnderConstruction = false;
			Level++;
			ApplyUpgrade();
		}

		protected virtual void ApplyUpgrade() { }
	}
}
