using System.Collections.Generic;
using Buildings;
using Citizens;

internal sealed class CityFinances
{
	const int HistoryLength = 61;
	readonly List<Building_Normal_Service> services = new();
	readonly List<decimal> balances = new(HistoryLength);

	public IReadOnlyList<decimal> Balances => balances;
	internal IReadOnlyList<Building_Normal_Service> Services => services;
	public decimal Wallets { get; private set; }
	public decimal Businesses { get; private set; }
	public decimal Banks { get; private set; }
	public int Population { get; private set; }
	public float LastSample { get; private set; } = -1;

	public void Register(Building_Normal_Service service) => services.Add(service);

	public void Sample(float now)
	{
		if (now < LastSample + 1)
			return;
		LastSample = now;
		Wallets = Businesses = Banks = 0;
		Population = 0;
		foreach (var person in WorldObjects.People)
		{
			if (person == null || person is Citizen_Guest || person.stats == null || person.stats.CurrentStatus == Status.Dead)
				continue;
			Population++;
			Wallets += (decimal)person.stats.MoneyAmount;
		}

		for (int i = services.Count - 1; i >= 0; --i)
		{
			var service = services[i];
			if (service == null)
			{
				services.RemoveAt(i);
				continue;
			}
			if (!service.IsEstablished)
				continue;
			if (service is Building_Normal_Service_Bank)
				Banks += (decimal)service.moneyAmount;
			else
				Businesses += (decimal)service.moneyAmount;
		}

		if (balances.Count == HistoryLength)
			balances.RemoveAt(0);
		balances.Add(Wallets + Businesses + Banks);
	}
}
