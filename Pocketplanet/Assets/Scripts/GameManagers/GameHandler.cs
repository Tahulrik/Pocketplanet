using UnityEngine;
using UnityEngine.UI;

public class GameHandler : MonoBehaviour{

	public delegate void GamePointsChanged(int value);

	public static event GamePointsChanged PointsSpent;
	public static event GamePointsChanged PointsRecieved;
	internal static event System.Action CapacityChanged;

	public static GameHandler Instance;

	GameObject InputHandler;

	[HideInInspector]
	public ConstructionHandler ConstructionHandler;
	[HideInInspector]
	public CitizenManager CitizenManager;
	[HideInInspector]
	public CameraController CameraController;
    [HideInInspector]
    public AudioManager AudioManager;

    //Rename that goddamn script!!
    [HideInInspector]
	public MeteorHandler MeteorHandler;

	[HideInInspector]
	public CPRAccountData CPRData;

	[HideInInspector]
	public GameObject Blockzilla, Blockman;
	[HideInInspector]
	public GameObject[] SmallHouses, MediumHouses, LargeHouses, Specials;

	public Text pointsText;

	const int BottomlessPoints = 999999;

	public int gamePoints = 0;
	int pointsBeforeUnlimited;
	internal bool UnlimitedFunds { get; private set; }
	internal Buildings.AbandonedLots AbandonedLots { get; } = new();
	internal CityFinances Finances { get; } = new();
	Buildings.WealthGrowth wealth;
	internal float CityWealth => wealth != null && wealth.Average is { } average ? average : CityScale.Start;
	internal float MeasureWealth() => wealth.Measure();
	internal Treasury Treasury { get; private set; }
	internal BuildingIncome Income { get; private set; }
	internal BuildingReserve Reserve { get; } = new();
	PointsCounter counter;
	int shownCapacity;
	internal Citizens.CityMood Mood { get; private set; }

	public Color selectionAvailable, selectionUnavailable;

	// Use this for initialization
	void Awake () {
		Application.targetFrameRate = 60;

		Instance = this;
		Treasury = new Treasury(Finances);
		Mood = gameObject.AddComponent<Citizens.CityMood>();
		gameObject.AddComponent<Citizens.SkyGloom>();
		gameObject.AddComponent<PocketPlanet.Planet.Hellscape>();
		gameObject.AddComponent<PlanetDistricts>();
		wealth = gameObject.AddComponent<Buildings.WealthGrowth>();
		gameObject.AddComponent<Buildings.StreetCondition>();
		gameObject.AddComponent<Citizens.Jobs.LabourMarket>();
		Income = gameObject.AddComponent<BuildingIncome>();
		gameObject.AddComponent<Saving.CitySaver>();
		gameObject.AddComponent<VersionLabel>();
		gameObject.AddComponent<RainbowSky>();
		gameObject.AddComponent<CityGuests>();
		gameObject.AddComponent<BuildingArrival>();
		gameObject.AddComponent<HeroArrival>();
		gameObject.AddComponent<HappinessEvents>();
		gameObject.AddComponent<AirAccidents>();
		gameObject.AddComponent<FireworkNights>();
		gameObject.AddComponent<FirstTips>();
		gameObject.AddComponent<TipWatch>();
		gameObject.AddComponent<DebugMenu>();
		gameObject.AddComponent<CityVitals>();
		gameObject.AddComponent<PointsForecast>();

		counter = new PointsCounter(pointsText);
		ShowPoints();

		ConstructionHandler = FindObjectOfType<ConstructionHandler>();
        CitizenManager = FindObjectOfType<CitizenManager>();
        AudioManager = FindObjectOfType<AudioManager>();
		CPRData = FindObjectOfType<CPRAccountData>();

        CameraController = FindObjectOfType<CameraController> ();
		MeteorHandler = FindObjectOfType<MeteorHandler> ();

		Blockzilla = Resources.Load<GameObject>("Events/Blockzilla");
		Blockman = Resources.Load<GameObject>("Events/Blockman");
		SmallHouses = Resources.LoadAll<GameObject>("Buildings/SmallHouses");
		MediumHouses = Resources.LoadAll<GameObject>("Buildings/MediumHouses");
		LargeHouses = Resources.LoadAll<GameObject>("Buildings/LargeHouses");
		Specials = Resources.LoadAll<GameObject>("Buildings/Special");
	}

#if UNITY_EDITOR || DEVELOPMENT_BUILD
	void Update()
	{
		if(!CityInterior.IsOpen && Input.GetKeyDown(KeyCode.Space))
		{
			AddGamePoints (10);
		}
	}
#endif

	void LateUpdate()
	{
		Finances.Sample(Time.time, CityWealth);
		if (shownCapacity == Treasury.Capacity)
			return;
		ShowPoints();
		CapacityChanged?.Invoke();
	}

	internal void SetUnlimitedFunds(bool unlimited)
	{
		if (unlimited == UnlimitedFunds)
			return;
		UnlimitedFunds = unlimited;
		if (unlimited)
		{
			pointsBeforeUnlimited = gamePoints;
			gamePoints = BottomlessPoints;
		}
		else
		{
			gamePoints = pointsBeforeUnlimited + EarnedWhileUnlimited;
		}
		ShowPoints();
	}

	int EarnedWhileUnlimited => gamePoints - BottomlessPoints;

	/// <summary>What the player really has, whatever the debug menu shows.</summary>
	internal int OwnPoints => UnlimitedFunds ? pointsBeforeUnlimited + EarnedWhileUnlimited : gamePoints;

	internal void RestorePoints(int points)
	{
		gamePoints = Mathf.Max(0, points);
		ShowPoints();
	}

	void ShowPoints()
	{
		shownCapacity = Treasury.Capacity;
		if (UnlimitedFunds)
			counter.ShowUnlimited();
		else
			counter.Show(gamePoints, shownCapacity);
	}

	/// <summary>A price, or the vaults it takes before the player could save up for it.</summary>
	internal string PriceTag(int cost)
	{
		int missing = Treasury.VaultsMissingFor(cost);
		return missing == 0 || gamePoints >= cost ? PointSign.Amount(cost) : missing == 1 ? "Needs 1 vault" : $"Needs {missing} vaults";
	}

	internal bool HasRoomForPoints => UnlimitedFunds || Treasury.Fitting(1, gamePoints) > 0;

	/// <summary>Adds what the vaults have room for, and tells how much that was.</summary>
	internal int EarnGamePoints(int points)
	{
		int fitting = UnlimitedFunds ? points : Treasury.Fitting(points, gamePoints);
		if (fitting > 0)
			AddGamePoints(fitting);
		return fitting;
	}

	public void AddGamePoints(int points)
	{
		var gainedPoints = Mathf.Abs(points);

		gamePoints += gainedPoints;
		ShowPoints();

		if (PointsRecieved != null)
		{
			PointsRecieved(gainedPoints);
		}
	}

	public void SpendGamePoint(int points)
	{
		var usedPoints = Mathf.Abs(points);

		if (!UnlimitedFunds)
			gamePoints = (int)Mathf.Clamp(gamePoints - usedPoints, 0, Mathf.Infinity);
		ShowPoints();

		if (PointsSpent != null)
		{
			PointsSpent(usedPoints);
		}
	}
}
