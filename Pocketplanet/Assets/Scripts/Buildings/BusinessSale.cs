using Saving;
using UnityEngine;

namespace Buildings
{
	/// <summary>What becomes of a business in the hands of somebody who ruins it, which shows after a while.</summary>
	internal sealed class BusinessSale
	{
		const float SecondsToDecline = 120f;
		const string Remaining = "untilDecline";

		readonly Building building;
		readonly IBusiness business;
		float? untilDecline;

		internal BusinessSale(Building building, IBusiness business)
		{
			this.building = building;
			this.business = business;
		}

		// Its rooms must not vanish while the player looks at them.
		bool CanDecline => building.Ready && !building.IsOnFire && !building.IsUnderWork && HouseInterior.Observed != building;

		internal bool TrySell()
		{
			if (building.IsAbandoned || untilDecline != null)
				return false;
			untilDecline = SecondsToDecline;
			return true;
		}

		internal void Advance(float seconds)
		{
			if (untilDecline is not { } left)
				return;
			untilDecline = left - seconds;
			if (untilDecline > 0f || !CanDecline)
				return;
			untilDecline = null;
			if (!business.TryLoseLevel())
				building.TryAbandon();
		}

		internal void Save(SavedValues to)
		{
			if (untilDecline is { } left)
				to.Set(Remaining, left);
		}

		internal void Load(SavedValues from) =>
			untilDecline = from.Has(Remaining) ? from.Number(Remaining) : null;
	}
}
