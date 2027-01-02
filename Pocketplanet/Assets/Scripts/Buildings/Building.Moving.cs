using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	public abstract partial class Building
	{
		internal BuildingMove Move { get; private set; }

		/// <summary>The ground it stands on, or null once it is lost.</summary>
		internal PlacementResult? Plot => destroyed || occupant == null ? null : occupant.Placement;
		internal virtual bool CanMove => Plot != null && (Ready || IsAbandoned) && !IsOnFire && !IsUnderWork;

		/// <summary>False while something on its way counts on finding it here.</summary>
		internal virtual bool CanLeaveNow => true;

		/// <summary>Why it can't go to a place, or none. A place without room is refused already.</summary>
		internal virtual PlacementReason ObjectionTo(PlacementResult plot) => plot.Reason;
		/// <summary>Everyone who is out of sight in here, whether or not they count as being inside.</summary>
		internal virtual IEnumerable<GameObject> Hidden => PeopleInside;
		internal virtual Sprite LookAt(PlacementResult plot) => Facade.sprite;
		internal virtual IWorkCover RaiseCoverOn(SpriteRenderer picture, PlacementResult plot) =>
			WorkScaffold.Raise(picture, picture.transform.parent, ScaffoldPurpose.Upgrade, picture.sprite);

		internal bool TryMove(PlacementResult plot, GameHandler payer)
		{
			if (!CanMove || payer == null || payer.gamePoints < MoveRules.Price || ObjectionTo(plot) != PlacementReason.None)
				return false;
			var stand = MoveStand.ForPlotOf(this);
			if (!stand.Plot.Settle(plot))
			{
				Destroy(stand.gameObject);
				return false;
			}
			CityAudio.Current?.Feedback(CityCue.Relocate);
			payer.SpendGamePoint(MoveRules.Price);
			ContinueMove(stand, 0f);
			return true;
		}

		internal void ContinueMove(MoveStand stand, float progress)
		{
			Move = BuildingMove.Begin(this, stand, progress);
			RefreshActions();
			RefreshCondition();
		}

		internal void EndMove(bool completed)
		{
			Move = null;
			if (completed)
				AudioManager.Active?.At(Cue.Build, transform.position, .42f);
			RefreshActions();
			RefreshCondition();
		}

		/// <summary>Changes places within one frame, so nobody notices that it was without ground.</summary>
		internal bool Relocate(PlacementResult plot)
		{
			if (Plot is not { } old)
				return false;
			var guests = new CarriedGuests(this);
			occupant.Release();
			bool moved = occupant.Settle(plot);
			if (!moved)
			{
				occupant.Settle(old);
				return false;
			}
			BuildingFoundation.Widen(gameObject, old.Range.Length, plot.Range.Length, PlanetHost.Active.Planet.Frame.Radius);
			guests.Follow();
			OnRelocated();
			return true;
		}

		/// <summary>It stands somewhere else now. Whatever was fitted to the old place has to be fitted again.</summary>
		protected virtual void OnRelocated() { }
	}
}
