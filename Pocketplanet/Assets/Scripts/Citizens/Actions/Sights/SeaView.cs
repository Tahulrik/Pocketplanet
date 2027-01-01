namespace Citizens.Actions
{
	internal sealed class SeaView : Attraction
	{
		internal SeaView(float arc) => Arc = arc;

		internal override bool IsThere => Reach.Land.IsSea(Arc);
		internal override float Arc { get; }
	}
}
