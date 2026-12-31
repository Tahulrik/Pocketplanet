#if UNITY_EDITOR
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.PlayTests
{
	public class SavedValuesTests
	{
		string folder;
		CultureInfo culture;

		static Type SavingType(string name) => Type.GetType("Saving." + name + ", Assembly-CSharp", true);
		static object Make(string name, params object[] arguments) => Activator.CreateInstance(SavingType(name), arguments);

		static object Call(object target, string name, params object[] arguments) => target.GetType().GetMethods()
			.First(method => method.Name == name && method.GetParameters().Length == arguments.Length
				&& method.GetParameters().Zip(arguments, (wanted, given) => given == null || wanted.ParameterType.IsInstanceOfType(given)).All(fits => fits))
			.Invoke(target, arguments);

		static object CityWith(string name, object value)
		{
			var city = Make("SavedCity");
			var section = Call(city, "AddSection", "Test");
			Call(section.GetType().GetProperty("Values").GetValue(section), "Set", name, value);
			return city;
		}

		static object ValuesOf(object city)
		{
			var section = Call(city, "Find", "Test");
			return section.GetType().GetProperty("Values").GetValue(section);
		}

		object NewFile() => Make("CityFile", Path.Combine(folder, "city.json"));

		[SetUp]
		public void MakeFolder()
		{
			culture = CultureInfo.CurrentCulture;
			folder = Path.Combine(Application.temporaryCachePath, "saving-tests");
			if (Directory.Exists(folder))
				Directory.Delete(folder, true);
			Directory.CreateDirectory(folder);
		}

		[TearDown]
		public void RemoveFolder()
		{
			CultureInfo.CurrentCulture = culture;
			Directory.Delete(folder, true);
		}

		[Test]
		public void NumbersSurviveADanishPhone()
		{
			CultureInfo.CurrentCulture = new CultureInfo("da-DK");
			var file = NewFile();
			Call(file, "Write", CityWith("health", 12.345678f));
			Assert.AreEqual(12.345678f, Call(ValuesOf(Call(file, "Read")), "Number", "health", 0f));
		}

		[Test]
		public void AMissingValueGivesTheDefault() =>
			Assert.AreEqual(7, Call(ValuesOf(CityWith("health", 1)), "Whole", "level", 7));

		[Test]
		public void ABrokenFileFallsBackToTheCityBefore()
		{
			var file = NewFile();
			Call(file, "Write", CityWith("points", 1));
			Call(file, "Write", CityWith("points", 2));
			File.WriteAllText(Path.Combine(folder, "city.json"), "{\"version\":1,\"sect");
			Assert.AreEqual(1, Call(ValuesOf(Call(file, "Read")), "Whole", "points", 0));
		}

		[Test]
		public void NothingIsReadWithoutAFile() => Assert.IsNull(Call(NewFile(), "Read"));

		[TestCase("Building_Medium 1(Clone)", "Building_Medium 1")]
		[TestCase("Building_Small_001 (1)", "Building_Small_001")]
		[TestCase("Building_Medium 1", "Building_Medium 1")]
		public void ABuildingKeepsTheNameOfItsPrefab(string name, string expected)
		{
			var building = new GameObject(name);
			Assert.AreEqual(expected, SavingType("BuildingCatalog").GetMethod("NameOf", BindingFlags.Static | BindingFlags.Public)
				.Invoke(null, new object[] { building }));
			UnityEngine.Object.DestroyImmediate(building);
		}

		[TestCase(20261231, true)]
		[TestCase(20270101, false)]
		public void ABankDayIsPaidOnlyOnce(int today, bool covered)
		{
			var type = Type.GetType("PlayedDay, Assembly-CSharp", true);
			var day = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.NonPublic, null, new object[] { 3, 20261231 }, null);
			var date = DateTime.ParseExact(today.ToString(), "yyyyMMdd", CultureInfo.InvariantCulture);
			Assert.AreEqual(covered, type.GetMethod("Covers").Invoke(day, new object[] { date }));
		}

		[Test]
		public void AClockThatWasWrongDoesNotKeepTheNextDayAway()
		{
			var type = Type.GetType("PlayedDay, Assembly-CSharp", true);
			var day = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.NonPublic, null, new object[] { 3, 20300101 }, null);
			var today = new DateTime(2026, 12, 31);
			day = type.GetMethod("Believable").Invoke(day, new object[] { today });
			Assert.IsTrue((bool)type.GetMethod("Covers").Invoke(day, new object[] { today }));
			Assert.IsFalse((bool)type.GetMethod("Covers").Invoke(day, new object[] { today.AddDays(1) }));
		}
	}
}
#endif
