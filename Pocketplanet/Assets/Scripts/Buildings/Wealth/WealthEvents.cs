using System;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Buildings
{
	internal static class WealthEvents
	{
		public static string RaiseOne() => Change(wealth => wealth.CanRise, wealth => wealth.Raise(), 0, "up");

		public static string LowerShare(float share) => Change(wealth => wealth.CanFall, wealth => wealth.Lower(), share, "down");

		static string Change(Predicate<BuildingWealth> eligible, Action<BuildingWealth> change, float share, string direction)
		{
			var pool = Object.FindObjectsByType<Building>().Where(b => b.Ready && eligible(b.Wealth)).ToArray();
			if (pool.Length == 0)
				return null;
			int count = Mathf.Max(1, Mathf.RoundToInt(pool.Length * share));
			for (int i = 0; i < count; i++)
			{
				int pick = UnityEngine.Random.Range(i, pool.Length);
				(pool[i], pool[pick]) = (pool[pick], pool[i]);
				change(pool[i].Wealth);
			}
			return $"Wealth {direction}: {count}";
		}
	}
}
