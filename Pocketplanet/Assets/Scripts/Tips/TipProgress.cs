using System;
using System.Collections.Generic;

/// <summary>What the player has been told and found out so far.</summary>
internal sealed class TipProgress
{
	const string Swiped = "Swiped between layers";
	const string Placed = "Buildings placed";
	const string Waited = "Seconds without utilities";

	readonly HashSet<TipKind> seen = new();

	internal bool HasSwiped { get; set; }
	/// <summary>Only what the player has placed on the surface. The city builds homes of its own.</summary>
	internal int BuildingsPlaced { get; set; }
	internal float WithoutUtilities { get; set; }

	internal bool HasSeen(TipKind kind) => seen.Contains(kind);
	internal void MarkSeen(TipKind kind) => seen.Add(kind);

	internal void Save(Saving.SavedValues to)
	{
		foreach (var kind in seen)
			to.Set(kind.ToString(), true);
		to.Set(Swiped, HasSwiped);
		to.Set(Placed, BuildingsPlaced);
		to.Set(Waited, WithoutUtilities);
	}

	internal void Load(Saving.SavedValues from)
	{
		foreach (TipKind kind in Enum.GetValues(typeof(TipKind)))
			if (from.Flag(kind.ToString()))
				seen.Add(kind);
		HasSwiped |= from.Flag(Swiped);
		BuildingsPlaced = from.Whole(Placed);
		WithoutUtilities = from.Number(Waited);
	}
}
