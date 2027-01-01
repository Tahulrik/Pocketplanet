namespace Buildings
{
	internal enum EffectKind { Wealth, Happiness, Goods, Cover, Food }

	/// <summary>What one building would do to another: an icon for the kind and a short amount.</summary>
	internal readonly struct BuildingEffect
	{
		public const string None = "None";

		/// <summary>Null for the building that is being placed.</summary>
		public readonly Building Target;
		public readonly EffectKind Kind;
		public readonly string Amount;
		public readonly bool IsGood;
		readonly string undone;

		public BuildingEffect(Building target, EffectKind kind, string amount, bool isGood, string undone = null)
		{
			Target = target;
			Kind = kind;
			Amount = amount;
			IsGood = isGood;
			this.undone = undone;
		}

		/// <summary>What the target gets when the building that did this goes away, if that is worth telling.</summary>
		public BuildingEffect? Undone => undone == null ? null : new BuildingEffect(Target, Kind, undone, !IsGood);

		/// <summary>Such as "++".</summary>
		public static BuildingEffect Graded(Building target, EffectKind kind, int strength, string undone = null) =>
			new(target, kind, new string('+', strength), true, undone ?? new string('−', strength));
	}
}
