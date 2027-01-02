using UnityEngine;

namespace Military
{
	internal enum RobotWeapon { Blade, Shield, Beam }

	/// <summary>One way to hit a monster: poses over time and the moment it lands.</summary>
	internal sealed class RobotBlow
	{
		internal static readonly RobotBlow[] All =
		{
			new(RobotWeapon.Blade, lands: .62f,
				(0f, RobotPose.OnGuard),
				(.42f, new(150f, 34f, 20f, 20f, lean: 7f, lunge: -.08f)),
				(.5f, new(152f, 34f, 20f, 20f, lean: 7f, lunge: -.08f)),
				(.68f, new(66f, 6f, 26f, 16f, 8f, -12f, -10f, .2f)),
				(.95f, new(58f, 8f, 26f, 16f, 8f, -12f, -10f, .2f)),
				(1.35f, RobotPose.OnGuard)),
			new(RobotWeapon.Blade, lands: .55f,
				(0f, RobotPose.OnGuard),
				(.38f, new(14f, 4f, 32f, 20f, 10f, -14f, 4f, -.06f)),
				(.64f, new(122f, 10f, 30f, 20f, 4f, -6f, -8f, .2f)),
				(.9f, new(130f, 14f, 30f, 20f, 4f, -6f, -6f, .18f)),
				(1.3f, RobotPose.OnGuard)),
			new(RobotWeapon.Shield, lands: .52f,
				(0f, RobotPose.OnGuard),
				(.32f, new(40f, 50f, 34f, 30f, lean: 8f, lunge: -.12f)),
				(.54f, new(30f, 30f, -62f, -46f, 10f, -14f, -12f, .5f)),
				(.78f, new(30f, 30f, -60f, -46f, 10f, -14f, -11f, .48f)),
				(1.25f, RobotPose.OnGuard)),
			new(RobotWeapon.Beam, lands: .85f,
				(0f, RobotPose.OnGuard),
				(.45f, new(44f, 30f, 44f, 30f, 12f, -18f, 4f, -.05f)),
				(.8f, new(44f, 30f, 44f, 30f, 12f, -18f, 4f, -.05f)),
				(.9f, new(50f, 26f, 50f, 26f, 14f, -20f, 8f, -.12f)),
				(1.4f, new(50f, 26f, 50f, 26f, 14f, -20f, 7f, -.12f)),
				(1.75f, RobotPose.OnGuard))
		};

		readonly (float Time, RobotPose Pose)[] keys;

		RobotBlow(RobotWeapon weapon, float lands, params (float, RobotPose)[] keys)
		{
			Weapon = weapon;
			Lands = lands;
			this.keys = keys;
		}

		internal RobotWeapon Weapon { get; }
		internal float Lands { get; }
		internal float Seconds => keys[^1].Time;

		internal RobotPose At(float time)
		{
			for (int i = 1; i < keys.Length; i++)
				if (time < keys[i].Time)
					return RobotPose.Between(keys[i - 1].Pose, keys[i].Pose,
						Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(keys[i - 1].Time, keys[i].Time, time)));
			return keys[^1].Pose;
		}
	}
}
