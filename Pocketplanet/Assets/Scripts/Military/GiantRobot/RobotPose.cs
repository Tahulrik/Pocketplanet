using UnityEngine;

namespace Military
{
	/// <summary>The angles of its joints. Arms and legs turn outwards, and it leans to the left.</summary>
	internal readonly struct RobotPose
	{
		internal static readonly RobotPose Asleep = new(0f, 0f, 0f, 0f);
		internal static readonly RobotPose OnGuard = new(62f, 70f, 14f, 18f);
		internal static readonly RobotPose InFlight = new(24f, 14f, 30f, 10f, thigh: 10f, shin: -16f);
		internal static readonly RobotPose OnItsKnees = new(28f, -18f, 30f, -22f, thigh: 52f, shin: -74f, lean: -7f);

		internal RobotPose(float bladeArm, float bladeElbow, float shieldArm, float shieldElbow,
			float thigh = 0f, float shin = 0f, float lean = 0f, float lunge = 0f)
		{
			BladeArm = bladeArm;
			BladeElbow = bladeElbow;
			ShieldArm = shieldArm;
			ShieldElbow = shieldElbow;
			Thigh = thigh;
			Shin = shin;
			Lean = lean;
			Lunge = lunge;
		}

		internal float BladeArm { get; }
		internal float BladeElbow { get; }
		internal float ShieldArm { get; }
		internal float ShieldElbow { get; }
		internal float Thigh { get; }
		internal float Shin { get; }
		internal float Lean { get; }
		/// <summary>How far it throws itself to the right.</summary>
		internal float Lunge { get; }

		internal static RobotPose Between(RobotPose a, RobotPose b, float share) => new(
			Mathf.Lerp(a.BladeArm, b.BladeArm, share), Mathf.Lerp(a.BladeElbow, b.BladeElbow, share),
			Mathf.Lerp(a.ShieldArm, b.ShieldArm, share), Mathf.Lerp(a.ShieldElbow, b.ShieldElbow, share),
			Mathf.Lerp(a.Thigh, b.Thigh, share), Mathf.Lerp(a.Shin, b.Shin, share),
			Mathf.Lerp(a.Lean, b.Lean, share), Mathf.Lerp(a.Lunge, b.Lunge, share));
	}
}
