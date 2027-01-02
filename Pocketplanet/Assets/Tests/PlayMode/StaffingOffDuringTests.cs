#if UNITY_EDITOR
using System;
using System.Reflection;
using NUnit.Framework.Interfaces;
using UnityEngine.TestRunner;

[assembly: TestRunCallback(typeof(PocketPlanet.PlayTests.StaffingOffDuringTests))]

namespace PocketPlanet.PlayTests
{
	/// <summary>Buildings run without employees and shops without factories, so that tests of other systems need neither. Tests of those switch them on.</summary>
	public sealed class StaffingOffDuringTests : ITestRunCallback
	{
		public static void Switch(bool on) => Set("Citizens.Jobs.LabourMarket", "StaffNeeded", on);
		public static void SwitchGoods(bool on) => Set("Buildings.GoodsSupply", "Required", on);

		static void Set(string type, string rule, bool on) => Type.GetType(type + ", Assembly-CSharp", true)
			.GetProperty(rule, BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, on);

		// An assembly can have only one callback, so this one also keeps tests away from the player's saved city.
		public void RunStarted(ITest testsToRun) => Prepare(false);
		public void RunFinished(ITestResult testResults) => Prepare(true);

		static void Prepare(bool playing)
		{
			Switch(playing);
			SwitchGoods(playing);
			foreach (string random in new[] { "BuildingArrival", "HeroArrival", "HappinessEvents", "AirAccidents", "OrbitalHazards", "FireworkNights", "EventDelivery" })
				Type.GetType(random + ", Assembly-CSharp", true).GetProperty("IsOn", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, playing);
			PlayersCity.Allow(playing);
		}

		public void TestStarted(ITest test) { }
		public void TestFinished(ITestResult result) { }
	}
}
#endif
