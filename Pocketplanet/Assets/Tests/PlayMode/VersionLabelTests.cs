#if UNITY_EDITOR
using System.Linq;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace PocketPlanet.PlayTests
{
	public class VersionLabelTests : TownTest
	{
		[UnityTest]
		public IEnumerator TheMainScreenShowsTheGamesVersion()
		{
			var label = Object.FindObjectsByType<Text>().Single(text => text.name == "Version label");
			Assert.AreEqual("v" + Application.version, label.text);
			yield break;
		}
	}
}
#endif
