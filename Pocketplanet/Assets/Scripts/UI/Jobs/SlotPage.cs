using System.Collections.Generic;
using Buildings;
using Citizens;
using Citizens.Jobs;
using UnityEngine.Events;

/// <summary>Every work slot of a building, with everyone who belongs to it.</summary>
internal sealed class SlotPage : IJobPage
{
	static readonly (SlotRule rule, string label)[] Rules =
		{ (SlotRule.Automatic, "Auto"), (SlotRule.First, "First"), (SlotRule.Closed, "Closed") };
	readonly Building place;
	readonly JobWindow window;
	readonly List<Citizen_Civilian> crew = new();

	public SlotPage(Building place, JobWindow window)
	{
		this.place = place;
		this.window = window;
	}

	public string Title => $"{SelectionNameplate.BuildingName(place)}  ·  Workers";
	public bool Exists => place != null && Workplaces.HasSlots(place);

	public int Version
	{
		get
		{
			int version = 17;
			foreach (var post in place.Staff.Posts)
			{
				version = version * 31 + (int)post.Rule;
				foreach (var person in CrewOf(post))
					version = (version * 31 + person.GetHashCode()) * 31 + (person.KeptAt == post ? 1 : 0);
			}
			return version;
		}
	}

	public void Fill(JobList list)
	{
		for (int i = 0; i < place.Staff.Posts.Count; i++)
		{
			var post = place.Staff.Posts[i];
			list.AddHeading($"Slot {i + 1}", ChoicesFor(post));
			if (post.IsClosed)
				list.AddNote("Nobody works here");
			foreach (var person in CrewOf(post))
				AddWorker(list, post, person);
			if (post.HasRoom)
				list.AddButtonRow("+  Add a worker", () => window.Open(new CitizenPage(post, window)));
		}
		list.AddNote("Kept workers always come back to their slot.");
		list.AddNote("A slot marked First is filled before the others.");
	}

	(string, bool, UnityAction)[] ChoicesFor(JobPost post)
	{
		var choices = new (string, bool, UnityAction)[Rules.Length];
		for (int i = 0; i < Rules.Length; i++)
		{
			var rule = Rules[i].rule;
			choices[i] = (Rules[i].label, post.Rule == rule, () => Choose(post, rule));
		}
		return choices;
	}

	void Choose(JobPost post, SlotRule rule) =>
		window.Decide(rule == SlotRule.Closed ? SupplyRisk.OfClosing(post) : null, () => post.SetRule(rule));

	void AddWorker(JobList list, JobPost post, Citizen_Civilian person)
	{
		bool kept = person.KeptAt == post;
		UnityAction keep = kept ? () => window.Decide(null, () => post.Release(person))
			: post.HasRoom ? () => window.Decide(SupplyRisk.OfKeeping(person, post), () => post.TryKeep(person)) : null;
		list.AddWorker(person, CharacterNames.Of(person.gameObject), () => WorkerStatus.Of(person, post), kept, keep,
			() => window.Open(new WorkplacePage(person, window)));
	}

	// On duty first, then whoever takes over, then those off shift.
	List<Citizen_Civilian> CrewOf(JobPost post)
	{
		crew.Clear();
		Add(post.Worker?.Person);
		Add(post.Relief?.Person);
		foreach (var person in post.Team)
			Add(person);
		if (post.Former is { Job: null, KeptAt: null } former && !post.IsClosed && former != null && UnityEngine.Time.time < former.RestedAt)
			Add(former);
		return crew;
	}

	void Add(Citizen_Civilian person)
	{
		if (person != null && !crew.Contains(person))
			crew.Add(person);
	}
}
