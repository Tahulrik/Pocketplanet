using Buildings;
using Citizens;

internal static class HeroHideout
{
    internal static bool Usable(Building place) => place != null && place.Ready && !place.IsOnFire
        && place is not (Bridge or AlienShip or VillainLair) && !place.IsUnderWork && !Reach.Land.IsSea(Reach.ArcOf(place));

    internal static bool Private(Building place, CitizenBehaviour person) =>
        place.Occupants.Count == 0 && !HeroIdentity.ClaimedByAnother(place, person);

    internal static Building Find(CitizenBehaviour person)
    {
        Building best = null;
        float from = Reach.ArcOf(person);
        float distance = float.PositiveInfinity;
        bool privateRoom = false;
        var buildings = GameHandler.Instance.GetComponent<WealthGrowth>().Buildings;
        for (int i = 0; i < buildings.Count; i++)
        {
            var place = buildings[i];
            if (!Usable(place))
                continue;
            float walk = Reach.Land.Walk(from, Reach.ArcOf(place));
            if (float.IsInfinity(walk) || privateRoom && walk >= distance)
                continue;
            bool empty = Private(place, person);
            if (!empty && (privateRoom || walk >= distance))
                continue;
            best = place;
            privateRoom = empty;
            distance = walk;
        }
        return best;
    }
}
