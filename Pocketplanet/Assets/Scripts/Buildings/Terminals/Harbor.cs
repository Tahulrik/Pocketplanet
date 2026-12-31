namespace Buildings
{
	public sealed class Harbor : Terminal
	{
		internal override string Vehicle => "Ship";
		internal override string NoPartner => "Needs a second harbor that a ship can reach";
		internal override int MiniatureOrder => -1;
	}
}
