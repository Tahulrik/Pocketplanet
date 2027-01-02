using Buildings;
using Citizens.Jobs;

namespace Citizens.Actions
{
	/// <summary>Walks to the silo and waits inside for the spaceplane, unless the waiting room is full.</summary>
	internal sealed class BoardPlane : BuildingVisit
	{
		readonly SpaceLounge lounge;

		internal BoardPlane(Citizen_Civilian person, Building silo, SpaceLounge lounge, Job job = null)
			: base(person, silo, float.PositiveInfinity)
		{
			this.lounge = lounge;
			Job = job;
		}

		/// <summary>Only for crew on their way to work.</summary>
		internal Job Job { get; }

		// The lounge gives up on anyone who is stunned, robbed or carried off on the way.
		internal bool Holds => Self != null && (Job == null || ((Citizen_Civilian)Self).Job == Job) && Self.CurrentAction == this && !actionPaused
			&& Self.stats.CurrentStatus is (Status.Alive or Status.Injured);
		internal bool IsWaiting => Inside && Holds;

		protected override bool CanStay => base.CanStay && lounge.Expects(this);
		protected override bool CanEnter => lounge.Room.HasRoom(1);
		protected override void OnArrival() => lounge.Enter(this);
		protected override void OnDeparture(bool completed) { }
	}
}
