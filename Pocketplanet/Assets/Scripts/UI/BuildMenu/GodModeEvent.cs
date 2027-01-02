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
		new("Fireworks", "Fireworks", "Start where you look", () => Of<FireworkNights>().Summon(goesWrong: false)),
		new("Bad fireworks", "Fireworks", "No fires in god mode", () => Of<FireworkNights>().Summon(goesWrong: true)),
		new("Giant robot", "Robot", "Random location", () => BuildingArrival.Summon(ArrivalGroup.Robot)),
		new("Clean plant", "Power", "Random location", () => BuildingArrival.Summon(ArrivalGroup.CleanPlants)),
		new("Clean factory", "Factory", "Random location", () => BuildingArrival.Summon(ArrivalGroup.CleanFactories)),
		new("Attraction", "Attraction", "Random location", () => BuildingArrival.Summon(ArrivalGroup.Attractions)),
		new("Traveling circus", "Attraction", "Random location", () => BuildingArrival.Summon(ArrivalGroup.Circus)),
		new("Time traveler", "TimeMachine", "Random location", () => BuildingArrival.Summon(ArrivalGroup.TimeTraveler)),
		new("Special guest", "Guest", "Resort visitor", GuestArrival.Summon),
	};

	readonly Action start;

	internal string Name { get; }
	internal string Icon { get; }
	internal string Detail { get; }

	GodModeEvent(string name, string icon, string detail, Action start)
	{
		Name = name;
		Icon = icon;
		Detail = detail;
		this.start = start;
	}

	internal void Start() => start();

	static T Of<T>() => GameHandler.Instance.GetComponent<T>();
}
