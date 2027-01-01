using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>How many seconds everything takes to build. The city stands still while the game is closed, so keep it short.</summary>
	internal static class WorkTimes
	{
		const float SmallHouse = 20f;
		const float MediumHouse = 40f;
		const float LargeHouse = 60f;
		const float Shop = 30f;
		const float Service = 45f;
		const float Landmark = 60f;
		const float DeepLandmark = 150f;

		const float HouseLook = 20f;
		const float Downsizing = 30f;
		const float HouseToMedium = 45f;
		const float HouseToLarge = 90f;

		const float FirstShopStep = 30f;
		const float SecondShopStep = 75f;
		const float SecondRoomLevel = 20f;
		const float ThirdRoomLevel = 45f;
		const float ResortToHotel = 60f;
		const float ResortToGrandHotel = 120f;

		internal const float StationCore = 90f;
		internal const float StationModule = 45f;
		internal const float SiloBay = 90f;
		internal const float SiloPart = 45f;
		internal const float Spaceplane = 60f;
		internal const float LandmarkGrowth = 90f;
		internal const float Bunker = 120f;
		internal const float Generator = 120f;
		internal const float Vault = 180f;
		internal const float BridgeLook = 20f;
		internal const float BridgeWalkway = 45f;

		const float LongestInGodMode = 10f;

		/// <summary>How fast a job of that many seconds goes. In god mode every job is done within ten seconds.</summary>
		public static float Pace(float seconds) => GodMode.Enabled ? Mathf.Max(1f, seconds / LongestInGodMode) : 1f;

		/// <summary>How long a job of that many seconds really takes.</summary>
		public static float Taken(float seconds) => seconds / Pace(seconds);

		public static float ToBuild(GameObject prefab) =>
			prefab.TryGetComponent<IDeepFoundation>(out _) ? DeepLandmark : prefab.TryGetComponent<ILandmark>(out _) ? Landmark : prefab.GetComponent<Building>().buildingSize switch
			{
				BuildingSize.Small => SmallHouse,
				BuildingSize.Medium => MediumHouse,
				BuildingSize.Large => LargeHouse,
				BuildingSize.Store => Shop,
				_ => Service
			};

		public static float ToRenovate(BuildingSize from, BuildingSize to) =>
			to == from ? HouseLook : to == BuildingSize.Small || from == BuildingSize.Large ? Downsizing
			: to == BuildingSize.Medium ? HouseToMedium : HouseToLarge;

		public static float ForShopStep(int depth) => depth <= 1 ? FirstShopStep : SecondShopStep;

		public static float ForRoomAfter(int level) => level <= 1 ? SecondRoomLevel : ThirdRoomLevel;

		public static float ForResort(ResortLevel level) => level.Next == null ? ResortToGrandHotel : ResortToHotel;

		/// <summary>For a question or a note, such as "1 min 30 s".</summary>
		public static string Describe(float seconds)
		{
			int whole = Mathf.CeilToInt(Taken(seconds));
			return whole < 60 ? $"{whole} seconds" : whole % 60 == 0 ? $"{whole / 60} min" : $"{whole / 60} min {whole % 60} s";
		}

		/// <summary>For something that counts down, such as "1:30 left".</summary>
		public static string Left(float seconds)
		{
			int whole = Mathf.Max(0, Mathf.CeilToInt(seconds));
			return $"{whole / 60}:{whole % 60:00} left";
		}
	}
}
