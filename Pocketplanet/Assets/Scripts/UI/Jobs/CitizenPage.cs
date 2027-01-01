using System.Collections.Generic;
using Citizens;
using Citizens.Jobs;

/// <summary>Everybody who could be put into a work slot, those without a job first.</summary>
internal sealed class CitizenPage : IJobPage
{
	readonly JobPost post;
	readonly JobWindow window;

	public CitizenPage(JobPost post, JobWindow window)
	{
		this.post = post;
		this.window = window;
	}

	public string Title => "Who should work here?";
	public bool Exists => post.Place != null && Workplaces.HasSlots(post.Place) && post.HasRoom;
	public int Version => 0;

	public void Fill(JobList list)
	{
		var people = Candidates();
		if (people.Count == 0)
			list.AddNote("Nobody else lives here yet");
		foreach (var (person, score) in people)
			list.AddChoice(person, CharacterNames.Of(person.gameObject), () => StatusOf(person, score),
				score > 0f ? () => Choose(person) : null);
	}

	static string StatusOf(Citizen_Civilian person, float score) =>
		person == null ? "" : score > 0f ? WorkerStatus.WorkOf(person) : "No way to get here";

	void Choose(Citizen_Civilian person)
	{
		if (person != null)
			window.Decide(SupplyRisk.OfKeeping(person, post), () => post.TryKeep(person), leave: true);
	}

	List<(Citizen_Civilian person, float score)> Candidates()
	{
		var people = new List<(Citizen_Civilian person, float score)>();
		foreach (var someone in WorldObjects.People)
			if (someone is Citizen_Civilian person && person != null && person.KeptAt != post)
				people.Add((person, LabourMarket.ScoreOf(person, post.Place)));
		people.Sort((a, b) => RankOf(a) != RankOf(b) ? RankOf(a).CompareTo(RankOf(b)) : b.score.CompareTo(a.score));
		return people;
	}

	static int RankOf((Citizen_Civilian person, float score) one) =>
		one.score <= 0f ? 3 : one.person.KeptAt != null ? 2 : one.person.Job != null ? 1 : 0;
}
