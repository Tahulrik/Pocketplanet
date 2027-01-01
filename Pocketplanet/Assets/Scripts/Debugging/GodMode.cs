using Citizens;
using UnityEngine;

/// <summary>While enabled, the city and its people take no damage. Monsters and criminals still do.</summary>
internal static class GodMode
{
	internal static bool Enabled { get; set; }

	internal static bool Protects(Damageable target) =>
		Enabled && target is not BlockZillaBehaviour && !target.TryGetComponent<Citizen_Criminal>(out _);

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	static void Reset() => Enabled = false;
}
