using System;
using Citizens;

namespace Buildings
{
	/// <summary>Where arrested robbers serve their sentence. What becomes of them afterwards is up to the station.</summary>
	internal sealed class CellBlock : StationGuests
	{
		const float SentenceSeconds = 30f;

		readonly Action<CitizenBehaviour> served;

		public CellBlock(Building station, Action<CitizenBehaviour> served) : base(station, SentenceSeconds) => this.served = served;

		/// <summary>Ends an arrest: they are no longer wanted, and free to get up to something new.</summary>
		public static void Release(CitizenBehaviour prisoner)
		{
			prisoner.committedCrime = false;
			prisoner.stats.EndArrest();
			prisoner.CurrentAction = null;
			prisoner.CurrentState = ActionState.Idle;
			prisoner.isStunned = false;
			if (prisoner.anim != null && prisoner.anim.isInitialized)
				prisoner.anim.SetBool("ActionPaused", false);
			if (prisoner is Citizen_Criminal criminal)
				criminal.PlanCrime();
		}

		protected override void Finish(CitizenBehaviour prisoner) => served(prisoner);
		protected override void CutShort(CitizenBehaviour prisoner) => Release(prisoner);
	}
}
