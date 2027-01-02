using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>One window for each seat, showing the face of whoever sits there in an astronaut helmet.</summary>
	internal sealed class SpaceplaneWindows
	{
		const float FigureSize = .92f;
		const float HeadHeight = .094f;
		const int PerRow = 2;
		// Measured from the middle of the plane's tail, the lower row first.
		static readonly Vector2[] Middles = { new(-.065f, .17f), new(.065f, .17f), new(-.065f, .31f), new(.065f, .31f) };

		sealed class Seated
		{
			public CitizenBehaviour Person;
			public MiniFigure Figure;
			public SpriteRenderer Helmet;
		}

		readonly Seated[] seats = new Seated[Middles.Length];
		readonly Transform plane;
		readonly RowDepthStyle style;
		readonly int lowerOrder;
		readonly int upperOrder;
		Color tint = Color.white;

		internal SpaceplaneWindows(Transform plane, RowDepthStyle style, int lowerOrder, int upperOrder, int helmetOrder)
		{
			this.plane = plane;
			this.style = style;
			this.lowerOrder = lowerOrder;
			this.upperOrder = upperOrder;
			for (int seat = 0; seat < seats.Length; seat++)
				seats[seat] = new Seated { Helmet = AddHelmet(Middles[seat], helmetOrder) };
		}

		internal void Seat(IReadOnlyList<CitizenBehaviour> riders)
		{
			for (int seat = 0; seat < seats.Length; seat++)
				Fill(seat, seat < riders.Count ? riders[seat] : null);
		}

		internal void Clear()
		{
			for (int seat = 0; seat < seats.Length; seat++)
				Fill(seat, null);
		}

		internal void Tint(Color shade)
		{
			tint = shade;
			foreach (var seat in seats)
			{
				seat.Helmet.color = shade;
				seat.Figure?.Tint(shade);
			}
		}

		void Fill(int index, CitizenBehaviour person)
		{
			var seat = seats[index];
			if (ReferenceEquals(seat.Person, person))
				return;
			seat.Figure?.Remove();
			seat.Figure = null;
			seat.Person = person;
			seat.Helmet.enabled = person != null;
			if (person == null)
				return;
			seat.Figure = new MiniFigure(plane, person.gameObject, "Astronaut", index < PerRow ? lowerOrder : upperOrder, style);
			seat.Figure.Root.localPosition = Middles[index] + Vector2.down * HeadHeight;
			seat.Figure.Root.localScale = Vector3.one * FigureSize;
			seat.Figure.Tint(tint);
			seat.Figure.Show(true);
		}

		SpriteRenderer AddHelmet(Vector2 middle, int order)
		{
			var helmet = new GameObject("Helmet").AddComponent<SpriteRenderer>();
			helmet.gameObject.layer = plane.gameObject.layer;
			helmet.transform.SetParent(plane, false);
			helmet.transform.localPosition = middle;
			helmet.sprite = SiloParts.Art("Helmet");
			helmet.sortingOrder = order;
			helmet.enabled = false;
			return helmet;
		}
	}
}
