using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Makes a running train something the player can select and follow. It moves with the train it stands for.</summary>
// After the subway has moved its trains, before the camera follows.
[DefaultExecutionOrder(100)]
internal sealed class Train : MonoBehaviour, IBuried
{
    const float Height = SubwayCarriage.Height / 1000;
    static readonly Dictionary<TransitTrain, Train> all = new();
    TransitTrain running;
    Subway subway;
    PlanetFrame frame;

    public PlanetCoord Foot => new(running.Arc, -Depth - Height / 2);
    public Vector2 Size => new(LengthOf(running), Height);
    public int ActionState => 0;
    public ArchShape MenuShape => ArchShape.Circle;
    float Depth => DepthOf(running);

    static float DepthOf(TransitTrain train) => train.Direction > 0 ? SubwayMap.UpperTrack : SubwayMap.LowerTrack;

    static float LengthOf(TransitTrain train) =>
        train.Carriages * SubwayCarriage.WidthFor(train.Seats.Count / train.Carriages) / 1000;

    /// <summary>The train at a place underground, or null.</summary>
    internal static Train At(PlanetCoord place, Subway subway, PlanetFrame frame)
    {
        foreach (var train in subway.Network.Trains)
        {
            float length = LengthOf(train) * frame.Radius / (frame.Radius - DepthOf(train));
            if (Mathf.Abs(place.Height + DepthOf(train)) <= Height * .7f
                && ArcRange.Distance(place.Arc, train.Arc, frame.Circumference) <= length / 2)
                return For(train, subway, frame);
        }
        return null;
    }

    static Train For(TransitTrain running, Subway subway, PlanetFrame frame)
    {
        if (all.TryGetValue(running, out var known) && known != null)
            return known;
        var train = new GameObject("Train").AddComponent<Train>();
        train.running = running;
        train.subway = subway;
        train.frame = frame;
        train.Move();
        return all[running] = train;
    }

    void Update()
    {
        foreach (var train in subway.Network.Trains)
            if (train == running)
            {
                Move();
                return;
            }
        Destroy(gameObject);
    }

    void Move() => transform.position = frame.ToWorld(new PlanetCoord(running.Arc, -Depth));

    void OnDestroy() => all.Remove(running);

    internal string Describe()
    {
        int riders = 0;
        foreach (var seat in running.Seats)
            if (seat != null)
                riders++;
        string state = running.At != null ? $"Leaves in {Mathf.CeilToInt(Mathf.Max(0, running.Countdown))} s" : "On its way";
        return $"{state}\n{riders} of {running.Seats.Count} seats taken";
    }
}
