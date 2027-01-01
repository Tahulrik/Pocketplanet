using System.Linq;
using Buildings;
using Citizens;
using Citizens.Jobs;

/// <summary>Every place where somebody could work.</summary>
internal sealed class WorkplacePage : IJobPage
{
	readonly Citizen_Civilian person;
	readonly JobWindow window;

	public WorkplacePage(Citizen_Civilian person, JobWindow window)
	{
		this.person = person;
		this.window = window;
	}

	public string Title => $"{CharacterNames.Of(person.gameObject)}  ·  Job";
	public bool Exists => person != null && LabourMarket.StaffNeeded;
	public int Version => 0;

	public void Fill(JobList list)
	{
		list.AddNote(WorkerStatus.WorkOf(person));
		if (person.KeptAt != null)
			list.AddButtonRow("Let them choose their own job", () => window.Decide(null, () => person.KeptAt?.Release(person), leave: true));
		var places = Workplaces.All().Where(Workplaces.HasSlots)
			.Select(place => (place, score: LabourMarket.ScoreOf(person, place))).OrderByDescending(one => one.score).ToArray();
		if (places.Length == 0)
			list.AddNote("Nobody in this city needs workers yet");
		foreach (var (place, score) in places)
			list.AddChoice(place.Facade != null ? place.Facade.sprite : null, SelectionNameplate.BuildingName(place),
				() => Describe(place, score), CanGo(place, score) ? () => Choose(place) : null);
	}

	bool CanGo(Building place, float score) => score > 0f && person.KeptAt?.Place != place && Workplaces.PostFor(person, place) != null;

	string Describe(Building place, float score)
	{
		if (place == null || place.Staff is not { } staff)
			return "";
		string offer = $"Staff {staff.Present} / {staff.Posts.Count} · Pays {JobRules.PayFor(place):0}";
		return person.KeptAt?.Place == place ? $"Kept here · {offer}"
			: score <= 0f ? "No way to get there"
			: staff.IsClosed ? "Closed by you"
			: Workplaces.PostFor(person, place) == null ? "No room for more workers" : offer;
	}

	void Choose(Building place)
	{
		if (place == null || !Workplaces.HasSlots(place) || Workplaces.PostFor(person, place) is not { } post)
			return;
		window.Decide(SupplyRisk.OfKeeping(person, post), () => post.TryKeep(person), leave: true);
	}
}
