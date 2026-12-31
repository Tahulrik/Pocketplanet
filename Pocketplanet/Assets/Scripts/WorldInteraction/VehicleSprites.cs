using System;
using UnityEngine;

public sealed class VehicleSprites : ScriptableObject
{
	[SerializeField] Sprite[] vehicles;
	static VehicleSprites library;

	public static bool Contains(Sprite sprite)
	{
		if (library == null)
			library = Resources.Load<VehicleSprites>("VehicleSprites");
		return sprite != null && library != null && Array.IndexOf(library.vehicles, sprite) >= 0;
	}
}
