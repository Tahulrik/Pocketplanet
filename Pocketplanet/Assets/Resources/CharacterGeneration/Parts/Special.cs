using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Headgear
{
	None, Cap, Helmet
}

public class Special : MonoBehaviour 
{
	public enum SpecialType
	{
		BonusCitizen = 1, Police = 2, Firefighter = 3, Doctor = 4, Mafia = 5, Robber = 6, Blockman = 7, Soldier = 8, Guest = 9
	};
	
	Color[] specialColorList = new Color[]
	{
		new Color(1,1,1,1)
	};

	public SpecialType type;
	public Headgear headgear;
	[SerializeField] string displayName;

	/// <summary>What players read. The object's own name is the key that saved cities use, so it never changes.</summary>
	public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;

	public void SetSpecial(SpriteRenderer go)
	{
		CitizenManager.instance.SetSprite(gameObject, go, specialColorList, specialColorList);
	}
}
