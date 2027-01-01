using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Military
{
	internal static class Lookout
	{
		/// <summary>The nearest monster that has come out from behind the planet and has no robot after it, or null.</summary>
		internal static BlockZillaBehaviour NearestFree(float arc)
		{
			BlockZillaBehaviour nearest = null;
			float shortest = float.PositiveInfinity;
			var loose = Threats.Loose;
			for (int i = 0; i < loose.Count; i++)
			{
				var monster = loose[i];
				if (!Threats.IsInSight(monster) || GiantRobot.IsAfter(monster))
					continue;
				float distance = ArcRange.Distance(arc, Reach.ArcOf(monster), Reach.Frame.Circumference);
				if (distance >= shortest)
					continue;
				shortest = distance;
				nearest = monster;
			}
			return nearest;
		}
	}
}
