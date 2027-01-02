using System.Collections.Generic;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	public sealed partial class Resort : Building, ILandmark, IShapesItsGround, IPlacementPreview, IBusiness
	{
		const int BasicChairs = 4;
		static readonly List<Resort> resorts = new();
		internal static IReadOnlyList<Resort> ActiveResorts => resorts;

		[SerializeField] SkiSlope slope;
		[SerializeField] BeachFront beach;
		[SerializeField] Garden garden;
		[SerializeField] ResortPictures skiPictures;
		[SerializeField] ResortPictures beachPictures;
		[SerializeField] ResortPictures countryPictures;
		[SerializeField] ResortPictures desertPictures;
		ResortKind? kind;
		int nextRoom;
		UpgradeWork rise;

		internal ResortKind Kind => (kind ??= FindKind()) ?? ResortKind.Ski;
		internal string DisplayName => Level.NameOf(Kind);
		ResortGrounds Grounds => Kind switch
		{
			ResortKind.Beach => beach,
			ResortKind.Country or ResortKind.Desert => garden,
			_ => slope
		};
		internal ResortLevel Level { get; private set; } = ResortLevel.Lodge;
		GuestSuites suites;
		internal GuestSuites Suites => suites ??= new GuestSuites(this);
		internal int HappinessBonus { get; set; }
		internal int ExtraChairs { get; set; }
		internal bool HasCabins { get; set; }
		internal int GuestPlaces => Level.Guests + ExtraBeds - Suites.BedsLost;
		internal bool CanUpgrade => Level.Next != null && Ready && !IsOnFire && !IsUnderWork;
		internal override IWorkInProgress Work => rise != null ? rise : base.Work;
		internal int Chairs => BasicChairs + ExtraChairs;
		internal bool Open => IsOperational && !IsOnFire && Grounds.IsBuilt;
		internal bool HasRoom => PeopleInside.Count - Suites.GuestsInside < GuestPlaces;
		internal float StaySeconds(int outings) => Grounds.StaySeconds(outings);

		internal override PlacementReason ObjectionTo(PlacementResult plot)
		{
			if (!plot.IsValid || KindOn(plot.OnMountain, plot.Row, plot.Range) == Kind)
				return plot.Reason;
			return Kind switch
			{
				ResortKind.Beach => PlacementReason.NoBeach,
				ResortKind.Country => PlacementReason.NoCountryside,
				ResortKind.Desert => PlacementReason.NoDesertMountain,
				_ => PlacementReason.NoSnow
			};
		}

		// The old grounds were shaped for the old place, so new ones come from the prefab.
		protected override void OnRelocated()
		{
			if (!new Saving.BuildingCatalog().Find(Saving.BuildingCatalog.NameOf(gameObject)).TryGetComponent<Resort>(out var original))
				return;
			switch (Kind)
			{
				case ResortKind.Beach: Renew(ref beach, original.beach); break;
				case ResortKind.Country or ResortKind.Desert: Renew(ref garden, original.garden); break;
				default: Renew(ref slope, original.slope); break;
			}
			Grounds.Build(this);
		}

		static void Renew<T>(ref T grounds, T original) where T : ResortGrounds
		{
			var old = grounds.gameObject;
			grounds = Instantiate(original, old.transform.parent, false);
			grounds.name = old.name;
			old.SetActive(false);
			Destroy(old);
		}

		// Everyone who is here or on the way.
		int Guests
		{
			get
			{
				int guests = 0;
				foreach (var person in WorldObjects.People)
					if (person != null && person.CurrentAction is ResortVisit visit && visit.CurrentActionTarget == gameObject)
						guests++;
				return guests;
			}
		}

		void OnEnable() => resorts.Add(this);
		void OnDisable() => resorts.Remove(this);

		protected override void Start()
		{
			base.Start();
			if (Kind != ResortKind.Ski)
				ResortFront.Show(this, PictureOf(Level));
			Grounds.Build(this);
		}

		public Sprite PictureAt(PlacementResult placement) =>
			PicturesOf(KindOn(placement.OnMountain, placement.Row, placement.Range)).Of(ResortLevel.Lodge);

		internal Sprite PictureOf(ResortLevel level) => PicturesOf(Kind).Of(level);

		ResortPictures PicturesOf(ResortKind resortKind) => resortKind switch
		{
			ResortKind.Beach => beachPictures,
			ResortKind.Country => countryPictures,
			ResortKind.Desert => desertPictures,
			_ => skiPictures
		};

		/// <summary>For a resort that has not been built yet.</summary>
		internal void PlanOn(PlacementResult placement)
		{
			kind = KindOn(placement.OnMountain, placement.Row, placement.Range);
			Facade.sprite = PictureOf(Level);
		}

		// What it stands on decides, and that is known as soon as its place is reserved.
		ResortKind? FindKind() => TryGetComponent<PlanetOccupant>(out var place) && place.IsReserved
			? KindOn(place.OnMountain, place.Row, ReservedRange(PlanetHost.Active.Planet)) : null;

		static ResortKind KindOn(bool mountain, SurfaceRow row, ArcRange range)
		{
			var surface = PlanetHost.Active.Planet.Surface;
			if (mountain)
				return surface.MountainAt(row, range.Center)?.Climate switch
				{
					MountainKind.Snow => ResortKind.Ski,
					MountainKind.Desert => ResortKind.Desert,
					_ => ResortKind.Country
				};
			return Beaches.SeaSide(surface.Profile, range) != 0 ? ResortKind.Beach : ResortKind.Country;
		}

		ArcRange ReservedRange(IPlanet planet) => ArcRange.Centered(
			planet.Frame.ToCoord(transform.position).Arc, PlanetFootprint.For(gameObject).Width, planet.Frame.Circumference);

		internal bool TryUpgrade(GameHandler payer)
		{
			if (!CanUpgrade || !UpgradePrice.CanPay(payer, Level.Next.Price))
				return false;
			UpgradePrice.Pay(payer, Level.Next.Price);
			BeginRise();
			return true;
		}

		void BeginRise()
		{
			rise = UpgradeWork.Begin(this, WorkTimes.ForResort(Level.Next), EndRise);
			RefreshActions();
			RefreshCondition();
		}

		void EndRise(bool completed)
		{
			rise = null;
			if (!completed)
				return;
			Rise();
			RefreshActions();
			RefreshCondition();
		}

		// Every level is taller than the one before.
		internal override IWorkCover RaiseCover(ScaffoldPurpose purpose) => purpose == ScaffoldPurpose.Upgrade
			? WorkScaffold.Raise(this, purpose, PictureOf(Level.Next))
			: base.RaiseCover(purpose);

		void Rise()
		{
			Level = Level.Next;
			Workplace?.GrowResort(Level, Kind);
			MaxHealth += ResortLevel.ExtraHealth;
			Health += ResortLevel.ExtraHealth;
			ResortFront.Show(this, PictureOf(Level));
		}

		bool IBusiness.TryLoseLevel()
		{
			if (Level.Previous is not { } lower)
				return false;
			Evacuate();
			if (Workplace != null)
				foreach (var room in Workplace.ShrinkResort())
					Lose(room);
			Level = lower;
			LoseStrength(ResortLevel.ExtraHealth);
			ResortFront.Show(this, PictureOf(Level));
			RefreshActions();
			RefreshCondition();
			return true;
		}

		void Lose(WorkplaceRoom room)
		{
			if (room.Benefit == RoomBenefit.Happiness)
				HappinessBonus -= room.Bonus;
			Suites.Lose(room);
		}

		int ExtraBeds
		{
			get
			{
				int beds = 0;
				foreach (var room in InteriorRooms)
					if (room is WorkplaceRoom { Benefit: RoomBenefit.Guests, Suite: null })
						beds += room.Bonus;
				return beds;
			}
		}

		// Guests spread out over the rooms that are meant for them.
		internal InteriorRoom RoomForGuest()
		{
			var rooms = InteriorRooms;
			InteriorRoom room;
			do
				room = rooms[nextRoom++ % rooms.Count];
			while (room.Benefit == RoomBenefit.Chairs || room is WorkplaceRoom { Suite: not null });
			return room;
		}

		internal static Resort Pick(CitizenBehaviour person)
		{
			Resort selected = null;
			int count = 0;
			foreach (var resort in resorts)
				if (resort.Open && resort.Guests < resort.GuestPlaces && Reach.CanReach(person, resort) && Random.Range(0, ++count) == 0)
					selected = resort;
			return selected;
		}
	}
}
