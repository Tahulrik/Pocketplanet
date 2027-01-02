#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class MeteorCollisionTests : SiloFixture
	{
		[UnityTest]
		public IEnumerator TwoMeteorsThatCollide_BurstWithoutHarmBelow()
		{
			float health = Get<float>(silo, "Health");
			var first = SpawnMeteor();
			var second = SpawnMeteor();
			yield return Burst(first);
			yield return Burst(second);
			Assert.IsFalse(Get<bool>(silo, "IsOnFire"));
			Assert.AreEqual(health, Get<float>(silo, "Health"));
		}

		[UnityTest]
		public IEnumerator ASingleMeteor_StillHitsTheBuildingBelow()
		{
			float health = Get<float>(silo, "Health");
			yield return Burst(SpawnMeteor());
			Assert.IsTrue(Get<bool>(silo, "IsOnFire"));
			Assert.Less(Get<float>(silo, "Health"), health);
		}

		static IEnumerator Burst(Component meteor)
		{
			float limit = Time.time + 20f;
			while (meteor != null && !Get<bool>(meteor, "isDestroyed"))
			{
				Assert.Less(Time.time, limit, "It never burst");
				yield return null;
			}
		}
	}
}
#endif
