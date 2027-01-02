using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PocketPlanet.Planet;
using Citizens;
using Citizens.Actions;
using Citizens.Jobs;

namespace Buildings
{
	public enum BuildingSize
	{
		Small = 2, Medium = 1, Large = 0, Special = 3, Store = 4
	}

//	[RequireComponent(typeof(BuildingSelectHandler))]
	public abstract partial class Building : Damageable, IStandsOnRim {

		public delegate void ConstructedBuilding (GameObject GO);
		public delegate void DestroyedBuilding (GameObject GO);

		public delegate void FireEvent(GameObject GO);

		public static event FireEvent FireStarted;
		public static event FireEvent FireStopped;


		public static event ConstructedBuilding OnConstructed;

		public static event DestroyedBuilding OnDestroyed;

		public bool IsOnFire = false;

		public int MaxInhabitants = 5;

		[HideInInspector]
		public List<GameObject> Inhabitants = new List<GameObject>();

		public List<GameObject> PeopleInside = new List<GameObject>();
		/// <summary>Everyone the Inside view shows, which includes people waiting to leave by train, ship or plane.</summary>
		internal virtual IReadOnlyList<GameObject> Occupants => PeopleInside;
		internal virtual WaitingRoom WaitingRoom => null;
		internal WorkplaceRooms Workplace { get; set; }
		internal int DamageReduction { get; set; }
		internal BuildingWealth Wealth { get; set; } = new();
		internal Staff Staff { get; set; }
		internal virtual int Posts => 0;
		internal virtual bool StaffStaysOnDuty => false;
		/// <summary>Whether its employees can come in and stay.</summary>
		internal virtual bool AdmitsStaff => IsOperational;
		/// <summary>Whether the whole city depends on somebody working here.</summary>
		internal virtual bool IsVital => false;
		internal virtual bool DoesBusiness => IsOperational;
		internal virtual bool CanRelease(Citizen_Civilian worker) => true;
		/// <summary>How somebody gets to their work here.</summary>
		internal virtual CitizenAction CommuteFor(Job job) => new WorkVisit(job);
		/// <summary>Puts somebody who was at work when the city was saved back there.</summary>
		internal virtual void ResumeDuty(Job job)
		{
			if (job.Commute() is { } work)
				job.Person.CurrentAction = work;
		}
		protected bool IsStaffed => !LabourMarket.StaffNeeded || Staff is { AnyoneAtWork: true };
		RoomDamage roomDamage;
		internal IReadOnlyList<InteriorRoom> InteriorRooms => this is Building_Normal_Residence home
			? home.Rooms.All : (Workplace ??= new WorkplaceRooms(this)).All;

		public GameObject personPrefab;

		HouseFire fire;
		FacadeCracks cracks;
		BuildingRepair repair;
		IEnumerator burning;
		bool destroyed;

		public float CurrentFireHealth;
		public float MaxFireHealth = 100f;
		public int FireDamage = 1;
		[HideInInspector]
		public bool fromConstruction = false;
		PlanetOccupant occupant;
		protected PlanetUtilities Utilities { get; private set; }
		public bool IsAbandoned { get; private set; }
		internal bool CanAbandon => Ready && !IsOnFire && (this is Building_Normal_Residence || Sale != null);
		internal bool Ready => !IsAbandoned && isActiveAndEnabled && !fromConstruction && occupant != null && occupant.IsReserved;
		public virtual bool IsOperational => Ready && Utilities != null && Utilities.Supplies(transform.position);
		internal SpriteRenderer Facade => transform.Find("Graphics/Building")?.GetComponent<SpriteRenderer>()
			?? GetComponentInChildren<SpriteRenderer>();
		internal bool HasLight => Ready && Utilities != null && Utilities.HasPower(transform.position);
		internal bool IsUnderRepair => repair != null;
		/// <summary>What is being built on it right now, or null.</summary>
		internal virtual IWorkInProgress Work => Move != null ? Move : repair;
		internal bool IsUnderWork => Work != null;
		protected virtual bool CanBurn => true;
		internal bool Burns => CanBurn;
		internal virtual bool TakesDamage => true;
		internal virtual bool CanBeDemolished => true;
		internal virtual IWorkCover RaiseCover(ScaffoldPurpose purpose) => WorkScaffold.Raise(this, purpose);
		internal bool NeedsRepair => Ready && !IsUnderWork && Health < MaxHealth;
		internal static event System.Action<Building> ActionsChanged;
		internal static event System.Action<Building> ConditionChanged;
		internal static int PlacementVersion { get; private set; }
		internal void RefreshActions() => ActionsChanged?.Invoke(this);
		internal void RefreshCondition() => ConditionChanged?.Invoke(this);
		protected Animator anim;
		public BuildingSize buildingSize;
        public GameObject SoundHolder;


		protected override void Start () 
	    {
			base.Start ();
			plainMaxHealth = MaxHealth;

			anim = GetComponent<Animator> ();
	        Planet.PlaceObjectOnSurface(gameObject);
	        Planet.RotateObjectToSurface(gameObject);
	        Utilities = PlanetUtilities.For(PlanetHost.Active);
	        SettleIfUnplaced();
	        PlacementVersion++;
	        BuildingPlaque.Fit(this);
	        WindowLights.Follow(this);
	        RoofSnow.Follow(this);
	        WealthFacade.Follow(this);
	        WindowMood.Follow(this);

	        //FinishedConstruction ();

			CurrentFireHealth = MaxFireHealth;
		}

		protected virtual void Update() => sale?.Advance(Time.deltaTime);

		public override void TakeDamage(float amount)
		{
			if (destroyed || IsAbandoned || !TakesDamage || GodMode.Protects(this))
				return;
			bool wasWhole = Health >= MaxHealth;
			var stage = BuildingDamage.StageOf(this);
			// Repairs raise Health directly. Record them first so the hit lands in one room.
			SettleRooms();
			Health -= amount * (1f - DamageReduction / 100f);
			SettleRooms();
			if (Health > 0 && stage != BuildingDamage.StageOf(this) && this is not Bridge)
				CityAudio.Current?.At(CityCue.Shatter, transform.position, .19f, 2);
			if (wasWhole || stage != BuildingDamage.StageOf(this))
				ConditionChanged?.Invoke(this);
			if (cracks == null)
				cracks = FacadeCracks.Follow(this);
				
			if (Health <= 0) {
				if (!TurnsBackTime())
					GiveWay();
				return;
			}
			else if (Health <= (MaxHealth/100)*0.5f) {
				StartFire ();
			}	
		}

		/// <summary>What happens when it has no health left.</summary>
		private protected virtual void GiveWay() => Kill();

		internal void MendOpenings() => openings?.Mend();

		bool TurnsBackTime()
		{
			if (CityGuests.Current == null || !CityGuests.Current.TurnBackTime())
				return false;
			StopFire();
			Health = MaxHealth;
			MendOpenings();
			SettleRooms();
			ConditionChanged?.Invoke(this);
			ArrivalNotice.Show(this, "Time was turned back", "A destroyed building stands again. Tap to see it");
			EventJingles.Play(Jingle.Traveler);
			return true;
		}

		internal DamageStage StageOfRoom(int room)
		{
			SettleRooms();
			return roomDamage.StageOf(room);
		}

		void SettleRooms()
		{
			roomDamage ??= new RoomDamage(GetEntityId().GetHashCode());
			roomDamage.Settle(InteriorRooms.Count, Health, MaxHealth);
		}

		void SettleIfUnplaced()
		{
			occupant = PlanetOccupant.On (gameObject, OccupantKind.Building);
			if (!occupant.IsReserved && !occupant.SettleOnNearestValidSpot (PlanetFootprint.For (gameObject)))
				Debug.LogWarning ($"{name} found no free land on the planet rim.", this);
		}

		void FinishedConstruction()
		{
			WorldObjects.ActiveBuildings.Add (gameObject);

			if (OnConstructed != null) {
				OnConstructed (gameObject);
			}
		}

		public bool TryAbandon()
		{
			if (!CanAbandon)
				return false;
			GameHandler.Instance?.Mood.LoseJobsAt(this);
			IsAbandoned = true;
			if (TryGetComponent(out HostileCitizenTarget target))
				target.SetValidTarget(false);
			WorldObjects.Targets.Remove(gameObject);
			Evacuate();
			RemoveCitizens();
			if (this is Building_Normal_Residence house)
				foreach (var room in house.Rooms.All)
					room.Close();
			if (Workplace != null)
				foreach (var room in Workplace.All)
					room.Close();
			GameHandler.Instance?.AbandonedLots.Add(this);
			AbandonedFacade.Apply(this);
			RefreshActions();
			return true;
		}

		private protected void Evacuate()
		{
			while (PeopleInside.Count > 0)
			{
				int last = PeopleInside.Count - 1;
				var guest = PeopleInside[last];
				PeopleInside.RemoveAt(last);
				if (guest == null || !guest.TryGetComponent(out CitizenBehaviour person))
					continue;
				if (person.CurrentAction is BuildingVisit visit)
					visit.StopAction();
				else
				{
					person.inBuilding = false;
					person.SetPersonActive(true);
				}
			}
		}

		public virtual void Kill(){
			if (destroyed || !CanBeDemolished)
				return;
			if (IsAbandoned)
			{
				if (occupant == null || !occupant.IsReserved)
					return;
				GameHandler.Instance?.AbandonedLots.Remove(this);
			}
			LeaveCity();
			CityAudio.Current?.At(CityCue.Rubble, transform.position, .32f, .75f);

			if (!IsAbandoned)
			{
				BuildingCollapse.Begin(this);
				var facade = Facade;
				GroundImpact.Play(transform, facade.localBounds.size.x * Mathf.Abs(facade.transform.localScale.x));
			}
			Destroy (gameObject, IsAbandoned ? 0 : 5);
		}

		internal bool IsUnseen =>
			CameraRig.Controller == null || !Sight.Shows(Facade, CameraRig.Controller.MainCam);

		private protected void Vanish()
		{
			LeaveCity();
			Destroy(gameObject);
		}

		/// <summary>From here on nothing in the city counts on it any more.</summary>
		private protected void LeaveCity()
		{
			destroyed = true;
			StopFire();
			PlanetOccupant.ReleaseFrom(gameObject);
			OnDestroyed?.Invoke(gameObject);
			WorldObjects.ActiveBuildings.Remove(gameObject);
			WorldObjects.Buildings.Remove(gameObject);
			WorldObjects.Targets.Remove(gameObject);
			FlingOutGuests();
			RemoveCitizens();
		}

		void FlingOutGuests()
		{
			foreach (var guest in PeopleInside.ToArray())
			{
				if (guest == null || !guest.TryGetComponent(out CitizenBehaviour person))
					continue;
				person.inBuilding = false;
				person.SetPersonActive(true);
				person.CurrentAction = new StunAction(person, guest, Random.Range(5f, 10f), transform.position, person.CurrentAction);
			}
			PeopleInside.Clear();
		}

		// Civilians move to another home or leave the city. Everyone else goes with the building.
		public void RemoveCitizens()
		{
			foreach (var person in Inhabitants)
			{
				if (person == null)
					continue;
				if (person.TryGetComponent<Citizen_Civilian>(out var resident))
				{
					Rehousing.Displace(resident);
					continue;
				}
				WorldObjects.Targets.Remove(person);
				Destroy(person);
			}
			Inhabitants.Clear();
		}

		FacadeOpenings openings;
		internal FacadeOpenings Openings => openings ??= FacadeOpenings.Create(Facade);

		internal void ResetFacadeEffects()
		{
			if (fire != null)
			{
				fire.gameObject.SetActive(false);
				Destroy(fire.gameObject);
				fire = null;
			}
			if (openings != null)
			{
				openings.gameObject.SetActive(false);
				Destroy(openings.gameObject);
				openings = null;
			}
		}

		internal bool TryRepair(GameHandler payer)
		{
			int price = BuildingRepair.PriceOf(this);
			if (!NeedsRepair || IsOnFire || payer == null || payer.gamePoints < price)
				return false;
			payer.SpendGamePoint(price);
			repair = BuildingRepair.Begin(this);
			RefreshActions();
			return true;
		}

		internal void EndRepair(bool completed)
		{
			repair = null;
			if (completed)
			{
				if (openings != null)
					openings.Mend();
				AudioManager.Active?.At(Cue.Build, transform.position, .42f);
			}
			ConditionChanged?.Invoke(this);
		}

		/// <summary>As good as new, and as strong as the building it has become.</summary>
		internal void Renew(float plain)
		{
			SettleRooms();
			MaxHealth += plain - plainMaxHealth;
			plainMaxHealth = plain;
			Health = MaxHealth;
			SettleRooms();
		}

		internal bool CanStartFire => CanBurn && !IsAbandoned && !destroyed && !IsOnFire && Health > 0 && !GodMode.Protects(this);

		public void StartFire() => TryStartFire();

		internal bool TryStartFire()
		{
			if (!CanStartFire)
				return false;

			CurrentFireHealth = MaxFireHealth;
			IsOnFire = true;
			EventJingles.Play(Jingle.Fire);
			WorldObjects.BuildingsOnFire.Add(gameObject);
			burning = OnFire();
			StartCoroutine(burning);
			// The first tick can destroy the building or turn back time before the coroutine yields.
			if (!IsOnFire)
				return true;

			if (fire == null && Openings != null)
				fire = HouseFire.Create(this, Facade);
			if (fire != null)
				fire.Ignite();
			FireStarted?.Invoke(gameObject);
			return true;
		}

		public void StopFire()
		{
			if (!IsOnFire)
				return;

			IsOnFire = false;
			WorldObjects.BuildingsOnFire.Remove(gameObject);
			if (burning != null)
				StopCoroutine(burning);
			burning = null;
			if (fire != null)
				fire.Extinguish();
			FireStopped?.Invoke(gameObject);
		}

		public void RemoveFireHealth(int value)
		{
			if (IsOnFire)
				CityAudio.Current?.Track(CityCue.Hose, transform.position, .17f);
			CurrentFireHealth -= value * Time.deltaTime;

			if (CurrentFireHealth <= 0) {
				if (IsOnFire)
					CityAudio.Current?.At(CityCue.Steam, transform.position, .2f, 2);
				StopFire ();
			}
		}

		float FireShare => Utilities != null && Utilities.BestLevel(UtilityKind.Water) is var level and > 0
			? LevelRules.At(LevelRules.FireShare, level) : 1f;

		IEnumerator OnFire()
		{	
			while (IsOnFire) 
			{
				TakeDamage (FireDamage * FireShare);
				yield return new WaitForSeconds (2);
			}
		}

		protected virtual void InitializeCitizenStats(CitizenBehaviour citizen)
		{
			citizen.CurrentState = ActionState.Idle;
			citizen.CurrentSubState = SubState.Waiting;
		}

		public void BuildingConstructed()
		{
			fromConstruction = false;
		}

		protected virtual void SpawnCitizens ()
		{
		}
	}
}
