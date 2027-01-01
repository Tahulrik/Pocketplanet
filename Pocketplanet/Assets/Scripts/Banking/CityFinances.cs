using System.Collections.Generic;
using Buildings;
using Citizens;

internal sealed class CityFinances
{
	const int HistoryLength = 61;
	readonly List<Building_Normal_Service> services = new();
	readonly List<decimal> wealth = new(HistoryLength);
	readonly int[] people = new int[LevelRules.Highest + 1];

	/// <summary>The wealth of the city, second by second.</summary>
	public IReadOnlyList<decimal> Wealth => wealth;
	internal IReadOnlyList<Building_Normal_Service> Services => services;
	public int PeopleAt(int wealthLevel) => people[wealthLevel];
	public int Population { get; private set; }
	public float LastSample { get; private set; } = -1;

	public void Register(Building_Normal_Service service) => services.Add(service);

	public void Sample(float now, float cityWealth)
	{
		if (now < LastSample + 1)
			return;
		LastSample = now;
		System.Array.Clear(people, 0, people.Length);
		Population = 0;
		foreach (var person in WorldObjects.People)
		{
			// Crews in uniform stand in for residents, and guests and criminals don't live here.
			if (person is not Citizen_Civilian resident || resident == null || resident.stats == null || resident.stats.CurrentStatus == Status.Dead)
				continue;
			Population++;
			people[resident.Wealth.Level]++;
		}

		services.RemoveAll(service => service == null);
		if (wealth.Count == HistoryLength)
			wealth.RemoveAt(0);
		wealth.Add((decimal)cityWealth);
	}
}
