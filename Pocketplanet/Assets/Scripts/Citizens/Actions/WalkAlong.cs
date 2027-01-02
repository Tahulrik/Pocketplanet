using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>Stays at somebody's side until they go into a building.</summary>
	internal sealed class WalkAlong : FreeTime
	{
		const float Near = .22f;
		const float Seconds = 6f;

		readonly CitizenBehaviour companion;

		internal WalkAlong(CitizenBehaviour person, CitizenBehaviour companion)
		{
			Self = person;
			this.companion = companion;
			animator = person.anim;
			actionTimer = Seconds;
			targetPosition = companion.transform;
			ObjectiveRange = Near;
			Self.SetPersonActive(true);
		}

		public override void ExecuteAction()
		{
			if (actionPaused)
				return;
			base.ExecuteAction();
			timer += Time.deltaTime;
			if (companion == null || companion.inBuilding || companion.CurrentAction is BuildingVisit || timer >= actionTimer)
				StopAction();
			else if (ReachedTarget(Self.gameObject, targetPosition.position))
				WaitOutside();
			else
				MoveToTarget(Self.CurrentMoveSpeed);
		}
	}
}
