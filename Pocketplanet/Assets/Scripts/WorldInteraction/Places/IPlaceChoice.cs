using System;
using System.Collections.Generic;
using Buildings;

/// <summary>Something for which the player picks a building in the city.</summary>
internal interface IPlaceChoice
{
	string Title { get; }
	/// <summary>What the player reads when no building fits.</summary>
	string NoneFits { get; }
	/// <summary>False once the person it is about has gone.</summary>
	bool Exists { get; }
	/// <summary>Takes a while to find, so ask once.</summary>
	IReadOnlyList<Building> FindPlaces();
	/// <summary>Whether one of those places still fits.</summary>
	bool Fits(Building place);
	/// <summary>Asks for the exact spot in the picked building.</summary>
	IJobCard CardFor(Building place, JobMenu menu, Action chosen);
	/// <summary>An answer that needs no building, or null.</summary>
	(string label, Action choose)? Shortcut { get; }
}
