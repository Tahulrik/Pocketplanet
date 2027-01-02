using System.Collections.Generic;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Military
{
	/// <summary>The robot while it is out of its hangar: it flies to a monster, holds it up and fights it, and goes home.</summary>
	internal sealed class GiantRobot : MonoBehaviour, IMonsterRival
	{
		/// <summary>Above the monster and its effects, below the jets.</summary>
		internal const int InFront = 3000;
		const float WakeSeconds = 1.2f;
		const float FallenSeconds = 4f;
		const float PoseSpeed = 5f;
		const float LeaveSeconds = .8f;
		const float HoverHeight = .14f;
		const float OutOfSight = 8f;

		static readonly List<GiantRobot> active = new();

		enum State { Waking, Flying, Fighting, Fallen, Returning, Leaving }

		RobotBay bay;
		RobotCondition condition;
		RobotRig rig;
		RobotFlight flight;
		RobotEffects effects;
		RobotDuel duel;
		BlockZillaBehaviour monster;
		RobotPose pose = RobotPose.Asleep;
		State state;
		float age;
		float away;
		float thrust;

		public bool IsStanding => this != null && state == State.Fighting;
		public Vector3 Place => transform.position;
		internal float HealthShare => condition.Health / RobotRules.Health;

		internal static GiantRobot Wake(RobotBay bay, RobotCondition condition, BlockZillaBehaviour monster)
		{
			var robot = new GameObject("Giant robot").AddComponent<GiantRobot>();
			robot.gameObject.AddComponent<WorldActor>().Introduce("Giant robot", airborne: true);
			robot.bay = bay;
			robot.condition = condition;
			robot.monster = monster;
			robot.rig = new RobotRig(robot.gameObject) { IsArmed = false };
			robot.effects = new RobotEffects(robot.transform, robot.rig);
			robot.flight = new RobotFlight(bay.Place);
			robot.Show();
			AudioManager.Active?.At(Cue.Launch, robot.transform.position, .3f);
			return robot;
		}

		/// <summary>Two robots would fight on the same spot.</summary>
		internal static bool IsAfter(BlockZillaBehaviour monster)
		{
			foreach (var robot in active)
				if (robot.monster == monster)
					return true;
			return false;
		}

		void OnEnable() => active.Add(this);
		void OnDisable() => active.Remove(this);

		internal string Describe() => $"{Doing}\nHealth {condition.Health:0} / {RobotRules.Health:0}";

		string Doing => state switch
		{
			State.Waking => "Waking up",
			State.Flying => "On its way to Blockzilla",
			State.Fighting => "In combat",
			State.Fallen => "Knocked out",
			State.Returning => "Going home",
			_ => "Lost its hangar"
		};

		public void TakeHit(float amount)
		{
			if (state != State.Fighting || GodMode.ProtectCity)
				return;
			condition.Hurt(amount);
			if (condition.IsDown)
				Fall();
		}

		void Update()
		{
			if (Time.deltaTime <= 0f)
				return;
			age += Time.deltaTime;
			Act();
			if (this != null)
				Show();
		}

		void Act()
		{
			switch (state)
			{
				case State.Waking: WakeUp(); break;
				case State.Flying: Approach(); break;
				case State.Fighting: Fight(); break;
				case State.Fallen: Recover(); break;
				case State.Returning: Return(); break;
				case State.Leaving: Leave(); break;
			}
		}

		void WakeUp()
		{
			rig.Glow = Mathf.Clamp01(age / WakeSeconds);
			if (age < WakeSeconds)
				return;
			rig.IsArmed = true;
			Enter(State.Flying);
		}

		void Approach()
		{
			if (!FindMonster())
				return;
			MoveLimbs(RobotPose.InFlight);
			if (flight.FlyTo(PlaceBeside(monster)))
				Engage();
		}

		void Engage()
		{
			Enter(State.Fighting);
			duel = new RobotDuel(monster, this);
			monster.Intercept(this);
			GroundImpact.Play(transform, .9f);
			AudioManager.Active?.At(Cue.Stomp, transform.position, .4f);
		}

		void Fight()
		{
			if (!Threats.IsInSight(monster) || flight.DistanceTo(Reach.ArcOf(monster)) > RobotRules.OutOfReach)
			{
				Disengage();
				Enter(State.Flying);
				return;
			}
			duel.Fight();
			if (duel != null)
				MoveLimbs(duel.Pose);
		}

		void Disengage()
		{
			duel = null;
			if (monster != null)
				monster.Release(this);
		}

		void Fall()
		{
			duel = null;
			monster = null;
			Enter(State.Fallen);
			AudioManager.Active?.At(Cue.Stomp, transform.position, .4f);
		}

		void Recover()
		{
			MoveLimbs(RobotPose.OnItsKnees);
			rig.Glow = Mathf.MoveTowards(rig.Glow, .2f, Time.deltaTime);
			if (age >= FallenSeconds)
				GoHome();
		}

		void GoHome() => Enter(bay.Exists ? State.Returning : State.Leaving);

		void Return()
		{
			if (!bay.Exists)
				Enter(State.Leaving);
			else if (!condition.IsDown && FindNext() is { } next)
			{
				monster = next;
				Enter(State.Flying);
			}
			else if (Dock())
			{
				bay.Receive();
				Destroy(gameObject);
			}
		}

		bool Dock()
		{
			bool isHome = flight.FlyTo(bay.Place);
			MoveLimbs(away > 0f ? RobotPose.InFlight : RobotPose.Asleep);
			return isHome && away <= 0f;
		}

		void Leave()
		{
			MoveLimbs(RobotPose.InFlight);
			flight.Climb();
			if (flight.Height > OutOfSight)
				Destroy(gameObject);
		}

		bool FindMonster()
		{
			if (Threats.IsInSight(monster))
				return true;
			monster = FindNext();
			if (monster == null)
				GoHome();
			return monster != null;
		}

		BlockZillaBehaviour FindNext() => Lookout.NearestFree(flight.Arc);

		// To the left, where arcs grow. Blockman fights on the other side.
		static PlanetCoord PlaceBeside(BlockZillaBehaviour monster)
		{
			float arc = ArcRange.Wrap(Reach.ArcOf(monster) + RobotRules.Reach, Reach.Frame.Circumference);
			return new PlanetCoord(arc, Reach.Land.IsSea(arc) ? HoverHeight : 0f);
		}

		void Enter(State next)
		{
			state = next;
			age = 0f;
		}

		void MoveLimbs(RobotPose goal) => pose = duel != null ? goal : RobotPose.Between(pose, goal, 1f - Mathf.Exp(-PoseSpeed * Time.deltaTime));

		void Show()
		{
			rig.Take(pose);
			PlaceInWorld();
			bool hovers = state == State.Fighting && flight.Height > HoverHeight / 2f;
			bool flies = state is State.Flying or State.Returning or State.Leaving;
			thrust = Mathf.MoveTowards(thrust, flies ? 1f : hovers ? .5f : 0f, 3f * Time.deltaTime);
			effects.Burn(thrust, flight.Heading);
			duel?.Show(effects);
			if (condition.IsDown)
				effects.Smoulder();
			effects.Present();
			if (flies)
				AudioManager.Active?.Fly(transform.position, .6f, rocket: true);
		}

		// In its hangar it has the size and shade of the row the hangar stands in.
		void PlaceInWorld()
		{
			bool isHome = bay.Exists && (state == State.Waking || state == State.Returning && flight.DistanceTo(bay.Place.Arc) < .5f);
			away = Mathf.MoveTowards(away, isHome ? 0f : 1f, Time.deltaTime / LeaveSeconds);
			transform.SetPositionAndRotation(flight.Place, flight.Upright);
			transform.localScale = Vector3.one * Mathf.Lerp(bay.Scale, 1f, away);
			rig.Tint = Color.Lerp(bay.Tint, Color.white, away);
			rig.Order = away > 0f ? InFront : bay.Order;
		}
	}
}
