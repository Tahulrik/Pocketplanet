using Buildings;
using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>A guest walks to a damaged building, stops in front of it and mends it bit by bit.</summary>
	internal sealed class MendBuilding : CitizenAction
	{
		const float HealthPerSecond = 4f;
		const float LongestWork = 20f;
		const float LongestWalk = 40f;

		readonly Building patient;
		float walked;

		internal MendBuilding(CitizenBehaviour mender, Building patient)
		{
			Self = mender;
			this.patient = patient;
			animator = mender.anim;
			CurrentActionTarget = patient.gameObject;
			targetPosition = patient.transform;
			Self.SetPersonActive(true);
		}

		/// <summary>The nearest damaged building that they can get to, or null.</summary>
		internal static Building FindPatient(CitizenBehaviour mender)
		{
			Building nearest = null;
			float distance = float.PositiveInfinity;
			foreach (var building in Object.FindObjectsByType<Building>())
			{
				if (!NeedsMending(building) || !Reach.CanReach(mender, building))
					continue;
				float squared = (building.transform.position - mender.transform.position).sqrMagnitude;
				if (squared >= distance)
					continue;
				nearest = building;
				distance = squared;
			}
			return nearest;
		}

		public override void ExecuteAction()
		{
			if (actionPaused)
				return;
			base.ExecuteAction();
			if (!NeedsMending(patient) || timer >= LongestWork || walked >= LongestWalk)
				StopAction();
			else if (ReachedTarget(Self.gameObject, targetPosition.position))
				Mend();
			else
				Approach();
		}

		void Approach()
		{
			walked += Time.deltaTime;
			MoveToTarget(Self.CurrentMoveSpeed);
		}

		void Mend()
		{
			WaitOutside();
			timer += Time.deltaTime;
			patient.Health = Mathf.Min(patient.MaxHealth, patient.Health + HealthPerSecond * Time.deltaTime);
			if (patient.Health < patient.MaxHealth)
				return;
			patient.MendOpenings();
			patient.RefreshActions();
			patient.RefreshCondition();
		}

		static bool NeedsMending(Building building) => building != null && building.Ready && building.TakesDamage
			&& !building.IsOnFire && !building.IsUnderRepair && building.Health < building.MaxHealth;
	}
}
