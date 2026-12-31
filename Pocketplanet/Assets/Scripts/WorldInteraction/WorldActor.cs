using UnityEngine;

[DisallowMultipleComponent]
public sealed class WorldActor : MonoBehaviour
{
	[SerializeField] string displayName;
	[SerializeField] bool airborne;

	public bool Airborne => airborne;
	public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name.Replace("(Clone)", "") : displayName;
}
