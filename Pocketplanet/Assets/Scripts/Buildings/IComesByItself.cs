namespace Buildings
{
	/// <summary>A building that turns up through an event. By hand it can only be built in god mode.</summary>
	internal interface IComesByItself
	{
		void Appear() => HangarRise.Begin((Building)this);
	}
}
