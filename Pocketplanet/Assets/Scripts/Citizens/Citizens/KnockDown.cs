using Citizens;
using Citizens.Actions;
using UnityEngine;

/// <summary>Knocks over whoever is outdoors near a heavy blow. They fall away from it and get up unharmed.</summary>
internal static class KnockDown
{
    const float ShortestStun = 3f;
    const float LongestStun = 6f;

    public static void Around(Vector2 blow, float reach) => Within(blow, reach, blow);

    public static void Within(Vector2 centre, float reach, Vector2 blow)
    {
        foreach (var hit in Physics2D.OverlapCircleAll(centre, reach))
            if (hit.transform.root.TryGetComponent(out CitizenBehaviour person) && CanFall(person))
                person.CurrentAction = new StunAction(person, person.gameObject, Random.Range(ShortestStun, LongestStun), blow, person.CurrentAction);
    }

    static bool CanFall(CitizenBehaviour person) =>
        person is not Citizen_Blockman && !person.isStunned && !person.inBuilding && !person.Travel.Riding &&
        person.stats.CurrentStatus is Status.Alive or Status.Injured && !GodMode.Protects(person.stats);
}
