#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	/// <summary>Every city has one bank, for good.</summary>
	public class BankTests : TownTest
	{
		const string Bank = "Building_Small_Bank";
		static string SavedFile => Path.Combine(Application.temporaryCachePath, "bank-tests", "city.json");

		static Component[] Banks() => Object.FindObjectsByType(GameType("Buildings.Building_Normal_Service_Bank")).Cast<Component>().ToArray();
		static bool CanBeDemolished(Component bank) => Get<bool>(bank, "CanBeDemolished");

		static string[] ActionsOf(Component bank) => ((IEnumerable)Call(Make("BuildingActionProvider"), "ActionsFor", bank.gameObject))
			.Cast<object>().Select(action => Get<string>(action, "Label")).ToArray();

		IEnumerator SaveAndOpen()
		{
			Directory.CreateDirectory(Path.GetDirectoryName(SavedFile));
			var file = Make("Saving.CityFile", SavedFile);
			Call(file, "Write", Call(Make("Saving.CityArchive", Game), "Collect"));
			GameType("Saving.SaveLocation").GetProperty("Trial").SetValue(null, file);
			yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
			yield return Until(() => !Get<bool>(GameType("Saving.CitySaver"), "IsLoading"), 60);
			yield return null;
		}

		[TearDown]
		public void ForgetFile()
		{
			Call(GameType("Saving.CitySaver"), "Stop", "the test is over");
			GameType("Saving.SaveLocation").GetProperty("Trial").SetValue(null, null);
			if (File.Exists(SavedFile))
				Directory.Delete(Path.GetDirectoryName(SavedFile), true);
		}

		[UnityTest]
		public IEnumerator NothingDestroysTheBank()
		{
			yield return Build(Bank, Middle(Here) + 1.5f);
			var bank = Made;
			Call(bank, "TakeDamage", 9999f);
			Call(bank, "StartFire");
			Call(bank, "Kill");
			yield return new WaitForSeconds(6);
			Assert.IsTrue(bank != null);
			Assert.AreEqual(Get<float>(bank, "MaxHealth"), Get<float>(bank, "Health"));
			Assert.IsFalse(Get<bool>(bank, "IsOnFire"));
			CollectionAssert.DoesNotContain(ActionsOf(bank), "Demolish");
			CollectionAssert.DoesNotContain(ActionsOf(bank), "Repair");
			CollectionAssert.Contains(ActionsOf(Home), "Demolish");
		}

		[UnityTest]
		public IEnumerator TheBankIsNotForSale()
		{
			Assert.IsFalse((bool)Call(GameType("CardInfo"), "IsOffered", Prefab(Bank)));
			CollectionAssert.DoesNotContain(Get<GameObject[]>(Get<object>(Game, "ConstructionHandler"), "Buildings"), Prefab(Bank));
			yield return null;
		}

		[UnityTest]
		public IEnumerator ASavedCityWithoutABankGetsOne()
		{
			Assert.IsEmpty(Banks());
			yield return SaveAndOpen();
			Assert.IsTrue(Get<bool>(Banks().Single(), "Ready"));
			Assert.IsFalse(CanBeDemolished(Banks().Single()));
		}

		[UnityTest]
		public IEnumerator ASavedCityKeepsItsSpareBank_WhichCanStillBeDemolished()
		{
			yield return Build(Bank, Middle(Here) + 1.5f);
			yield return Build(Bank, Middle(Here) - 1.5f);
			yield return SaveAndOpen();
			Assert.AreEqual(2, Banks().Length);
			Call(Banks().Single(CanBeDemolished), "Kill");
			yield return new WaitForSeconds(6);
			Assert.IsFalse(CanBeDemolished(Banks().Single()));
		}

		[UnityTest]
		public IEnumerator ADamagedBankFromASavedCityIsWholeAgain()
		{
			yield return Build(Bank, Middle(Here) + 1.5f);
			Set(Made, "Health", 20f);
			yield return SaveAndOpen();
			Assert.AreEqual(Get<float>(Banks().Single(), "MaxHealth"), Get<float>(Banks().Single(), "Health"));
		}
	}
}
#endif
