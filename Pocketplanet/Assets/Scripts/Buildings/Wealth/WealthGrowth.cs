using UnityEngine;

namespace Buildings
{
	internal sealed class WealthGrowth : MonoBehaviour
	{
		const float Interval = 1;
		readonly Neighbourhood city = new();
		BankEventHandler bank;
		float elapsed;
		WealthLevel? fixedLevel;

		internal WealthLevel? Fixed
		{
			get => fixedLevel;
			set
			{
				fixedLevel = value;
				Advance(0);
			}
		}

		static bool IsOverBudget(BankEventHandler bank) => bank != null && bank.Current is { Remaining: < 0 };

		void Start() => bank = FindAnyObjectByType<BankEventHandler>();

		void Update()
		{
			elapsed += Time.deltaTime;
			if (elapsed < Interval)
				return;
			Advance(elapsed);
			elapsed = 0;
		}

		void Advance(float seconds)
		{
			city.Refresh();
			if (fixedLevel is { } level)
			{
				foreach (var building in city.Buildings)
					building.Wealth.Pretend(level);
				return;
			}
			bool growing = !IsOverBudget(bank);
			foreach (var building in city.Buildings)
			{
				building.Wealth.StopPretending();
				if (!building.Ready)
					continue;
				var wealth = building.Wealth;
				if (wealth.IsSettling)
					wealth.Settle(seconds);
				else if (growing && wealth.CanRise && Neighbourhood.IsActive(building) &&
					city.OutlookFor(building).Meets(WealthRules.NeedsAfter(wealth.Level)))
					wealth.Grow(seconds);
			}
		}

		public static string Describe(Building building)
		{
			var wealth = building.Wealth;
			return $"{wealth.Level} · {Progress(building, wealth)}";
		}

		static string Progress(Building building, BuildingWealth wealth)
		{
			if (wealth.IsSettling)
				return "Changing";
			if (!wealth.CanRise)
				return "Top level";
			if (IsOverBudget(FindAnyObjectByType<BankEventHandler>()))
				return "Over budget";
			if (!Neighbourhood.IsActive(building))
				return "Paused";
			var city = new Neighbourhood();
			city.Refresh();
			var outlook = city.OutlookFor(building);
			var needs = WealthRules.NeedsAfter(wealth.Level);
			if (outlook.Supporters < needs.Supporters)
				return $"{(building is Building_Normal_Residence ? "Services" : "Homes")} {outlook.Supporters}/{needs.Supporters}";
			return outlook.Meets(needs) ? "Growing" : $"Happiness {Mathf.FloorToInt(outlook.Happiness ?? 0)}/{needs.Happiness}";
		}
	}
}
