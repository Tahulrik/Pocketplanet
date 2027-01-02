using System;
using UnityEngine;

/// <summary>The name players read for a person: the one the player gave them, or their own. Special characters are named after their key, which is not meant to be read.</summary>
public static class CharacterNames
{
	public static string Of(GameObject person)
	{
		if (person.TryGetComponent<Citizen_Blockman>(out var hero) && hero.Identity is { Known: true } owner)
			return $"{owner.Title} · {owner.CivilianName}";
		if (person.TryGetComponent<SecretIdentity>(out var identity) && identity.Known)
			return $"{Ordinary(person)} · {identity.Title}";
		return Ordinary(person);
	}

	internal static string Ordinary(GameObject person)
	{
		if (person.TryGetComponent<Citizens.CitizenStyle>(out var style) && style.ChosenName != null)
			return style.ChosenName;
		string key = person.name.Replace("(Clone)", "").Trim();
		var special = CitizenManager.instance == null ? null : Array.Find(CitizenManager.instance.allSpecials, one => one.name == key);
		return special == null ? key : special.DisplayName;
	}
}
