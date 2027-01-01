using PocketPlanet.Planet;
using UnityEngine;

namespace Military
{
	/// <summary>Its blows at one monster, one after the other and never the same twice.</summary>
	internal sealed class RobotDuel
	{
		const float ChestHeight = .95f;
		const float BeamSeconds = .55f;
		const float TrailSeconds = .25f;

		readonly BlockZillaBehaviour monster;
		RobotBlow blow;
		float age;
		bool hasLanded;

		internal RobotDuel(BlockZillaBehaviour monster)
		{
			this.monster = monster;
			Prepare();
		}

		bool IsStriking => age < blow.Seconds;
		internal RobotPose Pose => blow.At(age);

		internal void Fight()
		{
			age += Time.deltaTime;
			if (!hasLanded && age >= blow.Lands)
				Land();
			if (age >= RobotRules.BlowInterval)
				Prepare();
		}

		internal void Show(RobotEffects effects)
		{
			effects.Swing(blow.Weapon == RobotWeapon.Blade && Mathf.Abs(age - blow.Lands) < TrailSeconds);
			if (blow.Weapon == RobotWeapon.Beam && IsStriking)
				effects.Beam(Chest, BeamPower);
		}

		float BeamPower => Mathf.Clamp01(Mathf.Min((age - blow.Lands) / .06f + 1f, (blow.Lands + BeamSeconds - age) / .15f));

		void Prepare()
		{
			var last = blow;
			while (blow == last)
				blow = RobotBlow.All[Random.Range(0, RobotBlow.All.Length)];
			age = 0f;
			hasLanded = false;
		}

		void Land()
		{
			hasLanded = true;
			ArmyRules.Hurt(monster, RobotRules.Blow);
			var place = Chest;
			if (blow.Weapon == RobotWeapon.Shield)
				ComicPunch.Show(place, monster.transform.up);
			else
				Blast.At(place, .28f, GiantRobot.InFront + 1);
			AudioManager.Active?.At(SoundOf(blow.Weapon), place, .36f);
		}

		static Cue SoundOf(RobotWeapon weapon) => weapon switch
		{
			RobotWeapon.Blade => Cue.Swipe,
			RobotWeapon.Shield => Cue.Strike,
			_ => Cue.Impact
		};

		// The side of the monster that faces it.
		Vector3 Chest => monster.transform.position + monster.transform.up * ChestHeight - monster.transform.right * .3f;
	}
}
