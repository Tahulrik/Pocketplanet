namespace Buildings
{
	public sealed class Airport : Terminal
	{
		internal override string Vehicle => "Plane";
		internal override string NoPartner => "Needs a second airport further away";
		internal override int MiniatureOrder => 5;
	}
}
