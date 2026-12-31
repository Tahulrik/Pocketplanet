using System.Collections.Generic;
using Citizens;
using Citizens.Actions;
using UnityEngine;

internal sealed class CivilianPanic
{
    readonly List<(Vector2 point, float rangeSquared)> hazards = new();
    readonly Queue<(Vector2 point, float rangeSquared, float until)> impacts = new();
    float nextScan;

    internal bool Nearby { get; private set; }

    internal void Impact(Vector2 point, float radius)
    {
        float range = radius + 3;
        impacts.Enqueue((point, range * range, Time.time + 2));
        nextScan = 0;
    }

    internal Citizen_Civilian FindCaller(Camera camera, List<GameObject> monsters)
    {
        if (Time.time < nextScan || Time.deltaTime <= 0)
            return null;
        nextScan = Time.time + .2f;
        Nearby = false;
        if (!camera || CityInterior.IsOpen || PlanetDistricts.IsUnderground)
            return null;

        bool danger = PlanetDistricts.Current && PlanetDistricts.Current.Emergency.Danger;
        hazards.Clear();
        AddThreats(monsters, 6);
        AddThreats(WorldObjects.BuildingsOnFire, 3.5f);
        while (impacts.Count > 0 && impacts.Peek().until <= Time.time)
            impacts.Dequeue();
        foreach (var hit in impacts)
            hazards.Add((hit.point, hit.rangeSquared));
        if (!danger && hazards.Count == 0)
            return null;

        Citizen_Civilian witness = null;
        foreach (var person in WorldObjects.People)
        {
            if (person is not Citizen_Civilian civilian || !CitizenVoices.CanSpeak(civilian) ||
                civilian.inBuilding || civilian.CurrentAction is StunAction)
                continue;
            bool fleeing = danger && civilian.CurrentAction is SeekShelter { Inside: false, actionPaused: false };
            if (!fleeing && witness)
                continue;
            Vector3 position = civilian.transform.position;
            if (!fleeing && !Exposed(position))
                continue;
            var point = camera.WorldToViewportPoint(position);
            if (point.z <= 0 || point.x < 0 || point.x > 1 || point.y < 0 || point.y > 1)
                continue;
            Nearby = true;
            if (fleeing)
                return civilian;
            witness = civilian;
        }
        return witness;
    }

    void AddThreats(List<GameObject> sources, float radius)
    {
        foreach (var source in sources)
            if (source && source.activeInHierarchy)
                hazards.Add((source.transform.position, radius * radius));
    }

    bool Exposed(Vector2 position)
    {
        foreach (var hazard in hazards)
            if ((hazard.point - position).sqrMagnitude <= hazard.rangeSquared)
                return true;
        return false;
    }

    internal void Reset()
    {
        Nearby = false;
        impacts.Clear();
        nextScan = 0;
    }
}
