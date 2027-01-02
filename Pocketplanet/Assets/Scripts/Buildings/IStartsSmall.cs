namespace Buildings
{
	/// <summary>A building that is put up small and gets its full front with an upgrade. Its plot has room for that from the start.</summary>
	internal interface IStartsSmall
	{
		bool IsSmall { get; }
	}
}
