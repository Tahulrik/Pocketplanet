using System;
using UnityEngine;

/// <summary>The name players read for a person. Special characters are named after their key, which is not meant to be read.</summary>
public static class CharacterNames
{
	public static string Of(GameObject person)
	{
		string key = person.name.Replace("(Clone)", "").Trim();
		var special = CitizenManager.instance == null ? null : Array.Find(CitizenManager.instance.allSpecials, one => one.name == key);
		return special == null ? key : special.DisplayName;
	}
}
