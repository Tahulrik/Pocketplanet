using System.Collections.Generic;
using UnityEngine;

namespace Buildings
{
	internal sealed class AbandonedLots
	{
		const float Radius = 2.5f;
		public const int Penalty = 10;
		readonly HashSet<Building> lots = new();

		public void Add(Building building) => lots.Add(building);
		public void Remove(Building building) => lots.Remove(building);

		public int Unhappiness(Vector2 position)
		{
			int total = 0;
			foreach (var lot in lots)
				if (lot != null && lot.isActiveAndEnabled &&
					((Vector2)lot.transform.position - position).sqrMagnitude <= Radius * Radius)
					total += Penalty;
			return total;
		}
	}
}
