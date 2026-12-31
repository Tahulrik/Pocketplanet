using Buildings;

namespace Citizens.Actions
{
	/// <summary>Walks to the silo and waits inside for the spaceplane.</summary>
	internal sealed class BoardPlane : BuildingVisit
	{
		readonly Spaceport port;

		internal BoardPlane(Citizen_Civilian person, Building silo, Spaceport port)
			: base(person, silo, float.PositiveInfinity) => this.port = port;

		// The port gives up on anyone who is stunned, robbed or carried off on the way.
		internal bool Holds => Self != null && Self.CurrentAction == this && !actionPaused
			&& Self.stats.CurrentStatus is (Status.Alive or Status.Injured);
		internal bool IsWaiting => Inside && Holds;

		protected override bool CanStay => base.CanStay && port.Expects(this);
		protected override void OnDeparture(bool completed) { }
	}
}
