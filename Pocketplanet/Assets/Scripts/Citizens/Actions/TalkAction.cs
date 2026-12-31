using UnityEngine;

namespace Citizens.Actions{

	public class TalkAction : CitizenAction {

		const float HaltDistance = 4f;

		readonly CitizenBehaviour listener;

		internal TalkingSpot Spot { get; private set; }

		public override void ExecuteAction ()
		{
			if (listener != null && listener.isStunned) {
				LeaveStunned();
				return;
			}
			if (!CanListen()) {
				StopAction();
				return;
			}
			if (actionPaused) {
				return;
			}

			base.ExecuteAction();

			if (GetDistanceToTarget(Self.gameObject, listener.transform.position) >= HaltDistance) {
				Spot = null;
				MoveToTarget(Self.CurrentMoveSpeed);
				return;
			}

			ForceTargetToHalt(listener);
			StandStill(listener);
			Spot ??= TalkingSpot.Find(Self, listener);
			if (Spot == null)
				StopAction();
			else if (Spot.Reached)
				Talk();
			else
				WalkToSpot();
		}

		bool CanListen() => listener != null && !listener.inBuilding &&
			listener.CurrentAction is not (HomeVisit or WorkVisit or SeekShelter or { actionPaused: true });

		void WalkToSpot()
		{
			Self.CurrentSubState = SubState.Moving;
			Turn(Self, Spot.WayThere);
			if (!Spot.Approach(5 * Time.deltaTime * Self.CurrentMoveSpeed))
				StopAction();
		}

		void Talk()
		{
			if (Self.CurrentState != ActionState.Talking)
				StartTalking();
			listener.CurrentState = ActionState.Talking;
			Turn(Self, Spot.SpeakerFacing);
			Turn(listener, Spot.ListenerFacing);
			SetTalking(Self, true);
			SetTalking(listener, true);

			timer += Time.deltaTime;
			if (timer <= actionTimer)
				return;
			StopAction();
			Self.mood.EnjoyChat();
			listener.mood.EnjoyChat();
		}

		void StartTalking()
		{
			Self.CurrentState = ActionState.Talking;
			Self.CurrentSubState = SubState.Waiting;
			StandStill(Self);
			if (CitizenVoices.CanSpeak(listener))
				AudioManager.Active?.Speak(Speech.Chat, Self);
		}

		// The animator leaves the talking pose for as long as someone is said to walk.
		static void StandStill(CitizenBehaviour person)
		{
			if (person.anim != null && person.anim.isInitialized)
				person.anim.SetInteger("Movement", 0);
		}

		static void SetTalking(CitizenBehaviour person, bool value)
		{
			if (person.anim != null && person.anim.isInitialized)
				person.anim.SetBool("IsTalking", value);
		}

		// Halting someone who is stunned would drop their StunAction and leave them stunned for good.
		void LeaveStunned()
		{
			if (listener.CurrentState == ActionState.Talking)
				listener.CurrentState = ActionState.Idle;
			SetTalking(listener, false);
			SetTalking(Self, false);
			base.StopAction();
		}

		internal void ReleaseListener()
		{
			if (listener == null || listener.CurrentState != ActionState.Talking || listener.CurrentAction != null)
				return;
			listener.CurrentState = ActionState.Idle;
			SetTalking(listener, false);
		}

		public override void StopAction()
		{
			base.StopAction ();
			SetTalking(Self, false);
			if (listener != null && listener.CurrentAction is not TalkAction)
				SetTalking(listener, false);
			ReleaseListener();
		}

		public TalkAction(CitizenBehaviour self, CitizenBehaviour target, float time)
		{
			Self = self;
			animator = self.anim;
			actionTimer = time;
			listener = target;
			if (target == null)
				return;
			CurrentActionTarget = target.gameObject;
			targetPosition = target.transform;
		}
	}
}
