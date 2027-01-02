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

		readonly struct Seeker
		{
			public readonly Citizen_Civilian Person;
			public readonly float Arc;
			public readonly PrivateCar Car;
			public readonly int LeastWork;

			public Seeker(Citizen_Civilian person)
			{
				Person = person;
				Arc = Reach.ArcOf(person);
				Car = PrivateCar.Of(person);
				LeastWork = person.Wealth.LeastWork;
			}
		}

		readonly List<Building> employers = new();
		readonly List<JobPost> posts = new();
		readonly List<Seeker> seekers = new();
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

		// Closed buildings come before tired workers, or one spare citizen would only ever replace others.
		bool Hire()
		{
			if (!posts.Exists(post => post.IsOpen || post.NeedsRelief))
				return false;
			FindSeekers();
			return TryHire(open: true) || TryHire(open: false);
		}

		void FindSeekers()
		{
			seekers.Clear();
			foreach (var person in WorldObjects.People)
				if (person is Citizen_Civilian { Job: null, KeptAt: null } civilian && IsAvailable(civilian) && Time.time >= civilian.RestedAt)
					seekers.Add(new Seeker(civilian));
		}

		internal static bool IsAvailable(Citizen_Civilian person) => person != null && person.stats != null
			&& person.stats.CurrentStatus == Status.Alive && person.CurrentAction is not (SpaceTrip or Actions.BoardPlane);

		bool TryHire(bool open)
		{
			if (seekers.Count == 0)
				return false;
			JobPost best = null;
			Citizen_Civilian chosen = null;
			float bestScore = 0f;
			foreach (var post in posts)
			{
				if (best != null && post.Priority < best.Priority)
					continue;
				if (!post.Place.Ready || (open ? !post.IsOpen : !post.NeedsRelief))
					continue;
				bool outranks = best != null && post.Priority > best.Priority;
				float arc = Reach.ArcOf(post.Place);
				float appeal = JobRules.AppealOf(post.Place);
				int level = WorkLevel.Of(post.Place);
				foreach (var seeker in seekers)
				{
					if (level < seeker.LeastWork)
						continue;
					float score = Score(appeal, seeker.Arc, arc, seeker.Car);
					if (score <= (outranks ? 0f : bestScore))
						continue;
					outranks = false;
					best = post;
					chosen = seeker.Person;
					bestScore = score;
				}
			}
			best?.Hire(chosen);
			return best != null;
		}

		/// <summary>How much somebody would like to work there. Zero when no way leads there.</summary>
		internal static float ScoreOf(Citizen_Civilian person, Building place) =>
			Score(JobRules.AppealOf(place), Reach.ArcOf(person), Reach.ArcOf(place), PrivateCar.Of(person));

		internal static float Score(float appeal, float from, float to, PrivateCar car)
		{
			float distance = Reach.Land.Walk(from, to);
			if (float.IsPositiveInfinity(distance) && car != null)
				distance = car.Distance(from, to);
			if (float.IsPositiveInfinity(distance))
			{
				if (Reach.Transit is not { } transit || !transit.Connects(from, to))
					return 0f;
				distance = JobRules.OverseasDistance;
			}
			return JobRules.Score(appeal, distance);
		}

		void BeginExtraShift(JobPost post)
		{
			var worker = post.Worker;
			if (!worker.AtWork || worker.IsCrewInSpace || !post.Place.CanRelease(worker.Person))
				return;
			if (!post.Place.IsVital && post.Rule != SlotRule.First && !post.IsKept(worker) && FindBetterPost(post, worker.Person) is { } better)
			{
				post.Dismiss(worker);
				better.Hire(worker.Person);
			}
			else if (worker.Person.HomeBuilding == null || worker.Person.Needs.CanEat(worker.Person))
				worker.StepOut();
		}

		JobPost FindBetterPost(JobPost current, Citizen_Civilian person)
		{
			var car = PrivateCar.Of(person);
			int least = person.Wealth.LeastWork;
			JobPost best = null;
			float from = Reach.ArcOf(current.Place);
			float bestScore = JobRules.AppealOf(current.Place) * JobRules.SwitchMargin;
			foreach (var post in posts)
			{
				if (!post.IsOpen || !post.Place.Ready || post.Priority < current.Priority || WorkLevel.Of(post.Place) < least)
					continue;
				float score = Score(JobRules.AppealOf(post.Place), from, Reach.ArcOf(post.Place), car);
				if (score <= bestScore)
					continue;
				best = post;
				bestScore = score;
			}
			return best;
		}
	}
}
