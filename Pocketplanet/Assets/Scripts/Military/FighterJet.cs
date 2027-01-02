using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Military
{
	/// <summary>Lifts off straight from its roof and circles a monster, in front of it on the low pass and behind it on the high one.</summary>
	internal sealed class FighterJet : WarMachine
	{
		// Above the monster's own flames, which are drawn over its body.
		const int InFront = 4000;
		const int Behind = 0;
		const float HalfLoop = 2.5f;
		const float LoopHeight = 1.45f;
		const float LoopDepth = .5f;
		const float LoopSpeed = 1.7f;
		const float FiringPoint = .7f;
		const float Clear = 1.3f;
		const float Cruise = 2f;
		const float ClimbSpeed = 1.6f;
		const float Near = .05f;
		const float LiftHeight = .45f;
		const float LiftShare = .5f;
		const float NarrowTurn = .3f;
		const float ClimbAway = 7f;

		Perch perch;
		Afterburner burner;
		float angle;
		bool isCircling;
		bool isLifting;

		protected override int Magazine => ArmyRules.JetMissiles;
		protected override ShellModel Weapon => ShellModel.Missile;
		protected override float Strength => ArmyRules.JetMissile;
		protected override Vector2 Muzzle => new(0f, .01f);

		internal override bool CanReach(BlockZillaBehaviour monster) => true;
		internal void Scramble(CitizenBehaviour pilot, Buildings.AlienShip ship) => Intercept(pilot, ship);

		internal void StandsOn(Transform deck)
		{
			perch = new Perch(deck);
			burner = Afterburner.Fit(transform);
			Park();
		}

		protected override void SetOff()
		{
			Arc = perch.Place.Arc;
			Height = perch.Place.Height;
			perch.Release(transform);
			Picture.sortingOrder = InFront;
			isCircling = false;
			isLifting = true;
			Face(Target.Offset(Arc, Enemy));
		}

		protected override void OnNewTarget()
		{
			isCircling = false;
			Picture.sortingOrder = InFront;
		}

		protected override void Attack()
		{
			if (isLifting)
				LiftOff();
			else if (isCircling)
				Circle();
			else
				Approach();
		}

		void LiftOff()
		{
			Height += ClimbSpeed * LiftShare * Time.deltaTime;
			isLifting = Height < perch.Place.Height + LiftHeight;
		}

		void Approach()
		{
			float offset = Target.Offset(Arc, Enemy);
			float side = offset > 0f ? -1f : 1f;
			isCircling = FlyTo(Reach.ArcOf(Enemy) + side * HalfLoop, LoopHeight);
			angle = side > 0f ? 0f : Mathf.PI;
		}

		// The sine is how near the viewer it is, so it changes layers at the far ends, clear of the monster.
		void Circle()
		{
			float before = angle;
			angle = Mathf.Repeat(angle + LoopSpeed * Time.deltaTime, 2f * Mathf.PI);
			float depth = Mathf.Sin(angle);
			Arc = ArcRange.Wrap(Reach.ArcOf(Enemy) + Mathf.Cos(angle) * HalfLoop, Reach.Frame.Circumference);
			Height = LoopHeight - LoopDepth * depth;
			Picture.sortingOrder = depth >= 0f ? InFront : Behind;
			Face(-depth, Mathf.Max(NarrowTurn, Mathf.Abs(depth)));
			if (IsPassing(before) && InSight)
				Fire();
		}

		// Once on every pass, on the way in.
		bool IsPassing(float before) =>
			Mathf.Repeat(before, Mathf.PI) < FiringPoint && Mathf.Repeat(angle, Mathf.PI) >= FiringPoint;

		protected override bool GoHome()
		{
			if (IsBehindMonster)
			{
				FlyOn();
				return false;
			}
			Picture.sortingOrder = InFront;
			return FlyTo(perch.Place.Arc, perch.Place.Height);
		}

		// It would cut through the monster if it came to the front here.
		bool IsBehindMonster => Picture.sortingOrder == Behind && Enemy != null && Mathf.Abs(Target.Offset(Arc, Enemy)) < Clear;

		void FlyOn() => Advance(-Mathf.Sign(transform.localScale.x) * ArmyRules.JetSpeed * Time.deltaTime);

		/// <summary>High up on the way, down to the given height at the end. True once it is there.</summary>
		bool FlyTo(float arc, float height)
		{
			float offset = ArcRange.SignedDelta(Arc, arc, Reach.Frame.Circumference);
			float left = Mathf.Abs(offset);
			float speed = ArmyRules.JetSpeed * Mathf.Clamp(left, .25f, 1f);
			if (left > Near)
			{
				float step = Mathf.Min(speed * Time.deltaTime, left);
				Advance(Mathf.Sign(offset) * step);
				Face(offset);
				left -= step;
			}
			float aim = left <= Near ? height : Mathf.Max(height, Mathf.Min(Cruise, height + left));
			Height = Mathf.MoveTowards(Height, aim, ClimbSpeed * Time.deltaTime);
			return left <= Near && Mathf.Abs(Height - height) <= Near;
		}

		protected override bool Flies => true;
		protected override void OnHit() => burner.Off();

		protected override void Park()
		{
			burner.Off();
			Picture.enabled = true;
			perch.Take(Picture);
		}

		// Without a roof to land on it climbs out of sight.
		protected override bool Vanish()
		{
			Height += ClimbSpeed * 2f * Time.deltaTime;
			FlyOn();
			return Height > ClimbAway;
		}

		protected override void Show()
		{
			PlaceUpright();
			burner.Burn(Picture.sortingOrder, isLifting);
			CityAudio.Current?.At(CityCue.Jet, transform.position, .22f, 5);
		}
	}
}
