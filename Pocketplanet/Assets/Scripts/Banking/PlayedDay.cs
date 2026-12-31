using System;
using UnityEngine;

internal static class PlayedDay
{
	const string IndexKey = "Planet.MockDay.Index";
	const string DateKey = "Planet.MockDay.LocalDate";

	public static int Load(DateTime today, int count)
	{
		int date = today.Year * 10000 + today.Month * 100 + today.Day;
		int previous = PlayerPrefs.GetInt(DateKey);
		int index = PlayerPrefs.GetInt(IndexKey);
		int current = Resolve(index, previous, date, count);
		if (previous < date || index != current)
		{
			PlayerPrefs.SetInt(IndexKey, current);
			PlayerPrefs.SetInt(DateKey, date);
			PlayerPrefs.Save();
		}
		return current + 1;
	}

	internal static int Resolve(int index, int previous, int today, int count)
	{
		if (previous <= 0 || index < 0 || index >= count)
			return 0;
		return today > previous ? (index + 1) % count : index;
	}
}
