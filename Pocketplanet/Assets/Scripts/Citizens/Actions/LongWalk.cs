using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>One does simply walk from shore to shore. They only turn around where the land ends.</summary>
	internal sealed class LongWalk : FreeTime
	{
		const float Seconds = 60f;

		internal LongWalk(CitizenBehaviour walker)
		{
			Self = walker;
			animator = walker.anim;
			actionTimer = Seconds;
			Self.SetPersonActive(true);
			direction = Random.value < .5f ? WalkDirection.Left : WalkDirection.Right;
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
			Self.CurrentSubState = SubState.Moving;
			if (!Self.Travel.Stroll((int)direction, LeisurelyDegrees * Time.deltaTime * Self.CurrentMoveSpeed))
				direction = (WalkDirection)(-(int)direction);
			Face(direction);
		}
	}
}
