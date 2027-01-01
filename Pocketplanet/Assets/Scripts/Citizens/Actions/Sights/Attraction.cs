namespace Citizens.Actions
{
	/// <summary>Something people like to look at.</summary>
	internal abstract class Attraction
	{
		internal abstract bool IsThere { get; }
		internal abstract float Arc { get; }
		/// <summary>People raise their eyes to it.</summary>
		internal virtual bool IsHigh => false;
		/// <summary>It is seen from wherever they are.</summary>
		internal virtual bool IsFarAway => false;
	}
}
