using System.Collections.Generic;
using UnityEngine;
using Buildings;

namespace Citizens.Actions
{
	public class CatchCriminal : PublicServantAction {

		enum Stage { Pursuing, Arresting, Escorting, Booking, Returning }

		const float BookingTime = 2f;
		const float RecheckInterval = 1f;
		const float ArrestReach = .5f;

		readonly Citizen_PublicServant_PoliceOfficer officer;
		readonly Building_PublicService_PoliceStation station;
		readonly ParticleSystem gunParticle;

		CitizenBehaviour suspect;
		Building searchedBuilding;
		Stage stage;
		bool calledOut;
		float shotDelay;
		Vector3 escortOffset;

		public CatchCriminal(CitizenBehaviour self, CitizenBehaviour target)
		{
			Self = self;
			animator = self.anim;
			officer = self as Citizen_PublicServant_PoliceOfficer;
			station = self.HomeBuilding as Building_PublicService_PoliceStation;
			gunParticle = self.GetComponentInChildren<ParticleSystem>(true);
			ExitBuilding(station);
			Pursue(target);
		}

		internal override bool BringsGuest => stage < Stage.Booking && suspect != null;

		internal override CitizenBehaviour Passenger => stage == Stage.Escorting ? suspect : null;

		internal static bool IsPursued(CitizenBehaviour criminal) => WorldObjects.People.Exists(person =>
			person is Citizen_PublicServant_PoliceOfficer && person.Errand is CatchCriminal chase && chase.suspect == criminal);

		public override void ExecuteAction ()
		{
			base.ExecuteAction();
			if (actionPaused)
				return;
			if (stage < Stage.Booking && suspect == null || stage < Stage.Escorting && suspect.stats.CurrentStatus == Status.Arrested)
				FindNextJob();

			switch (stage)
			{
				case Stage.Pursuing: Chase(); break;
				case Stage.Arresting: Arrest(); break;
				case Stage.Escorting: Escort(); break;
				case Stage.Booking: Book(); break;
				case Stage.Returning: Return(); break;
			}
		}

		void Pursue(CitizenBehaviour criminal)
		{
			LeaveSearchedBuilding();
			if (Self.inBuilding)
				ExitBuilding(station);
			suspect = criminal;
			station.Guests.Expect(Self);
			CurrentActionTarget = criminal.gameObject;
			targetPosition = criminal.transform.GetChild(0).GetChild(0);
			calledOut = false;
			shotDelay = NextShotDelay();
			StartRunning();
			Enter(Stage.Pursuing);
		}

		void FindNextJob()
		{
			if (!PursueNearest())
				HeadHome(Stage.Returning);
		}

		bool PursueNearest()
		{
			var criminal = NearestCriminal();
			if (criminal == null)
				return false;
			Pursue(criminal);
			return true;
		}

		CitizenBehaviour NearestCriminal()
		{
			CitizenBehaviour nearest = null;
			float distance = float.PositiveInfinity;
			foreach (var person in WorldObjects.People)
			{
				if (person == null || person == suspect || !person.committedCrime || person.stats.CurrentStatus == Status.Arrested)
					continue;
				float remoteness = Reach.Remoteness(Self, person);
				if (remoteness >= distance || !Reach.CanReach(Self, person) || !IsServed(person) || IsPursued(person))
					continue;
				nearest = person;
				distance = remoteness;
			}
			return nearest;
		}

		void Chase()
		{
			if (suspect.Travel.Riding)
			{
				MoveToTarget(Self.CurrentMoveSpeed);
				return;
			}
			if (GetDistanceToTarget(Self.gameObject, suspect.transform.position) < officer.ViewRange)
				Confront();
			if (!ReachedTarget(Self.gameObject, targetPosition.position))
			{
				MoveToTarget(Self.CurrentMoveSpeed);
				return;
			}
			var hideout = suspect.CurrentAction?.CurrentActionTarget;
			if (suspect.inBuilding && hideout != null && hideout.TryGetComponent(out searchedBuilding))
				EnterBuilding(searchedBuilding);
			suspect.CurrentAction?.PauseAction(true);
			Enter(Stage.Arresting);
		}

		protected override void OnUnreachable()
		{
			if (stage == Stage.Pursuing)
				FindNextJob();
			else
				ReturnAtOnce();
		}

		void Confront()
		{
			if (!calledOut)
			{
				calledOut = true;
				AudioManager.Active?.Speak(Speech.Pursuit, Self);
			}
			shotDelay -= Time.deltaTime;
			if (shotDelay > 0 || suspect.inBuilding || suspect.stats.CurrentStatus == Status.Incapacitated)
				return;
			shotDelay = NextShotDelay();
			gunParticle.Play();
			suspect.stats.TakeDamageFrom(officer.transform.position, officer.GunDamage);
		}

		static float NextShotDelay() => Random.Range(2.5f, 10f);

		internal void LetGo()
		{
			if (suspect == null || suspect.anim == null)
				return;
			if (stage == Stage.Arresting)
				suspect.CurrentAction?.PauseAction(false);
			else if (stage == Stage.Escorting)
				CellBlock.Release(suspect);
		}

		void Arrest()
		{
			if (!Self.inBuilding && GetDistanceToTarget(Self.gameObject, targetPosition.position) > ArrestReach)
			{
				Enter(Stage.Pursuing);
				return;
			}
			timer += Time.deltaTime;
			if (timer < officer.TimeToCatch)
				return;
			suspect.stats.CurrentStatus = Status.Arrested;
			BringOutside(suspect);
			LeaveSearchedBuilding();
			escortOffset = Self.transform.InverseTransformPoint(suspect.transform.position);
			AudioManager.Active?.Speak(Speech.Arrest, Self);
			HeadHome(Stage.Escorting);
		}

		void BringOutside(CitizenBehaviour criminal)
		{
			if (!criminal.inBuilding)
				return;
			if (searchedBuilding != null)
				searchedBuilding.PeopleInside.Remove(criminal.gameObject);
			criminal.inBuilding = false;
			criminal.SetPersonActive(true);
		}

		void LeaveSearchedBuilding()
		{
			if (Self.inBuilding && stage == Stage.Arresting)
				ExitBuilding(searchedBuilding);
			searchedBuilding = null;
		}

		void HeadHome(Stage next)
		{
			LeaveSearchedBuilding();
			StopRunning();
			CurrentActionTarget = station.gameObject;
			targetPosition = station.transform;
			Enter(next);
		}

		void Escort()
		{
			suspect.transform.position = Self.transform.TransformPoint(escortOffset);
			if (!ArrivedHome())
				return;
			EnterBuilding(station);
			station.Guests.Admit(suspect);
			suspect = null;
			Enter(Stage.Booking);
		}

		void Book()
		{
			timer += Time.deltaTime;
			if (timer < BookingTime)
				return;
			FindNextJob();
		}

		void Return()
		{
			timer += Time.deltaTime;
			if (timer >= RecheckInterval)
			{
				timer = 0;
				if (PursueNearest())
					return;
			}
			if (!Self.inBuilding)
			{
				if (!ArrivedHome())
					return;
				EnterBuilding(station);
			}
			station.InactiveOfficers.Add(Self.gameObject);
			StopAction();
		}

		bool ArrivedHome()
		{
			if (ReachedTarget(Self.gameObject, targetPosition.position))
				return true;
			MoveToTarget(Self.CurrentMoveSpeed);
			return false;
		}

		void Enter(Stage next)
		{
			stage = next;
			timer = 0;
		}
	}
}
