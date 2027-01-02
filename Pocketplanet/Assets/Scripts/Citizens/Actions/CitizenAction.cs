using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Buildings;

namespace Citizens.Actions{

    public enum WalkDirection
    {
        Left = 1,
        Right = -1,
        Stationary = 0
    }

	public abstract class CitizenAction{

		public CitizenAction previousAction;

		public GameObject CurrentActionTarget;
		protected Transform targetPosition;

		public CitizenBehaviour Self;

		public bool actionPaused = false;

        protected WalkDirection direction = WalkDirection.Stationary;
		protected float ObjectiveRange = 0.15f;

		protected float actionTimer;
		protected float timer;

		public bool isBusy = false;
		public bool returningHome = false;


        //remember to use hashes for animation states
        protected Animator animator;

		public bool ActionCompleted;

		public virtual bool GetNewTarget()
		{
			return false;
		}

		public virtual bool GetNewTarget(List<GameObject> targets)
        {
			if (targets == null) {
				return false;
			}

			if (targets.Contains(Self.gameObject))
			{
				targets.Remove(Self.gameObject);   
			}

            if (targets.Count == 0)
            {
				StopAction ();
				return false;
            }
            var randSelection = Random.Range(0, targets.Count);
            CurrentActionTarget = targets[randSelection];
			isBusy = true;
			return true;
        }

		public GameObject FindClosestTarget(List<GameObject> targets)
		{
			Vector3 currentPos = Self.transform.position;

			GameObject tMin = null;
			float minDist = Mathf.Infinity;

			foreach (var target in targets) {
				float dist = Vector3.Distance (target.transform.position, currentPos);
				if (dist < minDist) {
					tMin = target;
					minDist = dist;
				}
			}

			return tMin;
		}

		protected void FindDirectionToTarget(Vector2 targetPosition)
        {
            Face(Vector2.Dot(targetPosition, Self.transform.right) < 0 ? WalkDirection.Left : WalkDirection.Right);
        }

		void Face(WalkDirection facing)
		{
			direction = facing;
			Turn(Self, facing);
        }

		internal static void Turn(CitizenBehaviour person, WalkDirection facing) =>
			person.transform.GetChild(0).localRotation = Quaternion.Euler(0f, facing == WalkDirection.Left ? 180f : 0f, 0f);

        protected void MoveToTarget(float speedModifier)
        {
			if (Self.CurrentSubState != SubState.Moving) {
				Self.CurrentSubState = SubState.Moving;
			}

			var result = Self.Travel.Step(targetPosition, 5 * Time.deltaTime * speedModifier);
			if (result == TravelResult.Unreachable)
				OnUnreachable();
			else if (result == TravelResult.TurnedAway)
				OnTurnedAway();
			else if (Self.Travel.Heading != 0)
				Face(Self.Travel.Heading > 0 ? WalkDirection.Left : WalkDirection.Right);
        }

		/// <summary>There is no way to the target from here.</summary>
		protected virtual void OnUnreachable() => StopAction();

		/// <summary>There is a way, but every waiting room on it is full.</summary>
		protected virtual void OnTurnedAway()
		{
			Self.Travel.StayLocal();
			StopAction();
		}

		protected void WaitOutside()
		{
			Self.CurrentSubState = SubState.Waiting;
			if (Self.anim != null && Self.anim.isInitialized)
				Self.anim.SetInteger("Movement", 0);
		}

		/// <summary>How far from the target a vehicle should stop.</summary>
		internal virtual float StandOff => 0f;

		public void StartRunning()
		{
			if (!Self.isRunning) {
				Self.isRunning = true;
				Self.CurrentMoveSpeed = Self.RunningSpeed;
			}
		}

		public void StopRunning()
		{
			if (Self.isRunning) {
				Self.isRunning = false;
				Self.CurrentMoveSpeed = Self.WalkingSpeed;
			}
		}

		protected bool ReachedTarget(GameObject self, Vector2 targetDestination)
        {
			var dist = Vector2.Distance(self.transform.position, targetDestination);
            //Find threshold such that it fits with the target
			if (dist < ObjectiveRange)
            {
                direction = 0;
                return true;
            }

            return false;
        }

		protected float GetDistanceToTarget(GameObject self, Vector2 target)
		{
			var dist = Vector2.Distance(self.transform.position, target);

			return dist;
		}

		protected void ForceTargetToHalt(CitizenBehaviour target)
		{
			if (target.CurrentAction is TalkAction talk && target.CurrentState == ActionState.Talking)
				talk.ReleaseListener();
			if (target.CurrentAction != null) {
				target.CurrentAction.previousAction = target.CurrentAction;
			}
			target.CurrentAction = null;
		
			target.CurrentSubState = SubState.Waiting;
		}

		public void EnterBuilding(Building target) => EnterBuilding(target, true);

		protected void EnterBuilding(Building target, bool animate)
		{
			target.PeopleInside.Add(Self.gameObject);

			Self.inBuilding = true;
			Self.CurrentSubState = SubState.Waiting;

			if (animate)
				DoorstepWalk.In(Self, target);
			Self.SetPersonActive(false);
			isBusy = false;
		}

		public void ExitBuilding(Building target)
		{
			if (target != null)
				target.PeopleInside.Remove(Self.gameObject);
			Self.inBuilding = false;

			Self.SetPersonActive(true);
			DoorstepWalk.Out(Self, target);
		}
			
		public virtual void PauseAction(bool value)
		{
			if (animator == null)
				animator = Self.anim;
			if (animator != null && animator.isInitialized)
				animator.SetBool("ActionPaused", value);
            actionPaused = value;
		}

        public virtual void StopAction()
		{
			Self.CurrentState = ActionState.Idle;
			Self.CurrentSubState = SubState.Waiting;

			ActionCompleted = true;
			Self.CurrentAction = null;
		}

        public virtual void ExecuteAction()
        {
			if (actionPaused) {
				return;
			}

            if (animator == null)
            {
				animator = Self.anim;
            }

        }
	}
}

