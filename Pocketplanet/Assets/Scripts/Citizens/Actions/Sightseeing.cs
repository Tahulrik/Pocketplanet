using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>Strolls over to something worth a look, turns to it and watches it for a while.</summary>
	internal sealed class Sightseeing : FreeTime
	{
		const float Precision = .01f;
		// An animal that wanders off is followed a little, but not further than this.
		const float Slack = .12f;
		const float LongestWalk = 12f;

		readonly Viewpoint view;
		float walked;

		internal Sightseeing(CitizenBehaviour self, Viewpoint view, float time)
		{
			Self = self;
			animator = self.anim;
			actionTimer = time;
			this.view = view;
			Self.SetPersonActive(true);
		}

		internal Viewpoint View => view;
		internal bool IsLooking { get; private set; }
		internal bool LooksUp => IsLooking && view.Sight.IsHigh;

		public override void ExecuteAction()
		{
			if (actionPaused)
				return;
			base.ExecuteAction();
			if (!view.Sight.IsThere)
			{
				StopAction();
				return;
			}
			float offset = ArcRange.SignedDelta(Reach.ArcOf(Self), view.Arc, Reach.Frame.Circumference);
			if (Mathf.Abs(offset) <= (IsLooking ? Slack : Precision))
				Look();
			else
				WalkOver(offset);
		}

		void WalkOver(float offset)
		{
			IsLooking = false;
			Self.CurrentSubState = SubState.Moving;
			Face(offset > 0f ? WalkDirection.Left : WalkDirection.Right);
			walked += Time.deltaTime;
			float left = Mathf.Abs(offset) / (Mathf.Deg2Rad * Reach.Frame.Radius);
			float step = LeisurelyDegrees * Time.deltaTime * Self.CurrentMoveSpeed;
			if (walked >= LongestWalk || !Self.Travel.Stroll((int)direction, Mathf.Min(step, left)))
				StopAction();
		}

		void Look()
		{
			IsLooking = true;
			Self.CurrentSubState = SubState.Waiting;
			Face(view.Facing);
			timer += Time.deltaTime;
			if (timer >= actionTimer)
				StopAction();
		}
	}
}
