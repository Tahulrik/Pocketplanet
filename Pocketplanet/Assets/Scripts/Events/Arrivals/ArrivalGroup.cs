using System.Collections.Generic;

/// <summary>Buildings that take turns turning up. One of each can stand at a time.</summary>
internal sealed class ArrivalGroup
{
    internal static readonly ArrivalGroup Robot = new(25f,
        new Arrival("RobotHangar", "A giant robot has appeared", "It fights Blockzilla. Tap to see it"));

    internal static readonly ArrivalGroup CleanPlants = new(20f,
        new Arrival("SolarFarm", "A solar farm has appeared", "Clean power for the whole city. Tap to see it"),
        new Arrival("WindFarm", "A wind farm has appeared", "Clean power for the whole city. Tap to see it"),
        new Arrival("SpringWaterworks", "A spring waterworks has appeared", "Clean water for the whole city. Tap to see it"));

    internal static readonly ArrivalGroup Attractions = new(12f,
        new Arrival("Casino", "A casino has opened", "Special guests come for it. Tap to see it"),
        new Arrival("Zoo", "A zoo has opened", "Special guests come for it. Tap to see it"),
        new Arrival("ThemePark", "A theme park has opened", "Special guests come for it. Tap to see it"),
        new Arrival("GardenPyramid", "A garden pyramid has appeared", "Special guests come for it. Tap to see it"),
        new Arrival("StarObservatory", "A star observatory has appeared", "Special guests come for it. Tap to see it"));

    internal static readonly ArrivalGroup Circus = new(25f,
        new Arrival("Circus", "The circus is in town", "Its artists make people happy. Tap to see it"));

    internal static readonly ArrivalGroup CleanFactories = new(25f,
        new Arrival("CleanFactory", "A clean factory has appeared", "Supplies shops without the smoke. Tap to see it"));

    internal static readonly ArrivalGroup TimeTraveler = new(30f,
        new Arrival("TimeMachine", "A time traveler is visiting", "Turns back time when a building is destroyed"));

    internal static readonly IReadOnlyList<ArrivalGroup> All = new[] { Robot, CleanPlants, Attractions, Circus, CleanFactories, TimeTraveler };

    /// <summary>How long it takes until one of them turns up, on average and while the game is played.</summary>
    internal float Minutes { get; }
    internal IReadOnlyList<Arrival> Members { get; }

    ArrivalGroup(float minutes, params Arrival[] members)
    {
        Minutes = minutes;
        Members = members;
    }
}
