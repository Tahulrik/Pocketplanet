using System.Collections.Generic;
using UnityEngine;

namespace Buildings
{
	internal static class ExhibitArt
	{
		const int Frames = 8;
		static readonly Dictionary<Exhibit, Sprite[]> cache = new();

		internal static string Title(Exhibit exhibit) => exhibit switch
		{
			Exhibit.Empty => "Add attraction",
			Exhibit.FerrisWheel => "Ferris wheel",
			Exhibit.PolarBears => "Polar bears",
			Exhibit.PirateShip => "Pirate ship",
			Exhibit.DropTower => "Drop tower",
			Exhibit.BumperCars => "Bumper cars",
			Exhibit.HauntedHouse => "Haunted house",
			Exhibit.LogFlume => "Log flume",
			Exhibit.Coaster => "Rollercoaster",
			_ => exhibit.ToString()
		};

		internal static Sprite[] Load(Exhibit exhibit)
		{
			if (cache.TryGetValue(exhibit, out var frames) && frames[0])
				return frames;
			frames = new Sprite[Frames];
			for (int i = 0; i < Frames; i++)
				frames[i] = Resources.Load<Sprite>($"Parks/{exhibit}{i}");
			return cache[exhibit] = frames;
		}

		internal static int Frame(Exhibit exhibit) =>
			Mathf.FloorToInt(Time.time * ((int)exhibit < (int)Exhibit.FerrisWheel ? 2f : 5f)) % Frames;
	}
}
