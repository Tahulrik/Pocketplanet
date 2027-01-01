#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class RoofSnowTests : TownTest
	{
		static bool Snowy(float arc) => ColdAir.IsSnowy(PlanetHost.Active.Planet, arc);
		bool SnowAround(float arc, bool snowy) => new[] { -.8f, -.4f, 0f, .4f, .8f }.All(step => Snowy(arc + step) == snowy && !Land.IsSea(arc + step));

		[UnityTest]
		public IEnumerator SnowLiesOnAHome_OnlyWhileItStandsInASnowZone()
		{
			yield return PlaceHome(Arcs().First(arc => SnowAround(arc, true)));
			var snow = Made.GetComponent(GameType("Buildings.RoofSnow"));
			Assert.IsTrue(Get<bool>(snow, "Lies"), "In the snow");
			Assert.IsTrue(Get<Component>(snow, "snow").gameObject.activeSelf);

			Made.transform.position = Frame.ToWorld(new PlanetCoord(Arcs().First(arc => SnowAround(arc, false)), 0));
			yield return null;
			yield return null;
			Assert.IsFalse(Get<bool>(snow, "Lies"), "On grass");
			Assert.IsFalse(Get<Component>(snow, "snow").gameObject.activeSelf);
		}
	}
}
#endif
