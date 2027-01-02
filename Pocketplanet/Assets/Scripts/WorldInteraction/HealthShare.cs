using Buildings;
using Military;
using UnityEngine;

/// <summary>How healthy something in the world is, from 0 to 1.</summary>
static class HealthShare
{
	const float Healthy = .6f;
	const float Weak = .3f;

	/// <summary>Null for whatever has no health: vehicles, whatever can't be hurt and whatever isn't finished.</summary>
	public static float? Of(GameObject target)
	{
		if (target == null)
			return null;
		if (target.TryGetComponent<Building>(out var building) ? !building.TakesDamage
			: target.TryGetComponent<IWorkInProgress>(out var work) && work.Progress < 1f)
			return null;
		if (target.TryGetComponent<GiantRobot>(out var robot))
			return robot.HealthShare;
		return target.TryGetComponent<Damageable>(out var body) && body.MaxHealth > 0f
			? Mathf.Clamp01(body.Health / body.MaxHealth) : null;
	}

	public static NeedLevel LevelOf(float share) =>
		share > Healthy ? NeedLevel.Supplied : share > Weak ? NeedLevel.Short : NeedLevel.Missing;
}
