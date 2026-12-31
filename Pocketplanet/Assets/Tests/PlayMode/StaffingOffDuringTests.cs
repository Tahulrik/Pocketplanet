#if UNITY_EDITOR
using System;
using System.Reflection;
using NUnit.Framework.Interfaces;
using UnityEngine.TestRunner;

[assembly: TestRunCallback(typeof(PocketPlanet.PlayTests.StaffingOffDuringTests))]

namespace PocketPlanet.PlayTests
{
	/// <summary>Buildings run without employees, so that tests of other systems need no workers. JobTests switches it on.</summary>
	public sealed class StaffingOffDuringTests : ITestRunCallback
	{
		public static void Switch(bool on) => Type.GetType("Citizens.Jobs.LabourMarket, Assembly-CSharp", true)
			.GetProperty("StaffNeeded", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, on);

		public void RunStarted(ITest testsToRun) => Switch(false);
		public void RunFinished(ITestResult testResults) => Switch(true);
		public void TestStarted(ITest test) { }
		public void TestFinished(ITestResult result) { }
	}
}
#endif
