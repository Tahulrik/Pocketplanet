using Military;
using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>A soldier on foot: keeps at shooting distance from a monster near the base and goes home when there is none.</summary>
	internal sealed class SoldierDuty : PublicServantAction
	{
		readonly Building_PublicService_MilitaryBase home;
		readonly Rifle rifle;
		BlockZillaBehaviour monster;
		float reload;
		bool isBackingOff;

		public SoldierDuty(Citizen_PublicServant_Soldier self, Building_PublicService_MilitaryBase home, BlockZillaBehaviour monster)
		{
			Self = self;
			animator = self.anim;
			rifle = self.Rifle;
			this.home = home;
			this.monster = monster;
			ExitBuilding(home);
			StartRunning();
		}

		public override void ExecuteAction()
		{
			base.ExecuteAction();
			if (actionPaused)
				return;
			if (!IsInReach(monster, home.ServiceRange + ArmyRules.Pursuit))
				monster = FindMonster();
			if (monster != null && !home.Recalls(Self, monster))
				Fight();
			else
				GoHome();
		}

		BlockZillaBehaviour FindMonster()
		{
			foreach (var one in Threats.Loose)
				if (IsInReach(one, home.ServiceRange))
					return one;
			return null;
		}

		bool IsInReach(BlockZillaBehaviour one, float range) =>
			Threats.IsLoose(one) && Reach.IsWithinWalk(home, one, range) && Reach.SameLand(Self, one);

		void Fight()
		{
			CurrentActionTarget = monster.gameObject;
			float offset = Target.Offset(Reach.ArcOf(Self), monster);
			float distance = Mathf.Abs(offset);
			float heading = offset > 0f ? 1f : -1f;
			isBackingOff = distance < (isBackingOff ? ArmyRules.SafeRange : ArmyRules.NearRange);
			if (distance > ArmyRules.FarRange && Walk(heading) || isBackingOff && Walk(-heading))
				return;
			StandStill();
			FindDirectionToTarget(monster.transform.position);
			if (distance <= ArmyRules.FarRange)
				Shoot();
		}

		// False at the shore, where they stand and shoot instead.
		bool Walk(float heading)
		{
			if (!Self.Travel.Stroll(heading, 5f * Time.deltaTime * Self.CurrentMoveSpeed))
				return false;
			Self.CurrentSubState = SubState.Moving;
			Turn(Self, heading > 0f ? WalkDirection.Left : WalkDirection.Right);
			return true;
		}

		void StandStill()
		{
			Self.CurrentSubState = SubState.Waiting;
			if (Self.anim != null && Self.anim.isInitialized)
				Self.anim.SetInteger("Movement", 0);
		}

		void Shoot()
		{
			reload -= Time.deltaTime;
			if (reload > 0f || !Threats.IsInSight(monster))
				return;
			reload = ArmyRules.SoldierReload * Random.Range(.85f, 1.15f);
			Shell.Fire(ShellModel.Bullet, rifle.Muzzle, Target.From(Reach.ArcOf(Self), monster),
				home.Strengthen(ArmyRules.SoldierShot), Self.GetComponent<Citizen>().layerIndex);
		}

		void GoHome()
		{
			StopRunning();
			CurrentActionTarget = home.gameObject;
			targetPosition = home.transform;
			if (!ReachedTarget(Self.gameObject, targetPosition.position))
			{
				MoveToTarget(Self.CurrentMoveSpeed);
				return;
			}
			EnterBuilding(home);
			home.Welcome(Self);
			StopAction();
		}

		protected override void OnUnreachable() => ReturnAtOnce();
	}
}
