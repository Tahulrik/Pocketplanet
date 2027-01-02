using System;
using System.Collections.Generic;
using System.Linq;

namespace Citizens
{
	/// <summary>Puts into words what makes somebody happy or unhappy.</summary>
	internal static class HappinessReport
	{
		internal static string Of(PersonMood mood)
		{
			if (mood.Sick)
				return "\nZombie infection · Needs hospital care";
			var good = new List<(string name, int amount)>();
			foreach (BuffKind kind in Enum.GetValues(typeof(BuffKind)))
				good.Add((NameOf(kind), mood.Buffs.Of(kind)));
			good.Add(("Budget", Math.Max(0, mood.Budget)));
			var bad = new[]
			{
				("Overspending", Math.Max(0, -mood.Budget)), ("Bad events", mood.Setbacks), (HomeNeed.Describe(mood.HomeTrouble), mood.HomeCost)
			};
			return Line(good, "+") + Line(bad, "−");
		}

		static string Line(IEnumerable<(string name, int amount)> parts, string sign)
		{
			string text = string.Join(" · ", parts.Where(part => part.amount > 0).OrderByDescending(part => part.amount)
				.Select(part => $"{part.name} {sign}{part.amount}"));
			return text == "" ? "" : "\n" + text;
		}

		static string NameOf(BuffKind kind) => kind == BuffKind.SpaceStation ? "Space station" : kind.ToString();
	}
}
