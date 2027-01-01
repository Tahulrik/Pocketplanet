using Buildings;
using Citizens.Actions;
using UnityEngine;

namespace Citizens
{
	public partial class PersonMood : MonoBehaviour
	{
		HomeRoom currentRoom;
		public int Comfort => currentRoom?.Benefit == RoomBenefit.Comfort ? currentRoom.Bonus : 0;
		int happiness = CityScale.Start;
		// Without this limit, many evenings at home would make up for any budget.
		const int HappiestFromVisits = 60;
		const int ChatBonus = 3;
		const int RobberyPenalty = 10;
		readonly FadingMood holiday = new();
		readonly FadingMood chat = new();
		readonly FadingMood robbery = new();
		readonly FadingMood overtime = new();
		const float SpaceSeconds = 120f;
		int spaceBoost;
		float spaceUntil;
		Citizen_Civilian civilian;

		void Start() => civilian = GetComponent<Citizen_Civilian>();

		public int Happiness
		{
			get
			{
				var game = GameHandler.Instance;
				var city = game != null ? game.Mood : null;
				if (city != null && city.Fixed is { } level)
					return level;
				var home = civilian != null ? civilian.HomeBuilding : null;
				var position = home != null ? home.transform.position : transform.position;
				int morale = city != null ? city.BudgetMorale : 0;
				int penalty = game?.AbandonedLots.Unhappiness(position) ?? 0;
				if (civilian != null && civilian.Needs.Hungry)
					penalty += 15;
				if (civilian != null && civilian.CurrentAction is SeekShelter visit)
					penalty += visit.Stress;
				if (home != null)
					penalty += CityGuests.Soften(NeighbourNuisance.At(home));
				penalty += DamagePenalty(home) + robbery.BonusAt(Time.time)
					+ (civilian != null ? civilian.Job?.Penalty ?? 0 : 0) + overtime.BonusAt(Time.time);
				int shops = civilian != null && Reach.Land != null ? DailyPlaces.Of(civilian).ShopBonus : 0;
				return Mathf.Clamp(happiness + shops + CityGuests.HappinessNow + holiday.BonusAt(Time.time) + chat.BonusAt(Time.time) + morale + (PlanetDistricts.Current?.Orbit.Bonus ?? 0) - penalty, CityScale.Lowest, CityScale.Highest)
					+ (IsBackFromSpace ? spaceBoost : 0);
			}
		}

		int DamagePenalty(Building home)
		{
			int atHome = home != null ? BuildingDamage.Unhappiness(home) : 0;
			return Mathf.Max(atHome, civilian != null && civilian.inBuilding && civilian.CurrentAction is BuildingVisit visit &&
				visit.CurrentActionTarget != null && visit.CurrentActionTarget.TryGetComponent<Building>(out var place)
				? BuildingDamage.Unhappiness(place) : 0);
		}

		public void BeginVisit(HomeRoom room) => currentRoom = room;

		public void EndVisit(bool completed)
		{
			if (completed && currentRoom?.Benefit == RoomBenefit.Happiness)
				happiness = Mathf.Min(HappiestFromVisits, happiness + currentRoom.Bonus);
			currentRoom = null;
		}

		public void EnjoyHoliday(int bonus) => holiday.Begin(bonus, Time.time);

		public bool IsBackFromSpace => Time.time < spaceUntil;

		// The only thing that lifts someone past 100. A new trip starts the time again and never adds up.
		public void ReturnFromSpace(int boost)
		{
			bool hasStar = IsBackFromSpace;
			React(() =>
			{
				spaceBoost = boost;
				spaceUntil = Time.time + SpaceSeconds;
			});
			if (!hasStar)
				TravellerStar.Show(GetComponent<CitizenBehaviour>());
		}

		/// <summary>A chat soon after another one renews the good mood instead of adding to it, and still shows.</summary>
		public void EnjoyChat()
		{
			chat.Begin(ChatBonus, Time.time);
			HappinessSymbol.Show(GetComponent<CitizenBehaviour>(), ChatBonus);
		}

		public void SufferRobbery() => React(() => robbery.Begin(RobberyPenalty, Time.time));

		public void SufferOvertime(int penalty) => React(() => overtime.Begin(penalty, Time.time));

		/// <summary>Lets something happen to this person and shows over their head whether it made them happier or sadder.</summary>
		public void React(System.Action experience)
		{
			int before = Happiness;
			experience();
			HappinessSymbol.Show(GetComponent<CitizenBehaviour>(), Happiness - before);
		}
	}
}

