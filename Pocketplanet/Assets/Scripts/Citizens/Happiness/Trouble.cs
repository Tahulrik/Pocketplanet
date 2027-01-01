namespace Citizens
{
	/// <summary>One lasting problem of one person. It costs happiness when it begins or gets worse, and not for going on.</summary>
	internal struct Trouble
	{
		float better;

		internal Trouble(int felt, float better)
		{
			Felt = felt;
			this.better = better;
		}

		/// <summary>How bad it was when it last cost happiness.</summary>
		internal int Felt { get; private set; }
		/// <summary>For how long it has been better than that.</summary>
		internal float Better => better;

		/// <summary>How much happiness it costs now.</summary>
		internal int Notice(int level, float seconds)
		{
			better = level < Felt ? better + seconds : 0f;
			if (level < Felt && better < HappinessRules.SecondsToGetOverIt)
				return 0;
			int lost = level > Felt ? level - Felt : 0;
			Felt = level;
			better = 0f;
			return lost;
		}
	}
}
