using System.Collections.Generic;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens.Jobs
{
	/// <summary>Finds workers for every employer, and changes shifts.</summary>
	internal sealed class LabourMarket : MonoBehaviour
	{
		const float Interval = .5f;

		readonly List<Building> employers = new();
		readonly List<JobPost> posts = new();
		readonly List<Citizen_Civilian> seekers = new();
		float elapsed;

		/// <summary>Off means every building runs without employees.</summary>
		internal static bool StaffNeeded { get; set; } = true;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		static void Reset() => StaffNeeded = true;

		void Update()
		{
			if (Saving.CitySaver.IsLoading)
				return;
			elapsed += Time.deltaTime;
			if (elapsed < Interval)
				return;
			Advance(elapsed);
			elapsed = 0f;
		}

		void Advance(float seconds)
		{
			if (Reach.Land == null || GameHandler.Instance == null)
				return;
			FindPosts();
			foreach (var post in posts)
			{
				DropLost(post, seconds);
				post.Work(seconds);
				post.HandOver();
				post.ClearOut();
			}
			KeptWorkers.Arrange(posts);
			VitalPosts.Fill(posts);
			if (!Hire())
				PriorityPosts.Fill(posts);
			foreach (var post in posts)
				if (post.TryBeginExtraShift())
					BeginExtraShift(post);
			foreach (var place in employers)
				VacancySign.Show(place, StaffNeeded && place.Ready && !place.Staff.AnyoneAtWork);
		}

		void FindPosts()
		{
			foreach (var place in employers)
				if (place == null)
					place.Staff.Resize(0);
				else if (place.IsAbandoned || place.Posts == 0)
				{
					place.Staff.Resize(0);
					VacancySign.Show(place, false);
				}
			employers.Clear();
			posts.Clear();
			foreach (var place in Workplaces.All())
				Employ(place);
		}

		void Employ(Building place)
		{
			place.Staff ??= new Staff(place);
			place.Staff.Resize(StaffNeeded ? place.Posts : 0);
			employers.Add(place);
			posts.AddRange(place.Staff.Posts);
		}

		static void DropLost(JobPost post, float seconds)
		{
			if (post.Relief is { } relief && (IsLost(relief, seconds) || relief.Person.stats.CurrentStatus == Status.Incapacitated))
				post.Dismiss(relief);
			if (post.Worker is { } worker && IsLost(worker, seconds))
				post.Dismiss(worker);
		}

		static bool IsLost(Job job, float seconds)
		{
			if (job.Person == null)
				return true;
			job.NoteReach(job.AtWork || Reach.Connected(job.Person, job.Place), seconds);
			if (job.IsCutOff)
				job.Person.LastWorkplace = null;
			return job.IsCutOff;
		}

		// Whoever's job level is too low for their home gets work that is high enough, if there is any. Otherwise they take what is left.
		// Closed buildings come before tired workers, or one spare citizen would only ever replace others.
		bool Hire()
		{
			if (!posts.Exists(post => post.IsOpen || post.NeedsRelief))
				return false;
			FindSeekers();
			bool emergenciesFirst = !posts.Exists(IsFirstElsewhere);
			return emergenciesFirst && TryHire(open: true, WouldSuitEmergencies)
				|| TryHire(open: true, WouldSuitHome) || TryHire(open: false, WouldSuitHome)
				|| emergenciesFirst && TryHire(open: true, CanServeEmergencies)
				|| TryHire(open: true, CanTake) || TryHire(open: false, CanTake);
		}

		// What the player wants filled first comes before the emergency stations.
		bool IsFirstElsewhere(JobPost post) => post.Rule == SlotRule.First && !post.IsForEmergencies && post.IsOpen && post.Place.Ready
			&& seekers.Exists(person => CanTake(person, post));

		void FindSeekers()
		{
			seekers.Clear();
			foreach (var person in WorldObjects.People)
				if (person is Citizen_Civilian { Job: null, KeptAt: null } civilian && IsAvailable(civilian) && Time.time >= civilian.RestedAt)
					seekers.Add(civilian);
		}

		internal static bool IsAvailable(Citizen_Civilian person) => person != null && person.stats != null
			&& person.Sickness == null && person.Errand is not HeroDuty
			&& person.stats.CurrentStatus == Status.Alive && person.CurrentAction is not (SpaceTrip or Actions.BoardPlane);

		bool TryHire(bool open, System.Func<Citizen_Civilian, JobPost, bool> suits)
		{
			if (seekers.Count == 0)
				return false;
			JobPost best = null;
			Citizen_Civilian chosen = null;
			foreach (var post in posts)
			{
				if (!post.Place.Ready || (open ? !post.IsOpen : !post.NeedsRelief) || best != null && !ComesBefore(post, best))
					continue;
				if (seekers.Find(person => suits(person, post)) is not { } seeker)
					continue;
				best = post;
				chosen = seeker;
			}
			best?.Hire(chosen);
			return best != null;
		}

		// The last worker of a place only leaves it for one that has nobody, unless the player wants that post filled first.
		static bool WouldCloseForExtraHand(JobPost left, JobPost taken) => taken.Priority <= left.Priority
			&& left.Place.Staff.Hired == 1 && taken.Place.Staff.AnyoneHired;

		static bool ComesBefore(JobPost post, JobPost other) => post.Priority != other.Priority ? post.Priority > other.Priority
			: post.IsForEmergencies != other.IsForEmergencies ? post.IsForEmergencies
			: post.SuppliesShops != other.SuppliesShops ? post.SuppliesShops
			: WorkLevel.Of(post.Place) > WorkLevel.Of(other.Place);

		static bool CanServeEmergencies(Citizen_Civilian person, JobPost post) =>
			post.IsForEmergencies && post.Priority >= 0 && CanTake(person, post);

		static bool WouldSuitEmergencies(Citizen_Civilian person, JobPost post) =>
			CanServeEmergencies(person, post) && person.Wealth.SuitsHome(post.Place);

		static bool CanTake(Citizen_Civilian person, JobPost post) =>
			person.Wealth.Accepts(post.Place) && !IsLeftToPlayer(person, post) && Reach.Connected(person, post.Place);

		// Moving somebody from their job to an emergency station, even between two shifts.
		static bool IsLeftToPlayer(Citizen_Civilian person, JobPost post) =>
			post.IsForEmergencies && post.Rule != SlotRule.First && person.Wealth.HasJobElsewhere(post.Place);

		static bool WouldSuitHome(Citizen_Civilian person, JobPost post) =>
			person.Wealth.IsBelowHome && person.Wealth.SuitsHome(post.Place) && CanTake(person, post);

		void BeginExtraShift(JobPost post)
		{
			var worker = post.Worker;
			if (!worker.AtWork || worker.IsCrewInSpace || !post.Place.CanRelease(worker.Person))
				return;
			if (MayLeave(post, worker) && FindBetterPost(post, worker.Person) is { } better)
			{
				post.Dismiss(worker);
				better.Hire(worker.Person);
			}
			else if (worker.Person.Needs.CanEat(worker.Person))
				worker.StepOut();
		}

		// An emergency station only loses somebody whose home needs better work. A factory loses nobody, as its shops would close.
		static bool MayLeave(JobPost post, Job worker) => !post.Place.IsVital && !post.SuppliesShops && post.Rule != SlotRule.First && !post.IsKept(worker)
			&& (!post.IsForEmergencies || worker.Person.Wealth.IsBelowHome);

		JobPost FindBetterPost(JobPost current, Citizen_Civilian person)
		{
			JobPost best = null;
			int bestLevel = WorkLevel.Of(current.Place);
			foreach (var post in posts)
			{
				int level = WorkLevel.Of(post.Place);
				if (level <= bestLevel || !post.IsOpen || !post.Place.Ready || post.Priority < current.Priority || !CanTake(person, post)
					|| WouldCloseForExtraHand(current, post))
					continue;
				best = post;
				bestLevel = level;
			}
			return best;
		}
	}
}
