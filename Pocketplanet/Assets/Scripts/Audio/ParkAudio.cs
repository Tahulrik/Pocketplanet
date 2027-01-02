using Buildings;
using UnityEngine;

internal static class ParkAudio
{
	static CityCue? Sound(Exhibit exhibit, int frame) => (exhibit, frame) switch
	{
		(Exhibit.Giraffes, 5) => CityCue.Giraffe,
		(Exhibit.Elephants, 3) => CityCue.Elephant,
		(Exhibit.Penguins, 1) => CityCue.ZooPenguins,
		(Exhibit.Lions, 6) => CityCue.Lion,
		(Exhibit.Monkeys, 2) => CityCue.Monkey,
		(Exhibit.Crocodiles, 4) => CityCue.Crocodile,
		(Exhibit.PolarBears, 2) => CityCue.PolarBear,
		(Exhibit.Flamingos or Exhibit.LogFlume, 4) => CityCue.Cascade,
		(Exhibit.FerrisWheel or Exhibit.Carousel, 0) => CityCue.RideBell,
		(Exhibit.Coaster, 2) => CityCue.Coaster,
		(Exhibit.DropTower or Exhibit.PirateShip, 5) => CityCue.CoasterLift,
		(Exhibit.BumperCars, 3) => CityCue.Brake,
		(Exhibit.HauntedHouse, 7) => CityCue.Door,
		_ => null
	};

	internal static void Frame(ParkBuilding park, Exhibit exhibit, int frame, Vector3 position)
	{
		if (Sound(exhibit, frame) is { } cue)
			Outside(park, cue, position, 12);
	}

	internal static void Inside(ParkBuilding park, Exhibit exhibit, int frame, float pan)
	{
		if (HouseInterior.InPark && Sound(exhibit, frame) is { } cue && park.TakesVisitors)
			CityAudio.Current?.InPark(cue, pan);
	}

	internal static void Outside(AttractionBuilding park, CityCue cue, Vector3 position, float interval)
	{
		if (CityAudio.Current is { SurfaceAudible: true } audio && !CityInterior.IsOpen && Time.timeScale > 0 && park && park.TakesVisitors)
			audio.At(cue, position, .16f, interval);
	}
}
