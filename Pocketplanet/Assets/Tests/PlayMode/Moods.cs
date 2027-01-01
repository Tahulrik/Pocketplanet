#if UNITY_EDITOR
using System;
using System.Reflection;

namespace PocketPlanet.PlayTests
{
	/// <summary>Gives a person's PersonMood a certain happiness, with nothing but one old buff or setback.</summary>
	internal static class Moods
	{
		const BindingFlags Members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		internal static void Become(object mood, int happiness)
		{
			var type = mood.GetType();
			var buffs = type.GetProperty("Buffs", Members).GetValue(mood);
			var set = buffs.GetType().GetMethod("Set", Members);
			object earlier = Enum.Parse(set.GetParameters()[0].ParameterType, "Earlier");
			buffs.GetType().GetMethod("Clear", Members).Invoke(buffs, null);
			type.GetProperty("Budget", Members).SetValue(mood, 0);
			type.GetProperty("Setbacks", Members).SetValue(mood, 0);
			int rest = happiness - (int)type.GetProperty("Happiness", Members).GetValue(mood);
			set.Invoke(buffs, new[] { earlier, "", Math.Max(0, rest) });
			type.GetProperty("Setbacks", Members).SetValue(mood, Math.Max(0, -rest));
		}
	}
}
#endif
