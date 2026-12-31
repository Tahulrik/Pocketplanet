using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// Small copies of the people who are here right now. Whoever isn't placed in a round has left.
	internal sealed class FigureCrowd
	{
		sealed class Member
		{
			public MiniFigure Figure;
			public bool IsHere;
		}

		readonly Dictionary<CitizenBehaviour, Member> members = new();
		readonly List<CitizenBehaviour> gone = new();
		readonly Transform ground;
		readonly RowDepthStyle style;
		readonly int order;

		public FigureCrowd(Transform ground, RowDepthStyle style, int order)
		{
			this.ground = ground;
			this.style = style;
			this.order = order;
		}

		public void Begin()
		{
			foreach (var member in members.Values)
				member.IsHere = false;
		}

		public void Place(CitizenBehaviour person, Vector2 feet)
		{
			if (!members.TryGetValue(person, out var member))
			{
				member = new Member { Figure = new MiniFigure(ground, person.gameObject, "Passenger", order, style) };
				member.Figure.Show(true);
				members.Add(person, member);
			}
			member.IsHere = true;
			member.Figure.Root.localPosition = feet;
		}

		public void Finish()
		{
			gone.Clear();
			foreach (var pair in members)
				if (!pair.Value.IsHere)
					gone.Add(pair.Key);
			foreach (var person in gone)
			{
				members[person].Figure.Remove();
				members.Remove(person);
			}
		}
	}
}
