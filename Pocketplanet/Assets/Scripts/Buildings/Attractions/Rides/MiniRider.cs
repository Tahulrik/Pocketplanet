using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>A small copy of one visitor on one ride.</summary>
	internal sealed class MiniRider
	{
		readonly GameObject visitor;
		readonly Building place;
		readonly CitizenBehaviour person;
		readonly Ride ride;
		readonly MiniFigure figure;
		readonly int seat;
		float time;

		internal MiniRider(GameObject visitor, Building place, Ride ride, int seat, RowDepthStyle style)
		{
			this.visitor = visitor;
			this.place = place;
			this.ride = ride;
			this.seat = seat;
			person = visitor.GetComponent<CitizenBehaviour>();
			figure = new MiniFigure(ride.transform, visitor, "Rider", ride.Order, style);
			Pose();
		}

		internal bool IsOver => visitor == null || !ride.isActiveAndEnabled || ride.IsOver(seat, time) || !IsInside;
		bool IsInside => person.CurrentAction is AttractionTrip && place.PeopleInside.Contains(visitor);

		internal bool Is(GameObject somebody) => visitor == somebody;
		internal bool Takes(Ride other, int place) => ride == other && seat == place;

		internal void Advance(float seconds)
		{
			time += seconds;
			Pose();
		}

		internal void Remove() => figure.Remove();

		void Pose()
		{
			var pose = ride.PoseAt(seat, time);
			figure.Show(pose != null);
			if (pose is not { } now)
				return;
			figure.Root.localPosition = now.Feet;
			figure.Root.localScale = new Vector3(now.FacesLeft ? -1f : 1f, 1f, 1f) * MiniFigure.Size;
		}
	}
}
