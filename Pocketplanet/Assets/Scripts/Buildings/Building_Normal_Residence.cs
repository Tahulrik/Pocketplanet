using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Citizens;

namespace Buildings{
	public partial class Building_Normal_Residence : Building_Normal {
		internal static readonly List<Building_Normal_Residence> All = new();
		internal int Vacancies => MaxInhabitants - Inhabitants.Count(person => person != null) -
			(Rehousing.Current != null ? Rehousing.Current.PromisedPlaces(this) : 0);
		/// <summary>Plants without workers don't keep people out, or nobody would ever come to work there.</summary>
		internal bool TakesResidents => IsOperational || Ready && Utilities != null && Utilities.LacksOnlyStaff;
		HomeRooms rooms;
		/// <summary>As many as fit on its plot.</summary>
		public HomeRooms Rooms
		{
			get => rooms ??= new HomeRooms(PlotRules.For(this).HomeRooms);
			internal set
			{
				rooms = value;
				rooms.GrowTo(PlotRules.For(this).HomeRooms);
			}
		}

		public delegate void DispatchedUnit (bool value);

		bool createdRobber = false;


		public int MaxRobbers = 1;
		public int currentRobbers = 0;

		void OnEnable()
		{
			All.Add(this);
            //Listen to crime events

            ObjectSpawner.Released += Spawn;
			EventHandler.CreateCivilian += EventCitizen;
			EventHandler.CreateRobber += EventRobber;
		}

		void OnDisable()
		{
			All.Remove(this);
            ObjectSpawner.Released -= Spawn;

            EventHandler.CreateCivilian -= EventCitizen;
			EventHandler.CreateRobber -= EventRobber;
		}

		bool populated;

		protected override void Update ()
		{
			base.Update ();
			if (populated || !TakesResidents || Saving.CitySaver.IsLoading)
				return;
			populated = true;
			SpawnCitizens();
		}

		protected void CreateRobber() => Inhabitants.Add(SpawnRobber().gameObject);

		internal Citizen_Criminal_Robber SpawnRobber()
		{
			var person = Instantiate(personPrefab);
			var robber = person.AddComponent<Citizen_Criminal_Robber>();
			person.GetComponent<Citizen>().CreateSpecial(Special.SpecialType.Robber);
			robber.HomeBuilding = this;
			robber.RobbingSpeed = 3f;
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

		void EventRobber(GameObject building)
		{
            if(building == gameObject && IsOperational)
			    CreateRobber ();
		}

		void Spawn(EventCategory type, Vector2 position, GameObject prefab, bool fromPlayer)
        {
            if(type == EventCategory.Robber && IsOperational)
            {
                CreateRobber();
            }
        }
			
		void InitializeCitizenStats(CitizenBehaviour citizen)
		{
			citizen.stats.MaxHealth = 25;
			citizen.stats.Health = citizen.stats.MaxHealth;
			citizen.stats.MoneyAmount = 50;

			citizen.HomeBuilding = gameObject.GetComponent<Building_Normal_Residence>();


		}

		protected override void SpawnCitizens()
		{
			base.SpawnCitizens ();
			if (Rehousing.Current != null)
				Rehousing.Current.Offer(this);
			for (int i = Vacancies; i > 0; i--)
			{
				if(WorldObjects.People.Count < WorldObjects.maxPeople)
					//All people should start inside buildings
					//print ("Spawn Citizen from " + gameObject.transform.position);
				
					//if a person dies, building should create a new one, (as long as it is not on fire?)
					CreatePerson ();
			}
		}

	}
}

