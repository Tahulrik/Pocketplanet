namespace Buildings
{
	internal enum EffectKind { Wealth, Happiness, Goods, Cover, Food }

	/// <summary>What one building would do to another, in a few words.</summary>
	internal readonly struct BuildingEffect
	{
		/// <summary>Null for the building that is being placed.</summary>
		public readonly Building Target;
		public readonly EffectKind Kind;
		public readonly string Label;
		public readonly bool IsGood;
		readonly string undone;

		public BuildingEffect(Building target, EffectKind kind, string label, bool isGood, string undone = null)
		{
			Target = target;
			Kind = kind;
			Label = label;
			IsGood = isGood;
			this.undone = undone;
		}

		/// <summary>What the target gets when the building that did this goes away, if that is worth telling.</summary>
		public BuildingEffect? Undone => undone == null ? null : new BuildingEffect(Target, Kind, undone, !IsGood);

		/// <summary>Such as "Wealth ++".</summary>
		public static BuildingEffect Graded(Building target, EffectKind kind, string what, int strength, string undone = null) =>
			new(target, kind, $"{what} {new string('+', strength)}", true, undone ?? $"{what} {new string('−', strength)}");
	}
}
