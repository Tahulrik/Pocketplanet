using Saving;

namespace Citizens.Jobs
{
	internal sealed partial class JobPost
	{
		internal void Save(SavedValues to)
		{
			to.Set("worked", worked);
			to.Set("extraShifts", ExtraShifts);
		}

		internal void Load(SavedValues from)
		{
			worked = from.Number("worked");
			ExtraShifts = from.Whole("extraShifts");
		}
	}
}
