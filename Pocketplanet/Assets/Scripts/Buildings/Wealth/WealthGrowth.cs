using UnityEngine;

namespace Buildings
{
	internal sealed class WealthGrowth : MonoBehaviour
	{
		const float Interval = 1;
		readonly Neighbourhood city = new();
		BankEventHandler bank;
		float elapsed;
		float? fixedPoints;

		internal float? Fixed
		{
			get => fixedPoints;
			set
			{
				fixedPoints = value;
				Advance(0);
			}
		}

		/// <summary>The average of all working buildings, on the CityScale. Nothing while there are none.</summary>
		internal float? Average { get; private set; }

		internal System.Collections.Generic.IReadOnlyList<Building> Buildings => city.Buildings;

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
			if (fixedPoints is { } points)
			{
				foreach (var building in city.Buildings)
					building.Wealth.Pretend(points);
				Average = Survey();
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
					Settle(building, seconds);
				else if (growing && wealth.CanRise && Neighbourhood.IsActive(building) &&
					city.OutlookFor(building).Meets(WealthRules.NeedsAfter(wealth.Level)))
					wealth.Grow(seconds);
			}
			Average = Survey();
		}

		static void Settle(Building building, float seconds)
		{
			bool isFalling = building.Wealth.IsFalling;
			building.Wealth.Settle(seconds);
			if (isFalling && building is Building_Normal_Residence home)
				home.Rooms.DropTo(building.Wealth.Level);
		}

		float? Survey()
		{
			float total = 0;
			int count = 0;
			foreach (var building in city.Buildings)
			{
				if (!building.Ready)
					continue;
				total += building.Wealth.Value;
				count++;
			}
			return count > 0 ? total / count : null;
		}

		public static string Describe(Building building)
		{
			var wealth = building.Wealth;
			return $"{wealth.Level} {CityScale.Signed(wealth.Value)} · {Progress(building, wealth)}";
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
			if (outlook.Happiness is not { } happiness)
				return "No residents";
			return outlook.Meets(needs) ? "Growing" : $"Happiness {CityScale.Signed(Mathf.Floor(happiness))}, needs {CityScale.Signed(needs.Happiness)}";
		}
	}
}
