namespace Buildings
{
	/// <summary>Building, upgrading or repairing that takes time.</summary>
	internal interface IWorkInProgress
	{
		/// <summary>From 0 to 1.</summary>
		float Progress { get; }
		float SecondsLeft { get; }
	}
}
