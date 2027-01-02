using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens.Actions{

	public class TalkAction : CitizenAction {

		internal const float HaltDistance = 4f;

		CitizenBehaviour listener;

		internal TalkingSpot Spot { get; private set; }

		/// <summary>Whether the speaker is still talking or coming over.</summary>
		internal bool IsOngoing => Self != null && Self.CurrentAction == this && CitizenVoices.CanSpeak(Self);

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
				SeekOut();
				return;
			}

			ForceTargetToHalt(listener);
			StandStill(listener);
			if (listener is Citizen_Civilian civilian)
				civilian.Invitation = this;
			FaceSpeaker();
			Spot ??= TalkingSpot.Find(Self, listener);
			if (Spot == null)
				StopAction();
			else if (Spot.Reached)
				Talk();
			else
				WalkToSpot();
		}

		// Somebody far away may have found something else to do, and then somebody else may have time.
		void SeekOut()
		{
			if (!TalkPartner.IsFree(listener) && FindOther() is { } other)
				Address(other);
			MoveToTarget(Self.CurrentMoveSpeed);
		}

		void Address(CitizenBehaviour person)
		{
			listener = person;
			CurrentActionTarget = person.gameObject;
			targetPosition = person.transform;
		}

		void FaceSpeaker() => Turn(listener, ArcRange.SignedDelta(Reach.ArcOf(listener), Reach.ArcOf(Self), Reach.Frame.Circumference) > 0f
			? WalkDirection.Left : WalkDirection.Right);

		bool CanListen() => listener != null && !listener.inBuilding && !listener.Travel.Riding &&
			listener is not Citizen_Civilian { Sickness: not null } &&
			listener.CurrentAction is not (HeroDuty or HomeVisit or WorkVisit or SeekShelter or ResidentOffence or { actionPaused: true });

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
			SetTalking(Self, true);
			SetTalking(listener, true);

			timer += Time.deltaTime;
			if (timer <= actionTimer)
				return;
			StopAction();
			Conclude(listener);
		}

		/// <summary>Somebody else to talk to when the first one got busy, or null.</summary>
		protected virtual CitizenBehaviour FindOther() => TalkPartner.Find(Self);

		/// <summary>What they get out of it.</summary>
		protected virtual void Conclude(CitizenBehaviour person)
		{
			Self.mood.EnjoyChat();
			person.mood.EnjoyChat();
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

		internal static void SetTalking(CitizenBehaviour person, bool value)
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
			if (target != null)
				Address(target);
		}
	}
}
