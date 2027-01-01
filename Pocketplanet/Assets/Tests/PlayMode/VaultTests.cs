#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class VaultTests : TownTest
	{
		const string Bank = "Building_Small_Bank";
		static object Vaults => District("Vaults");
		static object Gold => District("Gold");
		int Capacity => Get<int>(Get<object>(Game, "Treasury"), "Capacity");
		int Points => Get<int>(Game, "gamePoints");
		void GivePoints(int points) => Set(Game, "gamePoints", points);
		int Earn(int points) => (int)Call(Game, "EarnGamePoints", points);
		// The news of the day gives points a few seconds after the start.
		static void IgnoreBankNews() =>
			((Behaviour)Object.FindAnyObjectByType(GameType("BankEventHandler"))).enabled = false;
		Component BuildVault(float shift) => (Component)Call(Vaults, "Build", Middle(Here) + shift);

		[UnityTest]
		public IEnumerator OneBankAndEveryVault_RaiseTheCap()
		{
			Assert.AreEqual(10, Capacity, "Without a bank");
			yield return Build(Bank, Middle(Here) + 1.5f);
			var first = Made;
			Assert.AreEqual(20, Capacity);
			yield return Build(Bank, Middle(Here) - 1.5f);
			Assert.AreEqual(20, Capacity, "A second bank adds nothing");
			BuildVault(0);
			BuildVault(1.2f);
			Assert.AreEqual(40, Capacity);
			Object.Destroy(first.gameObject);
			yield return null;
			Assert.AreEqual(40, Capacity, "The second bank takes over");
		}

		[UnityTest]
		public IEnumerator Earning_StopsAtTheCap_AndALostVaultTakesNothingAway()
		{
			yield return Build(Bank, Middle(Here) + 1.5f);
			var vault = BuildVault(0);
			GivePoints(28);
			Assert.AreEqual(2, Earn(3));
			Assert.AreEqual(30, Points);
			Call(vault, "TakeDamage", 1000f);
			Assert.AreEqual(20, Capacity);
			Assert.AreEqual(30, Points);
			Assert.AreEqual(0, Earn(3));
			Assert.IsTrue((bool)Call(vault, "Repair"));
			Assert.AreEqual(30, Capacity);
		}

		[UnityTest]
		public IEnumerator UnlimitedFunds_IgnoreTheCap()
		{
			GivePoints(10);
			Call(Game, "SetUnlimitedFunds", true);
			Assert.AreEqual(3, Earn(3));
			Call(Game, "SetUnlimitedFunds", false);
			Assert.AreEqual(13, Points);
			yield return null;
		}

		[UnityTest]
		public IEnumerator BunkersAndVaults_RefuseEachOthersGround()
		{
			BuildVault(0);
			var network = District("Network");
			Assert.IsNull(Call(network, "Build", Middle(Here) + .5f));
			Assert.IsNotNull(Call(network, "Build", Middle(Here) + 1.2f));
			Assert.IsNull(BuildVault(1.5f));
			yield return null;
		}

		[UnityTest]
		public IEnumerator AVaultBetweenThem_DoesNotCutABunkerFromItsEntrance()
		{
			float arc = Middle(Here) - 1.4f;
			yield return Build("BunkerEntrance", arc);
			var bunker = Call(District("Network"), "Build", arc + 2.8f);
			Assert.IsNotNull(Call(Vaults, "Build", arc + 1.4f));
			yield return null;
			yield return null;
			Assert.IsTrue((bool)Call(District("Entrances"), "HasEntrance", bunker));
		}

		[UnityTest]
		public IEnumerator Gold_MovesSlowly_AndNeverAboveTheCap()
		{
			yield return Build(Bank, Middle(Here) + 1.5f);
			IgnoreBankNews();
			Time.timeScale = 1;
			GivePoints(0);
			yield return Until(() => Get<int>(Gold, "Bars") == 0, 20);
			GivePoints(10);
			yield return new WaitForSeconds(1);
			Assert.That(Get<int>(Gold, "Bars"), Is.InRange(1, 4));
			GivePoints(500);
			yield return Until(() => Get<int>(Gold, "Bars") == 20, 20);
			yield return new WaitForSeconds(1);
			Assert.AreEqual(20, Get<int>(Gold, "Bars"));
			var vault = BuildVault(0);
			yield return Until(() => (int)Call(Gold, "BarsIn", vault) == 10, 20);
			Assert.AreEqual(20, Get<int>(Gold, "BarsInBank"));
		}

		[UnityTest]
		public IEnumerator HigherLevels_NeedExtraVaults()
		{
			yield return Build(Bank, Middle(Here) + 1.5f);
			GivePoints(0);
			var prices = GameType("UpgradePrice");
			int second = Get<int>(prices, "SecondLevel"), third = Get<int>(prices, "ThirdLevel");
			Assert.Greater(second, Capacity);
			Assert.AreEqual("Needs 1 vault", Call(Game, "PriceTag", second));
			Assert.AreEqual("Needs 2 vaults", Call(Game, "PriceTag", third));
			BuildVault(0);
			Assert.LessOrEqual(second, Capacity);
			Assert.Greater(third, Capacity);
			BuildVault(1.2f);
			Assert.LessOrEqual(third, Capacity);
			Assert.AreEqual("35 pt", Call(Game, "PriceTag", third));
		}
	}
}
#endif
