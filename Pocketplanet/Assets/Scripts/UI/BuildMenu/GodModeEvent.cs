using System;
using System.Collections.Generic;

/// <summary>Something that otherwise only happens by itself. In god mode a tap on its card in the events menu starts it.</summary>
internal sealed class GodModeEvent
{
	/// <summary>A new event only needs a line here. The symbol comes from BuildingIcons.</summary>
	internal static readonly IReadOnlyList<GodModeEvent> All = new GodModeEvent[]
	{
		new("Rainbow", "Rainbow", "Shines where you look", () => Of<RainbowSky>().ShowInView()),
		new("Thunderstorm", "Storm", "Gathers where you look", () => Of<AirAccidents>().SummonStorm()),
		new("Bird strike", "Birds", "Trouble in the sky", () => Of<AirAccidents>().SummonBirds()),
		new("Solar flare", "Flare", () => Summon(OrbitalEvent.SolarFlare)),
		new("Space debris", "Debris", () => Summon(OrbitalEvent.SpaceDebris)),
		new("Alien visit", "Alien", "Two friendly explorers", () => BuildingArrival.Summon(ArrivalGroup.Aliens)),
		new("UFO raid", "Alien", "Abductions and laser fire", () => BuildingArrival.Summon(ArrivalGroup.Raid)),
		new("Zombie", "Zombie", () => StreetEvents.Summon(false)),
		new("Severe outbreak", "Zombie", () => StreetEvents.Summon(true)),
		new("Werewolf", "Wolf", StreetEvents.Moonrise),
		new("Fireworks", "Fireworks", "Start where you look", () => Of<FireworkNights>().Summon(goesWrong: false)),
		new("Bad fireworks", "Fireworks", "Can set two buildings on fire", () => Of<FireworkNights>().Summon(goesWrong: true)),
		new("Giant robot", "Robot", "Random location", () => BuildingArrival.Summon(ArrivalGroup.Robot)),
		new("Clean plant", "Power", "Random location", () => BuildingArrival.Summon(ArrivalGroup.CleanPlants)),
		new("Clean factory", "Factory", "Random location", () => BuildingArrival.Summon(ArrivalGroup.CleanFactories)),
		new("Attraction", "Attraction", "Random location", () => BuildingArrival.Summon(ArrivalGroup.Attractions)),
		new("Traveling circus", "Attraction", "Random location", () => BuildingArrival.Summon(ArrivalGroup.Circus)),
		new("Time traveler", "TimeMachine", "Random location", () => BuildingArrival.Summon(ArrivalGroup.TimeTraveler)),
		new("Special guest", "Guest", "Resort visitor", GuestArrival.Summon),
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
