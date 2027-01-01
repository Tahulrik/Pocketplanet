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
		new("Giant robot", "Robot", "Turns up somewhere on the planet", RobotArrival.Summon),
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
