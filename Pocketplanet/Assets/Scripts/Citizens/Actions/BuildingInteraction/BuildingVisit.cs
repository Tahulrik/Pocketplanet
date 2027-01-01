using Buildings;
using UnityEngine;

namespace Citizens.Actions
{
	public abstract class BuildingVisit : CitizenAction
	{
		readonly Building destination;
		bool inside;

		protected BuildingVisit(CitizenBehaviour person, Building building, float duration)
		{
			Self = person;
			destination = building;
			CurrentActionTarget = building.gameObject;
			targetPosition = building.transform;
			animator = person.anim;
			actionTimer = duration;
		}

		protected bool Inside => inside;
		internal float Remaining => actionTimer - timer;
		protected virtual bool CanEnter => true;
		protected virtual bool CanStay => destination.IsOperational && !destination.IsOnFire;
		protected virtual void OnArrival() { }
		protected abstract void OnDeparture(bool completed);

		public sealed override void ExecuteAction()
		{
			if (destination == null || !CanStay)
			{
				StopAction();
				return;
			}
			if (actionPaused)
				return;
			if (!inside)
			{
				Approach();
				return;
			}
			timer += Time.deltaTime;
			if (timer >= actionTimer)
				StopAction();
		}

		void Approach()
		{
			if (!ReachedTarget(Self.gameObject, targetPosition.position))
			{
				MoveToTarget(Self.CurrentMoveSpeed);
				return;
			}
			if (!CanEnter || Self.inBuilding)
			{
				StopAction();
				return;
			}
			inside = true;
			EnterBuilding(destination);
			OnArrival();
		}

		public void Leave()
		{
			if (!inside)
				return;
			inside = false;
			int before = Self.mood.Happiness;
			OnDeparture(timer >= actionTimer);
			int change = Self.mood.Happiness - before;
			timer = 0f;
			ExitBuilding(destination);
			HappinessSymbol.Show(Self, change);
		}

		public void ForgetGuest()
		{
			if (inside && destination != null)
				destination.PeopleInside.Remove(Self.gameObject);
		}

		public sealed override void StopAction()
		{
			Leave();
			base.StopAction();
		}
	}
}
