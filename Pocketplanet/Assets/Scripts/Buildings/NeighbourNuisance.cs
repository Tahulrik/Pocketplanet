using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>How much the factories and plants around a home spoil the mood there. Only the worst one counts.</summary>
	internal static class NeighbourNuisance
	{
		const float Distance = 4f;
		static readonly List<IBadNeighbour> neighbours = new();

		internal static void Register(IBadNeighbour neighbour) => neighbours.Add(neighbour);
		internal static void Unregister(IBadNeighbour neighbour) => neighbours.Remove(neighbour);

		internal static int At(Building home) => Reach.Land == null ? 0 : At(Reach.ArcOf(home));

		internal static int At(float arc, IBadNeighbour except = null)
		{
			int worst = 0;
			foreach (var neighbour in neighbours)
				if (neighbour != except && neighbour.Nuisance > worst && neighbour.Running && IsNear(arc, Reach.ArcOf((Component)neighbour)))
					worst = neighbour.Nuisance;
			return worst;
		}

		/// <summary>How much worse a home would get with this building over there.</summary>
		internal static int ExtraAt(float homeArc, IBadNeighbour neighbour, float arc) =>
			IsNear(homeArc, arc) ? Mathf.Max(0, neighbour.Nuisance - At(homeArc, neighbour)) : 0;

		internal static ArcRange Around(float arc) => Reach.Land.Within(arc, Distance);

		static bool IsNear(float homeArc, float arc) => Reach.Land.Walk(homeArc, arc) <= Distance;
	}
}
