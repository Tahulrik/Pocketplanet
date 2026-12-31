#if UNITY_EDITOR
using System;

namespace PocketPlanet.PlayTests
{
	/// <summary>The city the player saved. Without it a game starts with the starting town.</summary>
	static class PlayersCity
	{
		public static void Allow(bool on) => Type.GetType("Saving.SaveLocation, Assembly-CSharp", true)
			.GetProperty("PlayersFileAllowed").SetValue(null, on);
	}
}
#endif
