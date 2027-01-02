using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Buildings;

public class EventHandler : MonoBehaviour {
	public GameObject blockzilla;


	public static EventHandler instance;

	public bool BlockzillaActive = false;

	public delegate void BlockzillaEvent();

	public static event BlockzillaEvent BlockzillaSpawned;
	public static event BlockzillaEvent BlockzillaDead;

    public delegate void SendEvent(GameObject spawnBuilding);

    public static event SendEvent CreateCivilian;




    void OnEnable()
    {
        ObjectSpawner.Released += TriggerBlockZilla;
		ObjectSpawner.Released += TriggerBlockman;
		ObjectSpawner.Released += TriggerCrime;
		BlockZillaBehaviour.BlockZillaDeath += BlockzillaDiedEvent;
		BlockZillaBehaviour.BlockZillaDespawn += BlockzillaDiedEvent;
		BlockZillaBehaviour.BlockZillaSpawned += BlockZillaSpawn;

    }

    void OnDisable()
    {
        ObjectSpawner.Released -= TriggerBlockZilla;
		ObjectSpawner.Released -= TriggerBlockman;
		ObjectSpawner.Released -= TriggerCrime;
		BlockZillaBehaviour.BlockZillaDeath -= BlockzillaDiedEvent;
		BlockZillaBehaviour.BlockZillaDespawn -= BlockzillaDiedEvent;
		BlockZillaBehaviour.BlockZillaSpawned -= BlockZillaSpawn;
    }


    // Use this for initialization
    void Awake () {
		instance = this;
	}
	
#if UNITY_EDITOR || DEVELOPMENT_BUILD
	// Update is called once per frame
	void Update () {
        if (CityInterior.IsOpen)
            return;
        if (Input.GetKeyDown(KeyCode.R))
        {
            TriggerRobber();
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            TriggerCivilian();
        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            TriggerMafia();
        }
		if (Input.GetKeyDown (KeyCode.B))
		{
			TriggerBlockZilla (EventCategory.Blockzilla,new Vector2(0f, 0f), blockzilla, false);
		}
    }
#endif

    public static void TriggerMafia() => CrimeEvents.StartExtortion();

    public static void TriggerRobber() => CrimeEvents.StartRobbery(GameHandler.Instance.Finances);

	static void TriggerCrime(EventCategory type, Vector2 position, GameObject prefab, bool fromPlayer)
	{
		if (type == EventCategory.Robber)
			TriggerRobber();
		else if (type == EventCategory.Mafia)
			TriggerMafia();
	}

    public static void TriggerCivilian()
    {
        if (CreateCivilian != null)
        {
            var availableBuildings = FindObjectsOfType<Building_Normal_Residence>();
            if (availableBuildings.Length == 0)
                return;
            var spawnBuilding = availableBuildings[Random.Range(0, availableBuildings.Length)].gameObject;

            CreateCivilian(spawnBuilding);
        }
    }

	public static void TriggerBlockZilla(EventCategory type, Vector2 position, GameObject prefab, bool fromPlayer)
    {
        if(type == EventCategory.Blockzilla)
        {

            var blockZilla = Instantiate(prefab);

			var spawnPoint = Planet.GetBlockzillaSpawnpoint (position);

			if (fromPlayer) {
				blockZilla.transform.position = position;
			} else {
				blockZilla.transform.position = spawnPoint.position;
			}	


            Planet.PlaceObjectOnSurface(blockZilla);
            Planet.RotateObjectToSurface(blockZilla);

			blockZilla.GetComponent<BlockZillaBehaviour> ().SpawnPoint = spawnPoint.gameObject;
        }
    }

	public static void TriggerBlockman(EventCategory type, Vector2 position, GameObject prefab, bool fromPlayer)
	{
		if (type == EventCategory.BlockMan && (!fromPlayer || GodMode.Enabled) && HeroIdentity.Choose() is { } hero)
		{
			EventJingles.Play(Jingle.Hero);
			ArrivalNotice.Show(null, hero.Title + " is among us", "Watch who changes during a disaster");
		}
	}

	internal static Citizen_Blockman FlyOut(GameObject prefab, Vector2 position, Citizen.Gender gender)
	{
		var blockman = Instantiate (prefab);

		Destroy (blockman.GetComponent<SpriteRenderer> ());
		var citizen = blockman.GetComponent<Citizen>();
		citizen.gender = gender;
		string key = gender == Citizen.Gender.female ? "Blockwoman_002" : "Blockman_001";
		citizen.CreateGuest(Resources.Load<Special>("CitizenParts/Special/" + key));

		var blockmanScript = blockman.AddComponent<Citizen_Blockman> ();

		blockmanScript.RunningSpeed = 16;
		blockmanScript.WalkingSpeed = 8;
		blockmanScript.CurrentMoveSpeed = blockmanScript.WalkingSpeed;

		blockman.transform.position = position;
		return blockmanScript;
	}

	public void BlockZillaSpawn(GameObject blockzilla)
	{
		BlockzillaActive = true;
		if (BlockzillaSpawned != null) {
			BlockzillaSpawned ();
		}
	}

	void BlockzillaDiedEvent(GameObject blockzilla)
	{
		if (CheckForBlockzillaEvent())
			return;
		BlockzillaActive = false;
		BlockzillaDead?.Invoke();
	}

	public bool CheckForBlockzillaEvent()
	{
		foreach (var monster in FindObjectsByType<BlockZillaBehaviour>())
			if (monster.IsThreat)
				return true;
		return false;
	}

}
