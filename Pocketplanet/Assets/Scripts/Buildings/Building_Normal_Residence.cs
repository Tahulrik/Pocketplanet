using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Citizens;

namespace Buildings{
	public partial class Building_Normal_Residence : Building_Normal {
		internal static readonly List<Building_Normal_Residence> All = new();
		internal int Vacancies => Places - Inhabitants.Count(person => person != null);
		/// <summary>How many people can live here, with the places its rooms add.</summary>
		internal int Places => MaxInhabitants + Rooms.Places;
		/// <summary>Plants without workers don't keep people out, or nobody would ever come to work there.</summary>
		internal bool TakesResidents => IsOperational || Ready && Utilities != null && Utilities.LacksOnlyStaff;
		HomeRooms rooms;
		/// <summary>Rooms stay furnished when the house shrinks.</summary>
		public HomeRooms Rooms
		{
			get
			{
				if (rooms == null)
					Rooms = new HomeRooms(PlotRules.For(this).RoomsFor(buildingSize));
				return rooms;
			}
			internal set
			{
				rooms = value;
				rooms.SetHome(this);
				rooms.GrowTo(PlotRules.For(this).RoomsFor(buildingSize));
			}
		}

		public delegate void DispatchedUnit (bool value);

		protected override void Start()
		{
			base.Start();
			WindowWatch.Follow(this);
		}

		void OnEnable()
		{
			All.Add(this);
			EventHandler.CreateCivilian += EventCitizen;
		}

		void OnDisable()
		{
			All.Remove(this);
            EventHandler.CreateCivilian -= EventCitizen;
		}

		bool populated;

		/// <summary>There is a place for somebody new.</summary>
		internal void Welcome() => populated = false;

		/// <summary>The work level the rooms here need from them, or 0 when somebody else who lives here has it.</summary>
		internal int LevelNeededFrom(Citizen_Civilian resident)
		{
			int needed = Rooms.HighestLevel;
			if (needed == 1)
				return 0;
			foreach (var someone in Inhabitants)
				if (someone != null && someone != resident.gameObject && someone.TryGetComponent<Citizen_Civilian>(out var other) && other.Wealth.Level >= needed)
					return 0;
			return needed;
		}

		protected override void Update ()
		{
			base.Update ();
			if (populated || !TakesResidents || Saving.CitySaver.IsLoading)
				return;
			populated = true;
			SpawnCitizens();
		}

		internal Citizen_Criminal_Robber SpawnRobber()
		{
			var person = Instantiate(personPrefab);
			var robber = person.AddComponent<Citizen_Criminal_Robber>();
			person.GetComponent<Citizen>().CreateSpecial(Special.SpecialType.Robber);
			robber.HomeBuilding = this;
			person.transform.position = transform.position;
			WorldObjects.People.Add(robber);
			return robber;
		}

		protected virtual GameObject CreatePerson()
		{
			//print ("Creating person from: " + gameObject.name);
			int rand = Random.Range(0, 100);

			GameObject newPerson = Instantiate (personPrefab) as GameObject;
			var citizenScript = newPerson.GetComponent<Citizen> ();
			var personScript = newPerson.AddComponent<Citizen_Civilian>();


			var civilian = newPerson.GetComponent<Citizen_Civilian> ();
			//newPerson.AddComponent<HostileCitizenTarget> ();
			//This must be as an event instead
			if(rand == 42)
			{
				citizenScript.CreateSpecial (Special.SpecialType.BonusCitizen);
			}
			else {
				citizenScript.CreateCitizen ();
			}


			newPerson.transform.position = gameObject.transform.position;
			personScript.HomeBuilding = this;


			WorldObjects.People.Add (civilian);
			WorldObjects.Targets.Add (newPerson);

			Inhabitants.Add (newPerson);

			return newPerson;
		}
			
		void EventCitizen(GameObject building)
		{

			print ("Running event");
            if (building == gameObject && IsOperational)
            {
                if (Vacancies > 0)
                {
                    CreatePerson();
                }
            }
		}

		void InitializeCitizenStats(CitizenBehaviour citizen)
		{
			citizen.stats.MaxHealth = 25;
			citizen.stats.Health = citizen.stats.MaxHealth;

			citizen.HomeBuilding = gameObject.GetComponent<Building_Normal_Residence>();


		}

		protected override void SpawnCitizens()
		{
			base.SpawnCitizens ();
			for (int i = Vacancies; i > 0; i--)
			{
				if (!WorldObjects.IsCityFull)
					//All people should start inside buildings
					//print ("Spawn Citizen from " + gameObject.transform.position);
				
					//if a person dies, building should create a new one, (as long as it is not on fire?)
					CreatePerson ();
			}
		}

	}
}

