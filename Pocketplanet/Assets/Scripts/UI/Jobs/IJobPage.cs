/// <summary>One list in the window about work.</summary>
internal interface IJobPage
{
	string Title { get; }
	/// <summary>False once what it is about has gone.</summary>
	bool Exists { get; }
	/// <summary>Changes when the rows have to be made anew, not when only their texts change.</summary>
	int Version { get; }
	void Fill(JobList list);
}
