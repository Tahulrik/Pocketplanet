using System;
using System.Collections.Generic;

/// <summary>Something that otherwise only happens by itself. In god mode a tap on its card in the events menu starts it.</summary>
internal sealed class GodModeEvent
{
	/// <summary>A new event only needs a line here. Icon is a file in Resources/Icons.</summary>
	internal static readonly IReadOnlyList<GodModeEvent> All = new GodModeEvent[]
	{
		new("Rainbow", "Rainbow", "Shines where you look", () => Of<RainbowSky>().ShowInView()),
		new("Thunderstorm", "Storm", "Gathers where you look", () => Of<AirAccidents>().SummonStorm()),
		new("Bird strike", "Birds", "Hits the next plane in the air", () => Of<AirAccidents>().SummonBirds()),
		new("Solar flare", "Flare", () => Summon(OrbitalEvent.SolarFlare)),
		new("Space debris", "Debris", () => Summon(OrbitalEvent.SpaceDebris)),
		new("Giant robot", "Robot", "Turns up somewhere on the planet", () => BuildingArrival.Summon(ArrivalGroup.Robot)),
		new("Clean plant", "Power", "Turns up somewhere on the planet", () => BuildingArrival.Summon(ArrivalGroup.CleanPlants)),
		new("Clean factory", "Factory", "Turns up somewhere on the planet", () => BuildingArrival.Summon(ArrivalGroup.CleanFactories)),
		new("Attraction", "Attraction", "Turns up somewhere on the planet", () => BuildingArrival.Summon(ArrivalGroup.Attractions)),
		new("Traveling circus", "Attraction", "Turns up somewhere on the planet", () => BuildingArrival.Summon(ArrivalGroup.Circus)),
		new("Time traveler", "Guest", "Turns up somewhere on the planet", () => BuildingArrival.Summon(ArrivalGroup.TimeTraveler)),
		new("Special guest", "Guest", "Comes to a resort with a free suite", GuestArrival.Summon),
	};

	readonly Func<string> start;

	internal string Name { get; }
	internal string Icon { get; }

	GodModeEvent(string name, string icon, string detail, Action start)
		: this(name, icon, () => { start(); return detail; }) { }

	GodModeEvent(string name, string icon, Func<string> start)
	{
		Name = name;
		Icon = icon;
		this.start = start;
	}

	internal string Start() => start();

	static string Summon(OrbitalEvent kind) =>
		PlanetDistricts.Current?.Orbit.Hazards.Summon(kind) ?? "Orbit unavailable";

	static T Of<T>() => GameHandler.Instance.GetComponent<T>();
}
