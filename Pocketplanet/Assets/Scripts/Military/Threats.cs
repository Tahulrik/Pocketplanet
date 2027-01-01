using System.Collections.Generic;
using UnityEngine;

namespace Military
{
	/// <summary>The monsters that are loose on the planet.</summary>
	internal static class Threats
	{
		const float LookoutSeconds = .5f;

		static readonly List<BlockZillaBehaviour> loose = new();
		static float lastLookout = float.NegativeInfinity;

		/// <summary>Some of them may be gone since the last look.</summary>
		internal static IReadOnlyList<BlockZillaBehaviour> Loose
		{
			get
			{
				if (Mathf.Abs(Time.time - lastLookout) >= LookoutSeconds)
					LookOut();
				return loose;
			}
		}

		internal static bool IsLoose(BlockZillaBehaviour monster) => monster != null && monster.IsThreat;

		/// <summary>Nobody fires while it is still behind the planet.</summary>
		internal static bool IsInSight(BlockZillaBehaviour monster) => IsLoose(monster) && !monster.isSpawning;

		static void LookOut()
		{
			lastLookout = Time.time;
			loose.Clear();
			loose.AddRange(Object.FindObjectsByType<BlockZillaBehaviour>());
		}
	}
}
