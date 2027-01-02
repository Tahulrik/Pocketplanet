using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Military
{
	/// <summary>Drives to a monster by road, over bridges too, and shells it from a distance.</summary>
	internal sealed class Tank : WarMachine
	{
		const float AtHome = .05f;
		const float Patience = .5f;
		const float Kick = .06f;
		const float KickSeconds = .3f;
		const float TrackShake = .004f;

		float reload;
		float kick;
		bool isHolding;

		protected override int Magazine => ArmyRules.TankShells;
		protected override ShellModel Weapon => ShellModel.Cannon;
		protected override float Strength => ArmyRules.TankShell;
		protected override Vector2 Muzzle => new(.25f, .125f);

		internal override bool CanReach(BlockZillaBehaviour monster) => Reach.IsWithinDrive(Base, monster, ArmyRules.TankRange);

		protected override bool HasWayTo(BlockZillaBehaviour monster) =>
			!Reach.Roads.IsSea(Arc) && !float.IsInfinity(Reach.Roads.Walk(Arc, Reach.ArcOf(monster)));

		protected override void SetOff()
		{
			Height = RoadLanes.Kerb;
			reload = ArmyRules.TankReload / 2f;
			isHolding = false;
		}

		protected override void Attack()
		{
			float target = Reach.ArcOf(Monster);
			float left = Reach.Roads.Walk(Arc, target);
			float heading = Reach.Roads.Heading(Arc, target);
			reload -= Time.deltaTime;
			isHolding = left <= ArmyRules.TankDistance + (isHolding ? Patience : 0f);
			if (!isHolding)
				Drive(heading, left);
			else if (left < ArmyRules.TankTooClose)
				Drive(-heading, float.PositiveInfinity);
			Face(heading);
			if (!isHolding || reload > 0f || !Threats.IsInSight(Monster))
				return;
			reload = ArmyRules.TankReload;
			kick = 1f;
			Fire();
		}

		// A bridge that fell behind it would keep it out for good, so then it reports back at once.
		protected override bool GoHome()
		{
			float left = Reach.Roads.Walk(Arc, ExitArc);
			if (left <= AtHome || float.IsInfinity(left) || Reach.Roads.IsSea(Arc))
				return true;
			float heading = Reach.Roads.Heading(Arc, ExitArc);
			Face(heading);
			Drive(heading, left);
			return false;
		}

		void Drive(float heading, float left)
		{
			float step = heading * Mathf.Min(ArmyRules.TankSpeed * Time.deltaTime, left);
			if (Reach.Roads.IsSea(ArcRange.Wrap(Arc + step, Reach.Frame.Circumference)))
				return;
			Height = RoadLanes.Steer(Height, heading, left, Time.deltaTime);
			Advance(step);
			if (step != 0)
				CityAudio.Current?.Track(CityCue.Treads, transform.position, .18f);
		}

		protected override void Park() => Picture.enabled = false;

		protected override bool Vanish()
		{
			Blast.At(transform.position, .5f, Picture.sortingOrder);
			return true;
		}

		protected override void Show()
		{
			PlaceUpright();
			kick = Mathf.Max(0f, kick - Time.deltaTime / KickSeconds);
			float shake = isHolding ? 0f : TrackShake * Mathf.Sin(Time.time * 40f);
			transform.position = transform.TransformPoint(new Vector3(-Kick * kick, shake));
			Picture.sortingOrder = RoadLanes.OrderAt(Height);
		}
	}
}
