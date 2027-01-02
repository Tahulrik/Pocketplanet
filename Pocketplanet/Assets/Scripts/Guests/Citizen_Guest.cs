using System.Collections.Generic;
using System.Linq;
using Buildings;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens
{
	/// <summary>A special guest: no resident and no worker. They see the sights until their time is up and are gone once nobody is looking.</summary>
	public sealed class Citizen_Guest : CitizenBehaviour
	{
		internal const float FirstSeconds = 240f;
		internal const float SecondsPerVisit = 90f;
		const float MaxHealth = 25f;
		const float DeedChance = .6f, AttractionChance = .5f, VisitChance = .6f, SleepChance = .3f;
		const float LookSeconds = .5f;
		const float Dust = .12f;
		const int MostHomes = 5;
		const string SearchedHome = "home";

		/// <summary>Somebody has just come to visit. Not raised for guests of a loaded city.</summary>
		internal static event System.Action<Citizen_Guest> Arrived;

		readonly HeldVictim held = new();
		readonly HashSet<Building_Normal_Residence> searched = new();
		float nextLook;
		IGuestHome home;
		bool hadTimeOff;
		bool hasCheckedOut;

		internal GuestProfile Profile { get; private set; }
		internal IGuestHome Home => home;
		internal GuestStay Stay { get; private set; }
		internal float SecondsLeft => Stay.SecondsLeft;
		internal IReadOnlyCollection<string> Visited => Stay.Visited;
		internal bool IsStaying => SecondsLeft > 0f;
		bool Leads => Stay.Leader == this;

		internal static Citizen_Guest Create(string key, GuestProfile profile, IGuestHome home)
		{
			var prefab = GameHandler.Instance.SmallHouses[0].GetComponent<Building>().personPrefab;
			var body = Instantiate(prefab, home.Building.transform.position, Quaternion.identity);
			var guest = body.AddComponent<Citizen_Guest>();
			body.GetComponent<Citizen>().CreateGuest(System.Array.Find(CitizenManager.instance.allSpecials, special => special.name == key));
			guest.stats.MaxHealth = guest.stats.Health = MaxHealth;
			guest.Profile = profile;
			guest.home = home;
			guest.Stay = GuestStay.For(profile, home);
			guest.Stay.Join(guest);
			home.CheckIn(guest);
			WorldObjects.People.Add(guest);
			CityGuests.Current.Welcome(guest);
			return guest;
		}

		internal void BeginStay()
		{
			Arrived?.Invoke(this);
			if (home is AlienShip ship)
			{
				if (ship.Flight.OverLand)
					ship.Beam(this, true);
				else
					StartAboard();
			}
			if (!Leads)
				return;
			BringLuck();
			Give(Profile.PointsOnArrival, home.Building);
		}

		internal void ResumeStay(float seconds, int meetings, int presents, IEnumerable<string> seen)
		{
			Stay.SecondsLeft = seconds;
			Stay.Meetings = meetings;
			Stay.Presents = presents;
			Stay.Visited.UnionWith(seen);
			if (home is AlienShip)
				StartAboard();
			else
				CurrentAction = new HomeStay(this, home);
			CityGuests.Current.Refresh();
		}

		void StartAboard()
		{
			WaitOnDoorstep(true);
			CurrentAction = new HomeStay(this, home);
		}

		protected override void Start()
		{
			base.Start();
			if (home is AlienShip && CurrentAction is HomeStay stay)
			{
				WaitOnDoorstep(false);
				stay.ResumeAboard();
			}
		}

		internal void Enjoy(AttractionBuilding attraction)
		{
			if (!IsStaying || !Stay.Visited.Add(attraction.Key))
				return;
			Stay.SecondsLeft += SecondsPerVisit * attraction.Appeal;
			Buy(attraction);
			BringLuck();
			Give(Profile.PointsPerVisit, attraction);
		}

		void BringLuck()
		{
			if (Profile.TurnsBackTime)
				CityGuests.Current.ExpectRewind();
			if (Profile.FoilsAttacks)
				CityGuests.Current.LearnPlan();
			if (Profile.SpreadsWealth)
				Stay.Presents++;
		}

		/// <summary>How many people they still have time for, or null when they don't count.</summary>
		internal int? MeetingsLeft => Profile.MostMeetings > 0 ? Mathf.Max(0, Profile.MostMeetings - Stay.Meetings) : null;

		internal void Meet(CitizenBehaviour person)
		{
			if (!IsStaying || !Stay.TryMeet(person))
				return;
			person.mood.Enjoy(BuffKind.Guests, name, Profile.Happiness);
			person.mood.Suffer(-Profile.Happiness);
			if (MeetingsLeft == 0)
				Stay.SecondsLeft = 0f;
		}

		internal void See(Building building)
		{
			if (!Stay.TrySee(building) || !IsStaying)
				return;
			Buy(building);
			if (Stay.Presents == 0 || !building.Wealth.CanRise)
				return;
			Stay.Presents--;
			building.Wealth.Raise();
		}

		void Buy(Building building)
		{
			if (!Profile.BuysBusinesses || building.Sale is not { } sale || !sale.TrySell())
				return;
			string name = SelectionNameplate.BuildingName(building);
			ArrivalNotice.Show(building, building is Building_Normal_Service_Store ? $"Shop bought: {name}" : $"{name} bought",
				$"{CharacterNames.Of(gameObject)} used \"The state of the art of the deal\"");
		}

		internal bool HasSearched(Building_Normal_Residence place) => searched.Contains(place);

		// The number of homes is saved, which ones is not.
		internal void FindPoints(Building_Normal_Residence place)
		{
			if (IsStaying && searched.Add(place) && HomesLeft)
			{
				Stay.Visited.Add(SearchedHome + HomesSearched);
				Give(1, place);
			}
		}

		int HomesSearched => Visited.Count(place => place.StartsWith(SearchedHome));
		bool HomesLeft => HomesSearched < MostHomes;

		static void Give(int points, Building place)
		{
			if (points > 0 && GameHandler.Instance.EarnGamePoints(points) > 0)
				CoinSymbol.Show(place);
		}

		protected override void Update()
		{
			CountDown();
			if (!IsStaying && Stay.MayVanish)
			{
				Destroy(gameObject);
				return;
			}
			TrackVisit();
			if (Profile.StopsCrimes && IsStaying)
				LookForCrime();
			base.Update();
			held.ReleaseUnlessRenewed();
			if (IsFree)
				GetNewTask();
		}

		/// <summary>Makes somebody stand still for this frame.</summary>
		internal void Hold(CitizenBehaviour person) => held.Hold(person);

		internal void LeaveAtOnce()
		{
			if (!inBuilding)
				GroundImpact.Play(transform, Dust);
			Destroy(gameObject);
		}

		void LookForCrime()
		{
			if (Time.time < nextLook || CurrentAction is CriminalTakedown || isStunned || Travel.Riding
				|| stats.CurrentStatus is not (Status.Alive or Status.Injured))
				return;
			nextLook = Time.time + LookSeconds;
			if (CriminalTakedown.FindCriminal() is not { } criminal)
				return;
			CurrentAction?.StopAction();
			CurrentAction = new CriminalTakedown(this, criminal);
		}

		void CountDown()
		{
			if (home is AlienShip && home.Stands)
				return;
			if (IsStaying && Leads)
			{
				float before = SecondsLeft;
				Stay.SecondsLeft = home.Stands ? Mathf.Max(0f, before - Time.deltaTime) : 0f;
				GiveNowAndThen(before);
			}
			if (IsStaying || hasCheckedOut)
				return;
			hasCheckedOut = true;
			home.CheckOut(this);
			CityGuests.Current.Refresh();
		}

		void GiveNowAndThen(float before)
		{
			float span = Profile.SecondsPerPoint;
			if (IsStaying && span > 0f && Mathf.FloorToInt(before / span) > Mathf.FloorToInt(SecondsLeft / span))
				Give(1, home.Building);
		}

		bool IsFree => CurrentAction == null && CurrentState == ActionState.Idle && !inBuilding && !isStunned
			&& !Travel.Riding && stats.CurrentStatus is (Status.Alive or Status.Injured);

		internal bool MayVanish
		{
			get
			{
				var camera = CameraRig.Controller;
				if (camera == null || camera.IsFollowing(transform) || stats.CurrentStatus == Status.Incapacitated)
					return false;
				// Whoever is on a ride can be seen from outside.
				if (CurrentAction is AttractionTrip { Room: not null } trip && !trip.Destination.IsUnseen)
					return false;
				return inBuilding ? !CityInterior.IsOpen : !Sight.IsVisible(transform.position, camera.MainCam);
			}
		}

		public override void GetNewTask()
		{
			if (!Leads)
			{
				CurrentAction = Accompany(Stay.Leader);
				return;
			}
			hadTimeOff = !hadTimeOff;
			CurrentAction = !IsStaying ? WayOut() : hadTimeOff ? TimeOff() : Plan();
		}

		// The companion comes out just after the leader, and so never goes back in alone.
		const float Lag = 2f;

		CitizenAction Accompany(Citizen_Guest leader) => leader.CurrentAction switch
		{
			AttractionTrip trip when trip.Destination != null => new AttractionTrip(this, trip.Destination, trip.Remaining + Lag),
			HomeStay rest => new HomeStay(this, home, rest.Remaining + Lag),
			CityVisit visit when visit.Destination != null => new CityVisit(this, visit.Destination, visit.Remaining + Lag),
			_ => leader.inBuilding ? TimeOff() : new WalkAlong(this, leader)
		};

		FreeTime TimeOff() => Profile.WalksFar && IsStaying ? new LongWalk(this) : Pastime.For(this);

		// Whoever brought a building along goes back in there. The others leave the way they came, once nobody looks.
		CitizenAction WayOut() => Profile.BringsHome && home.Building != null && home.LetsIn && Reach.CanReach(this, home.Building)
			? new HomeStay(this, home) : TimeOff();

		// Each of these may come up empty, and then the next one gets its turn.
		CitizenAction Plan() =>
			Maybe(DeedChance, Deed) ?? Maybe(AttractionChance, SeeAttraction) ?? Maybe(VisitChance, DropIn) ?? Maybe(SleepChance, Rest) ?? TimeOff();

		static CitizenAction Maybe(float chance, System.Func<CitizenAction> plan) => Random.value < chance ? plan() : null;

		CitizenAction Deed()
		{
			if (Profile.Repairs)
				return MendBuilding.FindPatient(this) is { } patient ? new MendBuilding(this, patient) : null;
			if (Profile.SearchesHomes)
				return HomesLeft && PotHunt.FindHome(this) is { } place ? new PotHunt(this, place) : null;
			return Profile.Happiness > 0 && Meeting.FindPerson(this) is { } person ? new Meeting(this, person) : null;
		}

		CitizenAction SeeAttraction()
		{
			foreach (var attraction in AttractionBuilding.Active)
				if (attraction != home.Building && attraction.TakesVisitors && !Visited.Contains(attraction.Key) && Reach.CanReach(this, attraction))
					return new AttractionTrip(this, attraction);
			return null;
		}

		CitizenAction DropIn() => CityVisit.FindBuilding(this) is { } building ? new CityVisit(this, building) : null;

		CitizenAction Rest() => home.LetsIn && (home is AlienShip || Reach.CanReach(this, home.Building))
			? new HomeStay(this, home) : null;

		protected override void OnDestroy()
		{
			held.Release();
			Stay?.Quit(this);
			ForgetVisit();
			home?.CheckOut(this);
			if (CityGuests.Current != null)
				CityGuests.Current.Forget(this);
			base.OnDestroy();
		}
	}
}
