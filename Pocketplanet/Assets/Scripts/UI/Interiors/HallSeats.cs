using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static HouseWidgets;

/// <summary>One seat for each place in a waiting room. People keep theirs until they board.</summary>
internal sealed class HallSeats
{
	const float Span = 590f;
	const float SeatSize = 84f;
	const float SittingHeight = 26f;
	const float BodyScale = .8f;
	static readonly Color Frame = new Color32(22, 96, 96, 255);
	static readonly Color Cushion = new Color32(61, 166, 110, 255);

	readonly Vector2[] seats;
	readonly GameObject[] taken;

	internal HallSeats(Transform floor, int places)
	{
		seats = new Vector2[places];
		taken = new GameObject[places];
		int columns = (places + 1) / 2;
		for (int i = 0; i < places; i++)
		{
			float x = ((i % columns + .5f) / columns - .5f) * Span;
			seats[i] = new Vector2(x, i < columns ? 0f : -94f);
			Draw(floor, seats[i]);
		}
	}

	internal void Release(ICollection<GameObject> present)
	{
		for (int i = 0; i < taken.Length; i++)
			if (taken[i] == null || !present.Contains(taken[i]))
				taken[i] = null;
	}

	internal void Seat(RectTransform portrait, GameObject person)
	{
		int seat = System.Array.IndexOf(taken, person);
		if (seat < 0)
			seat = System.Array.IndexOf(taken, null);
		if (seat < 0)
			return;
		taken[seat] = person;
		portrait.anchoredPosition = seats[seat] + Vector2.up * SittingHeight;
		portrait.localScale = Vector3.one * BodyScale;
	}

	static void Draw(Transform floor, Vector2 at)
	{
		Panel(floor, "Seat back", at.x, at.y, SeatSize, 46, Frame);
		Panel(floor, "Cushion", at.x, at.y + 2, SeatSize - 12, 32, Cushion);
		Panel(floor, "Seat", at.x, at.y - 28, SeatSize, 14, Ink);
		foreach (int side in new[] { -1, 1 })
			Panel(floor, "Leg", at.x + side * (SeatSize / 2 - 8), at.y - 41, 6, 14, Ink);
	}
}
