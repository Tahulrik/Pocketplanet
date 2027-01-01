using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Buildings;
using UnityEngine;

// Holds every room plan against the windows and doors of its front without running the tests. Prints what does not fit, and all plans for a drawing.
public static class RoomPlansCheck
{
	const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

	public static string Run()
	{
		var log = new StringBuilder();
		var tests = AppDomain.CurrentDomain.GetAssemblies().Select(one => one.GetType("PocketPlanet.PlayTests.RoomPlanTests")).First(one => one != null);
		var test = Activator.CreateInstance(tests);
		int good = 0;
		void Try(string method, params object[] with)
		{
			try { tests.GetMethod(method).Invoke(test, with); good++; }
			catch (TargetInvocationException wrong) { log.AppendLine(wrong.InnerException.Message.Trim().Split('\n')[0]); }
		}
		foreach (string front in (IEnumerable<string>)tests.GetProperty("Workplaces", Any).GetValue(null))
			Try("NoRoomOfAWorkplaceCutsThroughItsFront", front);
		foreach (string front in (IEnumerable<string>)tests.GetProperty("HomeFronts", Any).GetValue(null))
			Try("NoRoomOfAHomeCutsThroughItsFront", front);
		Try("EveryFrontWithRoomsHasAPlanForThem");
		return log.Append($"{good} fit, done").ToString();
	}
}
