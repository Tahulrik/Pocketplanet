using UnityEngine;

internal sealed class LandmarkArrival : IHappinessEvent
{
    readonly ArrivalGroup group;

    internal LandmarkArrival(ArrivalGroup group) => this.group = group;

    public bool TryBegin() => BuildingArrival.TryArrive(group);
}

internal sealed class MonsterArrival : IHappinessEvent
{
    public bool TryBegin()
    {
        var handler = EventHandler.instance;
        if (!handler || handler.CheckForBlockzillaEvent())
            return false;
        var prefab = handler.blockzilla ? handler.blockzilla : Resources.Load<GameObject>("Events/Blockzilla");
        if (!prefab)
            return false;
        var shore = Random.insideUnitCircle.normalized;
        EventHandler.TriggerBlockZilla(EventCategory.Blockzilla, shore, prefab, false);
        return true;
    }
}
