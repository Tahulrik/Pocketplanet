using Citizens;
using UnityEngine;

internal static class GodMode
{
	internal static bool Enabled { get; set; }
	internal static bool ProtectCity { get; set; }

	internal static bool Protects(Damageable target) =>
		ProtectCity && target is not BlockZillaBehaviour && !target.TryGetComponent<Citizen_Criminal>(out _);

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	static void Reset() => Enabled = ProtectCity = false;
}
