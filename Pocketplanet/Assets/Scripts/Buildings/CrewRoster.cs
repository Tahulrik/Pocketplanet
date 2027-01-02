using System.Collections.Generic;
using System.Linq;
using Citizens;
using UnityEngine;

namespace Buildings
{
	/// <summary>Remembers which resident on duty each crew member stands in for while they are out on a call.</summary>
	internal sealed class CrewRoster
	{
		readonly Building station;
		readonly Dictionary<GameObject, Citizen_Civilian> standIns = new();

		public CrewRoster(Building station) => this.station = station;

		public bool HasFreeWorker => FreeWorker() != null;

		/// <summary>Those on duty who stay out of sight while somebody else goes out as them.</summary>
		public IEnumerable<GameObject> Replaced => standIns.Values.Where(worker => worker != null).Select(worker => worker.gameObject);

		public bool IsOut(Citizen_Civilian worker) => standIns.ContainsValue(worker);

		/// <summary>Whom this crew member stands in for. Null for anybody else.</summary>
		public Citizen_Civilian WorkerFor(GameObject member) => standIns.GetValueOrDefault(member);

		public void SendOut(GameObject member)
		{
			var worker = FreeWorker();
			if (worker == null)
				return;
			standIns[member] = worker;
			var crew = member.GetComponent<CitizenBehaviour>();
			CitizenLooks.Copy(worker, crew);
			member.GetComponent<WorkUniform>().WearSame(worker.GetComponent<WorkUniform>());
			station.PeopleInside.Remove(worker.gameObject);
		}

		public void Settle(List<GameObject> resting)
		{
			foreach (var member in standIns.Keys.Where(member => member == null || resting.Contains(member)).ToArray())
			{
				var worker = standIns[member];
				standIns.Remove(member);
				station.PeopleInside.Remove(member);
				if (worker != null && worker.Job is { AtWork: true } job && job.Place == station
					&& !station.PeopleInside.Contains(worker.gameObject))
					station.PeopleInside.Add(worker.gameObject);
			}
		}

		Citizen_Civilian FreeWorker()
		{
			if (station.Staff == null)
				return null;
			foreach (var post in station.Staff.Posts)
				if (post.Worker is { AtWork: true } worker && !post.IsWorkerLeaving && !IsOut(worker.Person))
					return worker.Person;
			return null;
		}
	}
}
