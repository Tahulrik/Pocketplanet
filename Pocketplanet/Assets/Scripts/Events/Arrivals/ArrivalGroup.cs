using System.Collections.Generic;

/// <summary>Buildings that take turns turning up. One of each can stand at a time.</summary>
internal sealed class ArrivalGroup
{
    internal static readonly ArrivalGroup Robot = new(Jingle.Robot, 0f,
        new Arrival("RobotHangar", "A giant robot has appeared", "Tap to take a look"));

    internal static readonly ArrivalGroup CleanPlants = new(Jingle.CleanPlant, 20f,
        new Arrival("SolarFarm", "A solar farm has appeared", "Tap to take a look"),
        new Arrival("WindFarm", "A wind farm has appeared", "Tap to take a look"),
        new Arrival("SpringWaterworks", "A spring waterworks has appeared", "Tap to take a look"));

    internal static readonly ArrivalGroup Attractions = new(Jingle.Attraction, 12f,
        new Arrival("Casino", "A casino has opened", "Tap to take a look"),
        new Arrival("Zoo", "A zoo has opened", "Tap to take a look"),
        new Arrival("ThemePark", "A theme park has opened", "Tap to take a look"),
        new Arrival("GardenPyramid", "A garden pyramid has appeared", "Tap to take a look"),
        new Arrival("StarObservatory", "A star observatory has appeared", "Tap to take a look"));

    internal static readonly ArrivalGroup Circus = new(Jingle.Circus, 25f,
        new Arrival("Circus", "The circus is in town", "Tap to take a look"));

    internal static readonly ArrivalGroup CleanFactories = new(Jingle.CleanFactory, 25f,
        new Arrival("CleanFactory", "A clean factory has appeared", "Tap to take a look"));

    internal static readonly ArrivalGroup TimeTraveler = new(Jingle.Traveler, 30f,
        new Arrival("TimeMachine", "A time traveler is visiting", "Tap to take a look"));

    internal static readonly ArrivalGroup Aliens = new(Jingle.Visitors, 25f,
        new Arrival("AlienShip", "Visitors from space", "Four explorers have made their home in the sky"));

    internal static readonly ArrivalGroup Villain = new(Jingle.Villain, 0f,
        new Arrival("VillainLair", "A strange lair has appeared", "Block Luthor is among us"));

    internal static readonly ArrivalGroup Raid = new(Jingle.Raid, 50f,
        new Arrival("Raider", "Hostile UFO", "Heroes and fighter jets can drive it off"));

    internal static readonly IReadOnlyList<ArrivalGroup> Timed = new[] { CleanPlants, Attractions, Circus, CleanFactories, TimeTraveler, Aliens, Raid };

    /// <summary>How long it takes until one of them turns up, on average and while the game is played.</summary>
    internal float Minutes { get; }
    internal Jingle Sound { get; }
    internal IReadOnlyList<Arrival> Members { get; }

    ArrivalGroup(Jingle sound, float minutes, params Arrival[] members)
    {
        Sound = sound;
        Minutes = minutes;
        Members = members;
    }
}
