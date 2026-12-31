using PocketPlanet.Planet;

namespace Citizens
{
	/// <summary>Something that carries people between its stops: the subway, a ship or a plane.</summary>
	internal interface ITransitCarrier
	{
		TransitNetwork Network { get; }
		/// <summary>False when that trip can't be made any more.</summary>
		bool Board(CitizenBehaviour person, TravelPlan plan);
	}
}
