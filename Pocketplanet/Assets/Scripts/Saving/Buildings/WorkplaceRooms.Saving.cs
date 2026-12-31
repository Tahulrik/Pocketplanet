namespace Buildings
{
	internal sealed partial class WorkplaceRooms
	{
		/// <summary>The level of a shop's second room, also while its trade has only one.</summary>
		internal int HiddenReinforcement
		{
			get => reinforcementLevel;
			set => reinforcementLevel = value;
		}
	}
}
