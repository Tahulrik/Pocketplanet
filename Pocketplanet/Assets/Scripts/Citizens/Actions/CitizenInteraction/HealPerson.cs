using UnityEngine;

namespace Citizens.Actions
{
	public class HealPerson : PublicServantAction {

		enum Stage { Approaching, Treating, Carrying, Returning }

		const float RecheckInterval = 1f;

		readonly Citizen_PublicServant_Paramedic medic;
		readonly Building_PublicService_Hospital hospital;
		CitizenBehaviour patient;
		Stage stage;

		public HealPerson(CitizenBehaviour self, GameObject target)
		{
			Self = self;
			animator = self.anim;
			medic = self as Citizen_PublicServant_Paramedic;
			hospital = self.HomeBuilding as Building_PublicService_Hospital;
			ExitBuilding(hospital);
			Approach(target.GetComponent<CitizenBehaviour>());
		}

		internal bool Responding => stage == Stage.Approaching && NeedsCare(patient) || stage == Stage.Carrying && patient != null;

		internal override CitizenBehaviour Passenger => stage == Stage.Carrying ? patient : null;

		internal override bool BringsGuest => stage != Stage.Returning && NeedsBed(patient);

		// Crew and robbers are patched up where they are.
		internal static bool NeedsBed(CitizenBehaviour person) => person is Citizen_Civilian { committedCrime: false };

		internal static bool IsAttended(CitizenBehaviour person, Component asker) => WorldObjects.People.Exists(other =>
			other != asker && other is Citizen_PublicServant_Paramedic && other.Errand is HealPerson care
			&& care.stage != Stage.Returning && care.patient == person && care.IsAnswering(person, asker));

		// Blockman flies out of a medic's reach.
		internal static bool NeedsCare(CitizenBehaviour person) => person != null && person.stats != null && !person.inBuilding
			&& person is not Citizen_Blockman
			&& (person is not Citizen_Civilian { Sickness: not null } || person.stats.CurrentStatus == Status.Incapacitated)
			&& person.stats.CurrentStatus is Status.Injured or Status.Incapacitated;

		public override void ExecuteAction ()
		{
			base.ExecuteAction();
			if (actionPaused)
				return;
			if (stage != Stage.Returning && !NeedsCare(patient))
				FindNextPatient();

			switch (stage)
			{
				case Stage.Approaching: Reach(); break;
				case Stage.Treating: Treat(); break;
				case Stage.Carrying: Carry(); break;
				case Stage.Returning: Return(); break;
			}
		}

		void Approach(CitizenBehaviour person)
		{
			hospital.Guests.Expect(Self);
			patient = person;
			CurrentActionTarget = person.gameObject;
			targetPosition = person.transform.GetChild(0).GetChild(0);
			StartRunning();
			Enter(Stage.Approaching);
		}

		void FindNextPatient()
		{
			if (ApproachNearest())
				return;
			StopRunning();
			HeadToHospital(Stage.Returning);
		}

		bool ApproachNearest()
		{
			var next = NearestPatient(Status.Incapacitated);
			if (next == null)
				next = NearestPatient(Status.Injured);
			if (next == null)
				return false;
			Approach(next);
			return true;
		}

		CitizenBehaviour NearestPatient(Status status)
		{
			CitizenBehaviour nearest = null;
			float distance = float.PositiveInfinity;
			foreach (var person in WorldObjects.People)
			{
				if (person == Self || !NeedsCare(person) || person.stats.CurrentStatus != status)
					continue;
				float remoteness = Citizens.Reach.Remoteness(Self, person);
				if (remoteness >= distance || !Citizens.Reach.CanReach(Self, person) || !IsServed(person) || IsAttended(person, Self))
					continue;
				nearest = person;
				distance = remoteness;
			}
			return nearest;
		}

		void Reach()
		{
			if (!Arrived())
				return;
			AudioManager.Active?.Speak(Speech.Treatment, Self);
			if (NeedsBed(patient))
				patient.stats.FallAsleep();
			Self.CurrentSubState = SubState.ExecutingAction;
			Enter(Stage.Treating);
		}

		void Treat()
		{
			patient.stats.StayAsleep();
			timer += Time.deltaTime;
			if (timer < medic.Healtime)
				return;
			if (NeedsBed(patient))
			{
				HeadToHospital(Stage.Carrying);
				return;
			}
			patient.stats.Recover(medic.HealAmount);
			FindNextPatient();
		}

		void Carry()
		{
			patient.stats.StayAsleep();
			patient.transform.position = Self.transform.position;
			if (!Arrived())
				return;
			hospital.Guests.Admit(patient);
			FindNextPatient();
		}

		void Return()
		{
			timer += Time.deltaTime;
			if (timer >= RecheckInterval)
			{
				timer = 0;
				if (ApproachNearest())
					return;
			}
			if (!Arrived())
				return;
			EnterBuilding(hospital);
			hospital.InactiveParamedics.Add(Self.gameObject);
			StopAction();
		}

		bool Arrived()
		{
			if (ReachedTarget(Self.gameObject, targetPosition.position))
				return true;
			MoveToTarget(Self.CurrentMoveSpeed);
			return false;
		}

		protected override void OnUnreachable()
		{
			if (stage == Stage.Approaching)
				FindNextPatient();
			else
				ReturnAtOnce();
		}

		protected override bool IsTakenOver => stage == Stage.Approaching && IsAttended(patient, Self);
		protected override void TakeNextJob() => FindNextPatient();

		void HeadToHospital(Stage next)
		{
			CurrentActionTarget = next == Stage.Returning ? hospital.gameObject : patient.gameObject;
			targetPosition = hospital.transform;
			Enter(next);
		}

		void Enter(Stage next)
		{
			stage = next;
			timer = 0;
		}
	}
}
