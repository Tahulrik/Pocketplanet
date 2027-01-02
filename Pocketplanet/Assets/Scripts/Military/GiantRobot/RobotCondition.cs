using UnityEngine;

namespace Military
{
	/// <summary>How much the robot can still take. It outlives the hangar while the robot is out.</summary>
	internal sealed class RobotCondition
	{
		internal float Health { get; private set; } = RobotRules.Health;
		internal bool IsDown => Health <= 0f;
		internal bool IsReady => Health >= RobotRules.Health * RobotRules.ReadyShare;

		internal void Hurt(float amount) => Restore(Health - Mathf.Max(0f, amount));
		internal void Mend(float seconds) => Restore(Health + seconds * RobotRules.MendedPerSecond);
		internal void Restore(float health) => Health = Mathf.Clamp(health, 0f, RobotRules.Health);
	}
}
