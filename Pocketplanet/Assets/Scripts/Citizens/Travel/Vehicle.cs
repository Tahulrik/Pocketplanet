using System.Collections.Generic;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens
{
	/// <summary>A car or helicopter. It takes its driver and whoever they bring along to a goal, and waits there.</summary>
	internal sealed class Vehicle : MonoBehaviour, IRide
	{
		const int CarOrder = -1;
		const int FlightOrder = 3;
		const int ParkedOrder = 2;
		const float Cruise = 1.9f;
		const float ClimbSpeed = 2.2f;
		const float Near = .05f;
		const float Level = .02f;

		readonly List<SubwayRider> riders = new();
		SpriteRenderer picture;
		CitizenAction errand;
		Transform goal;
		CitizenBehaviour goalPerson;
		Transform home;
		Transform perch;
		float arc;
		float height;
		bool isMoving;
		bool isRetired;

		internal VehicleModel Model { get; private set; }
		internal CitizenBehaviour Driver { get; private set; }
		internal bool IsMoving => isMoving;
		internal bool IsFree => Driver is null && !isMoving && !isRetired;
		public float ExitArc { get; private set; }

		internal static Vehicle Create(VehicleModel model)
		{
			var vehicle = new GameObject(model.Picture.name).AddComponent<Vehicle>();
			vehicle.Model = model;
			vehicle.picture = vehicle.gameObject.AddComponent<SpriteRenderer>();
			vehicle.picture.sprite = model.Picture;
			if (model.Flies)
				Rotor.Fit(vehicle, vehicle.picture);
			return vehicle;
		}

		/// <summary>Where it belongs when nobody uses it. Without a perch it is out of sight at home.</summary>
		internal void BelongsTo(Transform home, Transform perch)
		{
			this.home = home;
			this.perch = perch;
			Stow();
		}

		internal void GiveTo(CitizenBehaviour driver)
		{
			Driver = driver;
			driver.Travel.Vehicle = this;
		}

		internal void TakeBack()
		{
			if (Driver != null)
				Driver.Travel.Vehicle = null;
			Driver = null;
			if (!isMoving)
				Stow();
		}

		/// <summary>Its owner is gone. It still brings everyone on board to safety first.</summary>
		internal void Retire()
		{
			isRetired = true;
			if (!isMoving)
				Destroy(gameObject);
		}

		internal void Carry(CitizenBehaviour lead, Transform destination, CitizenBehaviour person)
		{
			float from = Reach.ArcOf(lead);
			height = IsParked ? Standing.Height : 0f;
			Unpark();
			arc = from;
			goal = destination;
			goalPerson = person;
			errand = lead.CurrentAction;
			ExitArc = Aim();
			riders.Clear();
			riders.Add(new SubwayRider(lead));
			if (errand is PublicServantAction { Passenger: { } passenger } && passenger != null)
				riders.Add(new SubwayRider(passenger));
			foreach (var rider in riders)
				rider.Board(this);
			isMoving = true;
			picture.enabled = true;
			picture.sortingOrder = Model.Flies ? FlightOrder : CarOrder;
			Show();
		}

		bool IsParked => perch != null && transform.parent == perch;
		PlanetCoord Standing => Reach.Frame.ToCoord(transform.position);
		bool IsGoingHome => goal != null && goal == home;
		float LandingHeight => IsGoingHome && perch != null ? Reach.Frame.ToCoord(perch.position).Height : 0f;

		float Aim()
		{
			if (errand.StandOff > 0f)
				return Beside(Reach.ArcOf(goal), errand.StandOff);
			if (IsGoingHome && perch != null)
				return Reach.Frame.ToCoord(perch.position).Arc;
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
			if (!isMoving || Time.deltaTime <= 0f)
				return;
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
		}

		CitizenBehaviour Lead => riders[0].Person == Driver ? Driver : null;

		void GiveUp()
		{
			if (goal != null)
				ExitArc = Reach.Land.Shore(arc);
			goal = null;
		}

		void Drive()
		{
			float left = Reach.Roads.Walk(arc, ExitArc);
			float step = Model.Speed * Time.deltaTime;
			if (Reach.Roads.IsSea(arc) || float.IsInfinity(left) || left <= Near)
			{
				Arrive();
				return;
			}
			Advance(Reach.Roads.Heading(arc, ExitArc), Mathf.Min(step, left));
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
		}

		void Show()
		{
			transform.position = Reach.Frame.ToWorld(new PlanetCoord(arc, height));
			transform.rotation = Reach.Frame.UprightRotation(arc);
			foreach (var rider in riders)
				if (rider.Exists)
					rider.MoveTo(transform.position);
		}

		void Arrive()
		{
			isMoving = false;
			arc = Reach.Land.Shore(arc);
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
			picture.enabled = perch != null;
			if (perch == null)
				return;
			transform.SetParent(perch, false);
			transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
			picture.flipX = false;
			picture.sortingOrder = ParkedOrder;
			// On its perch it is shaded with the building's layer.
			if (perch.GetComponentInParent<RowDepthStyle>() is { } layer)
				foreach (var part in GetComponentsInChildren<SpriteRenderer>(true))
					layer.SetBaseColor(part, Color.white);
		}

		void Unpark()
		{
			if (!IsParked)
				return;
			var layer = perch.GetComponentInParent<RowDepthStyle>();
			transform.SetParent(null);
			transform.localScale = Vector3.one;
			foreach (var part in GetComponentsInChildren<SpriteRenderer>(true))
			{
				if (layer != null)
					layer.Forget(part);
				part.color = Color.white;
			}
		}
	}
}
