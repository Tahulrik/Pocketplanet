using System.Collections.Generic;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens
{
	/// <summary>A car or helicopter. It takes its driver and whoever they bring along to a goal, and waits there.</summary>
	internal sealed class Vehicle : StationVehicle, IRide, IAircraft
	{
		const int FlightOrder = 3;
		const float Cruise = 1.9f;
		const float ClimbSpeed = 2.2f;
		const float Near = .05f;
		const float Level = .02f;
		const float OffTheGround = .5f;

		readonly List<SubwayRider> riders = new();
		readonly SmallCrash crash = new();
		SpriteRenderer picture;
		CitizenAction errand;
		Transform goal;
		CitizenBehaviour goalPerson;
		Transform home;
		Perch perch;
		float arc;
		float? kerb;
		float height;
		bool isMoving;
		bool crossing;
		float departed;
		bool isRetired;

		internal VehicleModel Model { get; private set; }
		internal bool IsMoving => isMoving;
		/// <summary>Shows who sits inside, for cars with see-through windows.</summary>
		internal CarWindow Window { get; set; }
		/// <summary>Where it stands, or where it is going to stop.</summary>
		internal float Arc => isMoving ? ExitArc : arc;
		internal override bool IsFree => Driver is null && !isMoving && !isRetired && !crash.IsLost;
		public Vector2? InTheAir => Model.Flies && isMoving && !crash.IsFalling && height > OffTheGround ? transform.position : null;
		public float ExitArc { get; private set; }

		internal static Vehicle Create(VehicleModel model)
		{
			var vehicle = new GameObject(model.Picture.name).AddComponent<Vehicle>();
			vehicle.Model = model;
			vehicle.picture = vehicle.gameObject.AddComponent<SpriteRenderer>();
			vehicle.picture.sprite = model.Picture;
			if (model.Flies)
			{
				Rotor.Fit(vehicle, vehicle.picture);
				AirTraffic.Enter(vehicle);
			}
			else
				RoadLayer.Attach(vehicle.gameObject);
			return vehicle;
		}

		void OnDestroy() => AirTraffic.Leave(this);

		public void Strike() => BringDown();

		public void BringDown()
		{
			if (InTheAir is not { } place)
				return;
			float way = ArcRange.SignedDelta(arc, ExitArc, Reach.Frame.Circumference);
			crash.Begin(Reach.Frame, place, Mathf.Sign(way) * Model.Speed);
		}

		void FallDown()
		{
			bool isDown = crash.Fall(transform, Reach.Frame, Time.deltaTime);
			foreach (var rider in riders)
				if (rider.Exists)
					rider.MoveTo(transform.position);
			if (isDown)
				LieInPieces();
		}

		void LieInPieces()
		{
			isMoving = false;
			arc = Reach.ArcOf(this);
			CrashLanding.Surface(riders, Reach.Frame, arc);
			riders.Clear();
			if (isRetired)
				Destroy(gameObject);
			else
			{
				TakeBack();
				Stow();
			}
		}

		/// <summary>Where it belongs when nobody uses it. Without a perch it is out of sight at home.</summary>
		internal void BelongsTo(Transform home, Transform perch)
		{
			this.home = home;
			this.perch = perch != null ? new Perch(perch) : null;
			Stow();
		}

		/// <summary>It stops this far beside a door, and never on a bridge.</summary>
		internal void ParkBesideDoors(float distance) => kerb = distance;

		/// <summary>Out of sight at this place.</summary>
		internal void PutAside(float place)
		{
			arc = place;
			picture.enabled = false;
		}

		internal void LeaveAtKerb()
		{
			height = RoadLanes.Kerb;
			picture.enabled = true;
			Show();
		}

		internal void Assign(CitizenBehaviour driver) => Driver = driver;

		/// <summary>For a crew, which then goes everywhere with it.</summary>
		internal void GiveTo(CitizenBehaviour driver)
		{
			Assign(driver);
			driver.Travel.Vehicle = this;
		}

		internal override void TakeBack()
		{
			if (Driver == null && crash.IsLost)
				return;
			if (Driver != null)
				Driver.Travel.Vehicle = null;
			Driver = null;
			if (!isMoving)
				Stow();
		}

		/// <summary>It still brings everyone on board to safety first.</summary>
		internal override void Retire()
		{
			isRetired = true;
			if (!isMoving)
				Destroy(gameObject);
		}

		/// <summary>Where people would stand if it stopped here.</summary>
		internal float ExitOnFoot => Ground(arc);

		/// <summary>It is gone for good. Whoever sits inside gets out at the roadside.</summary>
		internal void Wreck()
		{
			Military.Blast.At(transform.position, .4f, picture.sortingOrder + 1);
			Retire();
			if (!isMoving)
				return;
			GiveUp();
			Arrive();
		}

		internal void Carry(CitizenBehaviour lead, Transform destination, CitizenBehaviour person)
		{
			float from = Reach.ArcOf(lead);
			height = IsParked ? Standing.Height : StreetHeight;
			perch?.Release(transform);
			arc = from;
			goal = destination;
			goalPerson = person;
			errand = lead.CurrentAction;
			ExitArc = Aim();
			riders.Clear();
			riders.Add(new SubwayRider(lead));
			if (errand is PublicServantAction { Passenger: { } passenger } && passenger != null)
				riders.Add(new SubwayRider(passenger));
			if (Window != null)
				Window.Show(lead);
			foreach (var rider in riders)
				rider.Board(this);
			isMoving = true;
			crossing = false;
			departed = Time.time;
			picture.enabled = true;
			picture.sortingOrder = FlightOrder;
			Show();
			if (!Model.Flies && errand is not PublicServantAction)
				CityAudio.Current?.At(CityCue.Toot, transform.position, .09f, 22);
		}

		float StreetHeight => Model.Flies ? 0f : RoadLanes.Kerb;
		bool HasPerch => perch is { Exists: true };
		bool IsParked => HasPerch && perch.Holds(transform);
		PlanetCoord Standing => Reach.Frame.ToCoord(transform.position);
		bool IsGoingHome => goal != null && goal == home;
		float LandingHeight => IsGoingHome && HasPerch ? perch.Place.Height : 0f;

		float Aim()
		{
			if (errand.StandOff > 0f)
				return Beside(Reach.ArcOf(goal), errand.StandOff);
			if (IsGoingHome && HasPerch)
				return perch.Place.Arc;
			if (kerb is { } beside)
				return Reach.Land.Ashore(Reach.ArcOf(goal) + beside);
			return Reach.Land.Shore(goalPerson != null ? Reach.ArcOf(goalPerson) : Reach.ArcOf(goal));
		}

		// On the side they come from, or behind it when that is in the sea.
		float Beside(float place, float distance)
		{
			float side = ArcRange.SignedDelta(place, arc, Reach.Frame.Circumference) < 0f ? -1f : 1f;
			foreach (float spot in new[] { place + side * distance, place - side * distance })
				if (!Reach.Land.IsSea(spot) && Reach.Land.SameLand(spot, place))
					return ArcRange.Wrap(spot, Reach.Frame.Circumference);
			return Reach.Land.Shore(place);
		}

		void Update()
		{
			if (crash.IsReplacedNow() && !isMoving)
				Stow();
			if (!isMoving)
				LeaveBrokenBridge();
			if (!isMoving || Time.deltaTime <= 0f)
				return;
			if (crash.IsFalling)
			{
				FallDown();
				return;
			}
			riders.RemoveAll(rider => !rider.Exists);
			if (goal != null && riders.Count > 0 && Lead is { } lead && lead.CurrentAction == errand && !isRetired)
				ExitArc = Aim();
			else
				GiveUp();
			if (Model.Flies)
				Fly();
			else
				Drive();
			Show();
			if (!isMoving)
				return;
			if (Model.Flies)
				CityAudio.Current?.Track(CityCue.Rotor, transform.position, .13f);
			else
				RoadSound();
		}

		// A parked car would hang over the gap.
		void LeaveBrokenBridge()
		{
			if (Model.Flies || !picture.enabled || IsParked || !Reach.Roads.IsSea(arc))
				return;
			arc = Ground(arc);
			Show();
		}

		void RoadSound()
		{
			if (goal && errand is PublicServantAction { ActionCompleted: false, actionPaused: false } response)
				CityAudio.Current?.Respond(response, transform.position);
			CityAudio.Current?.Track(CityCue.Traffic, transform.position, .105f, Mathf.Lerp(.8f, 1.06f, Time.time - departed));
		}

		CitizenBehaviour Lead => riders[0].Person == Driver ? Driver : null;

		void GiveUp()
		{
			if (goal != null)
				ExitArc = Ground(arc);
			goal = null;
		}

		float Ground(float place) => kerb.HasValue ? Reach.Land.Ashore(place) : Reach.Land.Shore(place);

		void Drive()
		{
			float left = Reach.Roads.Walk(arc, ExitArc);
			float step = Model.Speed * Time.deltaTime;
			if (Reach.Roads.IsSea(arc) || float.IsInfinity(left) || left <= Near)
			{
				Arrive();
				return;
			}
			float heading = Reach.Roads.Heading(arc, ExitArc);
			height = RoadLanes.Steer(height, heading, left, Time.deltaTime);
			Advance(heading, Mathf.Min(step, left));
			bool onBridge = Reach.Roads.IsCrossing(arc);
			if (onBridge && !crossing)
				CityAudio.Current?.At(CityCue.Bridge, transform.position, .15f, 4);
			crossing = onBridge;
		}

		void Fly()
		{
			float offset = ArcRange.SignedDelta(arc, ExitArc, Reach.Frame.Circumference);
			float left = Mathf.Abs(offset);
			if (left > Near)
				Advance(Mathf.Sign(offset), Mathf.Min(Model.Speed * Time.deltaTime, left));
			float aim = left <= Near ? LandingHeight : Mathf.Min(Cruise, LandingHeight + left);
			height = Mathf.MoveTowards(height, aim, ClimbSpeed * Time.deltaTime);
			if (left <= Near && Mathf.Abs(height - LandingHeight) <= Level)
				Arrive();
		}

		void Advance(float heading, float distance)
		{
			arc = ArcRange.Wrap(arc + heading * distance, Reach.Frame.Circumference);
			picture.flipX = heading > 0f;
			if (Window != null)
				Window.Face(picture.flipX);
		}

		void Show()
		{
			transform.position = Reach.Frame.ToWorld(new PlanetCoord(arc, height));
			transform.rotation = Reach.Frame.UprightRotation(arc);
			if (!Model.Flies)
				SortOnRoad();
			foreach (var rider in riders)
				if (rider.Exists)
					rider.MoveTo(transform.position);
		}

		void SortOnRoad()
		{
			int order = RoadLanes.OrderAt(height);
			picture.sortingOrder = order;
			if (Window != null)
				Window.Order = order;
		}

		void Arrive()
		{
			isMoving = false;
			arc = Ground(arc);
			if (!Model.Flies)
			{
				height = RoadLanes.Kerb;
				Show();
			}
			if (Window != null)
				Window.Clear();
			var street = Reach.Frame.ToWorld(new PlanetCoord(arc, 0f));
			foreach (var rider in riders)
				if (rider.Exists)
					rider.Surface(street);
			riders.Clear();
			if (isRetired)
				Destroy(gameObject);
			else if (Driver == null)
				Stow();
		}

		void Stow()
		{
			picture.enabled = HasPerch && !crash.IsLost;
			if (HasPerch)
				perch.Take(picture);
		}
	}
}
