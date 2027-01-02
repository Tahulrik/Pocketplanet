using System.Collections.Generic;
using UnityEngine;

/// <summary>Everyone who is fighting Blockzilla right now.</summary>
internal sealed class MonsterRivals
{
	static readonly System.Predicate<IMonsterRival> Gone = IsGone;
	readonly List<IMonsterRival> standing = new();

	public void Add(IMonsterRival rival)
	{
		if (!standing.Contains(rival))
			standing.Add(rival);
	}

	public void Remove(IMonsterRival rival) => standing.Remove(rival);

	public bool Includes(IMonsterRival rival) => standing.Contains(rival) && !IsGone(rival);

	public IMonsterRival Nearest(Vector2 place)
	{
		standing.RemoveAll(Gone);
		IMonsterRival nearest = null;
		float shortest = float.PositiveInfinity;
		foreach (var rival in standing)
		{
			float distance = ((Vector2)rival.Place - place).sqrMagnitude;
			if (distance >= shortest)
				continue;
			nearest = rival;
			shortest = distance;
		}
		return nearest;
	}

	// A rival that Unity has destroyed is still a reference here.
	static bool IsGone(IMonsterRival rival) => rival is Object body && body == null || !rival.IsStanding;
}
