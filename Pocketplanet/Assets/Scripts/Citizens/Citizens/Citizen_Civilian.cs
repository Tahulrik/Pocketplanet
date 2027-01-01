using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Citizens.Actions;
using Buildings;

namespace Citizens
{
	[RequireComponent (typeof (HostileCitizenTarget))]

	public partial class Citizen_Civilian : CitizenBehaviour {
		
		HostileCitizenTarget targetScript;
		public GameObject tempTarget;

		public ShoppingNeeds Needs { get; } = new();
		PersonWealth wealth;
		internal PersonWealth Wealth => wealth ??= new PersonWealth(this);
		bool waiting = false;
		bool hadTimeOff;
		const float OutingChance = 0.25f;
		const float AttractionChance = .6f;
		const float BankChance = .2f;
		int errands;
		internal Jobs.Job Job { get; set; }
		internal Building LastWorkplace { get; set; }
		/// <summary>The post the player keeps them in. They take no other work.</summary>
		internal Jobs.JobPost KeptAt { get; set; }
		PrivateCar car;
		internal PrivateCar Car => Needs.OwnsCar && Reach.Land != null ? car ??= new PrivateCar(this) : null;
		internal float RestedAt { get; set; }
		/// <summary>The last chat somebody came over for.</summary>
		internal TalkAction Invitation { get; set; }
		internal bool IsInvited => Invitation is { IsOngoing: true };
		protected override void OnDestroy()
		{
			if (CurrentAction is TalkAction talk && CurrentState == ActionState.Talking)
				talk.ReleaseListener();
			ForgetVisit();
			car?.Retire();
			base.OnDestroy();
		}

		protected override void Start()
		{
			targetScript = GetComponent<HostileCitizenTarget> ();

			base.Start ();
			Needs.Start();
			gameObject.AddComponent<WealthOutfit>();

			targetScript.SetValidTarget (true);
			if (AwaitsSavedState)
				return;


			if (HomeBuilding is Building_Normal_Residence home && home.IsOperational && !home.IsOnFire)
				Visit(home);
			else
				GetNewTask();
		}

		protected override void Update ()
		{
			TrackVisit();
			base.Update();
			if (CurrentAction != null || IsInvited)
				return;
			if (CurrentState == ActionState.Talking)
				StopListening();
			if (CurrentState == ActionState.Idle && !waiting)
			{
				StartCoroutine(WaitFor(Random.Range(.4f, 1.5f)));
				waiting = true;
			}
		}

		// Whoever spoke to them fainted, was called away or is gone.
		void StopListening()
		{
			CurrentState = ActionState.Idle;
			TalkAction.SetTalking(this, false);
		}

        IEnumerator WaitFor(float time)
        {
			anim.SetInteger ("Movement", 0);
			CurrentSubState = SubState.Waiting;
			CurrentState = ActionState.Idle;
            yield return new WaitForSeconds(time);
			if (CurrentState == ActionState.Idle && CurrentAction == null && !IsInvited)
				GoOn();
			waiting = false;
        }

		// A little time off between two tasks.
		void GoOn()
		{
			hadTimeOff = !hadTimeOff && IsUpAndAbout;
			if (hadTimeOff)
				CurrentAction = Pastime.For(this);
			else
				GetNewTask();
		}

		bool IsUpAndAbout => !inBuilding && !isStunned && !Travel.Riding && CurrentState == ActionState.Idle &&
			stats.CurrentStatus is Status.Alive or Status.Injured;

		void Visit(Building_Normal_Residence home)
		{
			CurrentAction = new HomeVisit(this, home);
		}

		Building_Normal_Residence Destination(Building_Normal_Residence home)
		{
			if (Random.value >= 0.25f)
				return home;
			var nearest = home;
			float distance = float.PositiveInfinity;
			foreach (var other in WorldObjects.People)
			{
				if (other == null || !other.inBuilding || !(other.CurrentAction is HomeVisit)
					|| !(other.HomeBuilding is Building_Normal_Residence neighbour) || neighbour == home || neighbour == null)
					continue;
				float squared = (transform.position - neighbour.transform.position).sqrMagnitude;
				if (squared >= distance || !HomeVisit.CanHost(neighbour) || !Reach.CanReach(this, neighbour))
					continue;
				nearest = neighbour;
				distance = squared;
			}
			return nearest;
		}

		CitizenAction Outing()
		{
			if (Random.value < AttractionChance && AttractionBuilding.Pick(this) is { } attraction)
				return new AttractionTrip(this, attraction);
			if (PlanetDistricts.Current?.Orbit.PortFor(this) is { } port)
				return port.Book(this);
			return Resort.Pick(this) is { } resort ? new ResortVisit(this, resort) : null;
		}

        public override void GetNewTask()
        {
			if (inBuilding || CurrentState == ActionState.Visiting)
				return;
			// Shops and workplaces can have backup power while the home is dark.
			CurrentAction = Needs.Errand(this) ?? (CitizenAction)Job?.Commute();
			if (CurrentAction != null || HomeBuilding != null && !HomeBuilding.IsOperational)
				return;
			if (HomeBuilding is Building_Normal_Residence home && !home.IsOnFire && Reach.CanReach(this, home) && ++errands >= 3)
			{
				errands = 0;
				Visit(Destination(home));
				return;
			}
			if (Random.value < OutingChance && Outing() is { } outing)
			{
				CurrentAction = outing;
				return;
			}
            var rand = Random.Range(1, 4);

            if (rand == 1)
            {
				CurrentAction = TalkPartner.Find(this) is { } partner ? new TalkAction(this, partner, Random.Range(5f, 15f)) : null;
            }
            if (rand == 2 || rand == 1 && CurrentAction == null)
            {
                CurrentAction = Pastime.For(this);
            }
            if (rand == 3)
            {
                var store = (Random.value < BankChance ? ShoppingNeeds.Bank(this) : null) ?? ShoppingNeeds.Destination(this, Goods.None);
                if (store == null)
                {
                    return;
                }
                CurrentAction = new BuyFromStore(this, store);
            }

        }
	}
}
