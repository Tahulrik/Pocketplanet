using Saving;

namespace Buildings
{
	public partial class Building_Normal_Residence
	{
		/// <summary>Whether its first family has moved in. A home that never had power still waits for them.</summary>
		internal override void Prepare(SavedValues from) => populated = from.Flag("populated");

		private protected override void SaveUpgrades(SavedValues to) => to.Set("populated", populated);
	}
}
