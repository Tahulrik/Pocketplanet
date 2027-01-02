namespace Buildings
{
	/// <summary>Supplies shops like any factory, and the neighbours don't mind it.</summary>
	public sealed class CleanFactory : Factory, IComesByItself
	{
		public override int Nuisance => 0;
	}
}
