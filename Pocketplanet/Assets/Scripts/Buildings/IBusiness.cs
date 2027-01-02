namespace Buildings
{
	/// <summary>A building that somebody can buy and run down.</summary>
	internal interface IBusiness
	{
		/// <summary>Takes its highest level away for good. False when it is down to its first.</summary>
		bool TryLoseLevel();
	}
}
