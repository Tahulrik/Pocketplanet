using UnityEngine;

[DisallowMultipleComponent]
public sealed class WorldActor : MonoBehaviour
{
	[SerializeField] string displayName;
	[SerializeField] bool airborne;

	public bool Airborne => airborne;
	internal void Introduce(string title, bool airborne)
	{
		displayName = title;
		this.airborne = airborne;
	}

	public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name.Replace("(Clone)", "") : displayName;
}
