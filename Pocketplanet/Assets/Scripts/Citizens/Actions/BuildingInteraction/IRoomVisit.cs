using Buildings;

namespace Citizens.Actions
{
	/// <summary>A visit to a certain room. There is none until they are inside.</summary>
	internal interface IRoomVisit
	{
		InteriorRoom Room { get; }
	}
}
