using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>A walk without a goal. They turn around now and then, and always at the shore.</summary>
	public class IdleMovement : FreeTime
	{
		float newDirectionTime;
		float directionTimer;

		public IdleMovement(CitizenBehaviour self, float time)
		{
			Self = self;
			animator = self.anim;
			actionTimer = time;
			Self.SetPersonActive(true);
			GetNewDirection();
		}

		public override void ExecuteAction()
		{
			if (actionPaused)
				return;
			base.ExecuteAction();
			timer += Time.deltaTime;
			if (timer >= actionTimer)
			{
				StopAction();
				return;
			}
			directionTimer += Time.deltaTime;
			if (directionTimer >= newDirectionTime)
				GetNewDirection();
			Move(Self.CurrentMoveSpeed);
		}

		void Move(float speedModifier)
		{
			Self.CurrentSubState = SubState.Moving;
			if (!Self.Travel.Stroll((int)direction, LeisurelyDegrees * Time.deltaTime * speedModifier))
				direction = (WalkDirection)(-(int)direction);
			Face(direction);
		}

		void GetNewDirection()
		{
			direction = Random.value >= .5f ? WalkDirection.Left : WalkDirection.Right;
			directionTimer = 0;
			newDirectionTime = Random.Range(5f, 15f);
		}
	}
}
