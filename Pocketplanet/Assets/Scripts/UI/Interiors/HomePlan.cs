using System.Collections.Generic;
using System.Linq;
using Buildings;
using UnityEngine;

/// <summary>Puts a home on two storeys of its front, half of its rooms on each. A room gets whole windows.</summary>
internal static class HomePlan
{
	const float PixelsPerUnit = 1000;
	const float FlatsSill = 280;
	const float FlatsFloor = 30;
	const float HouseFloor = 20;
	const float Slab = 10;
	const float Wall = 10;
	const float OuterWall = 25;
	const float DoorTrim = 30;

	public static IReadOnlyList<Rect> Create(FacadeMap front, int rooms)
	{
		var door = Pixels(front.Door);
		var storeys = front.Windows.Select(Pixels).GroupBy(window => Mathf.Round(window.yMin)).OrderBy(storey => storey.Key).ToList();
		bool flats = storeys.Any(storey => storey.Key == FlatsSill);
		var lived = flats ? storeys.Where(storey => storey.Key >= FlatsSill).Take(2) : storeys.Skip(storeys.Count - 2);
		float height = Mathf.Min(140, storeys[^1].Key - storeys[^2].Key - Slab);
		if (rooms == 2 && !flats)
			return Starter(storeys[0].ToList(), storeys[1].ToList(), door);
		var plan = new List<Rect>();
		foreach (var storey in lived.Reverse())
		{
			float floor = storey.Key - (flats ? FlatsFloor : HouseFloor);
			foreach (var (left, right) in Divide(storey.ToList(), rooms / 2, floor < door.yMax ? door : null, plan.Count == 0))
				plan.Add(Rect.MinMaxRect(left, floor, right, floor + height));
		}
		return plan;
	}

	static Rect[] Starter(List<Rect> street, List<Rect> upper, Rect door)
	{
		var right = street.Where(window => window.xMin >= door.xMax).ToList();
		return new[]
		{
			Rect.MinMaxRect(upper[0].xMin - OuterWall, 240, upper[^1].xMax + OuterWall, 380),
			Rect.MinMaxRect(door.xMax + DoorTrim, 30, right[^1].xMax + OuterWall, 230)
		};
	}

	static IEnumerable<(float Left, float Right)> Divide(List<Rect> windows, int rooms, Rect? door, bool widestLast)
	{
		if (door is not { } way)
			return Share(windows, rooms, windows[0].xMin - OuterWall, windows[^1].xMax + OuterWall, widestLast);
		var left = windows.Where(window => window.xMax <= way.xMin).ToList();
		var right = windows.Where(window => window.xMin >= way.xMax).ToList();
		int rest = rooms * left.Count / windows.Count;
		return Share(left, rest, left[0].xMin - OuterWall, way.xMin - DoorTrim, widestLast)
			.Concat(Share(right, rooms - rest, way.xMax + DoorTrim, right[^1].xMax + OuterWall, widestLast));
	}

	// Windows that don't divide evenly go to the rooms at one end.
	static IEnumerable<(float Left, float Right)> Share(List<Rect> windows, int rooms, float from, float to, bool widestLast)
	{
		int first = 0;
		for (int room = 0; room < rooms; room++)
		{
			int turn = widestLast ? room : rooms - 1 - room;
			int next = first + (windows.Count + turn) / rooms;
			float left = first == 0 ? from : Between(windows, first) + Wall / 2;
			float right = next == windows.Count ? to : Between(windows, next) - Wall / 2;
			yield return (left, right);
			first = next;
		}
	}

	static float Between(List<Rect> windows, int second) => (windows[second - 1].xMax + windows[second].xMin) / 2;

	static Rect Pixels(Rect units) => new(units.position * PixelsPerUnit, units.size * PixelsPerUnit);
}
