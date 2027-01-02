using Buildings;
using Citizens.Actions;
using UnityEngine;

namespace Citizens
{
	/// <summary>Somebody who comes to take what belongs to others. Nobody keeps the loot, it is lost to the city.</summary>
	public abstract class Citizen_Criminal : CitizenBehaviour
	{
		internal static event System.Action<Citizen_Criminal> Arrived;

		readonly HeldVictim victim = new();
		float nextCrime;
		internal float Rest => Mathf.Max(0, nextCrime - Time.time);
		internal bool Protected => HomeBuilding is Building_Normal { Hideout: { Active: true } site }
			&& site.IsFamily == (this is Citizen_Criminal_Mafia);

		internal void PlanCrime()
		{
			if (Offences.Ready)
				FindTarget();
			else
				LayLow();
		}

		protected abstract void FindTarget();

		internal bool BeginOffence()
		{
			if (TryCommitCrime())
				return true;
			LayLow();
			return false;
		}

		internal void LayLow()
		{
			CurrentAction?.StopRunning();
			CurrentAction?.StopAction();
			CurrentAction = null;
			CurrentState = ActionState.Idle;
			CurrentSubState = SubState.Waiting;
			nextCrime = Time.time + 90f;
		}

		internal void Resume(float wait, bool wanted)
		{
			nextCrime = Time.time + wait;
			committedCrime = wanted;
		}

		/// <summary>Makes somebody stand still for this frame.</summary>
		internal void Hold(CitizenBehaviour person) => victim.Hold(person);

		protected override void Start()
		{
			base.Start();
			if (Saving.CitySaver.IsLoading)
				return;
			if (CurrentAction == null && Rest == 0)
				PlanCrime();
			Arrived?.Invoke(this);
		}

		protected override void Update()
		{
			if (Saving.CitySaver.IsLoading)
				return;
			if (HomeBuilding == null || !HomeBuilding.Ready)
			{
				HomeBuilding = GameHandler.Instance?.Treasury.Bank;
				if (HomeBuilding == null)
					HomeBuilding = Building_Normal_Residence.All.Find(home => home != null && home.Ready);
			}
			if (CurrentAction == null && Rest == 0 && !inBuilding && HomeBuilding != null && Offences.Ready
				&& stats.CurrentStatus is Status.Alive or Status.Injured)
				PlanCrime();
			base.Update();
			victim.ReleaseUnlessRenewed();
		}

		// What they are doing notices by itself that its building is gone.
		protected override void TargetDestroyed(GameObject building) { }

		protected override void OnDestroy()
		{
			victim.Release();
			var target = Errand?.CurrentActionTarget;
			if (inBuilding && target != null && target.TryGetComponent<Building>(out var place))
				place.PeopleInside.Remove(gameObject);
			base.OnDestroy();
		}
	}
}
