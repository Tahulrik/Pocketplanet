/// <summary>One view of the small menu about work.</summary>
internal interface IJobCard
{
	/// <summary>False once what it is about has gone.</summary>
	bool Exists { get; }
	/// <summary>Changes when the card has to be drawn again.</summary>
	int Version { get; }
	void Draw(JobSheet sheet);
}
