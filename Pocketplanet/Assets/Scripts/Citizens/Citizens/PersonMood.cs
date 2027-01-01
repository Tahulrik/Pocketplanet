using Buildings;
using Citizens.Actions;
using Saving;
using UnityEngine;

namespace Citizens
{
	/// <summary>How happy one person is. What happens to them changes it once, and it stays like that until something else happens.</summary>
	public partial class PersonMood : MonoBehaviour
	{
		const float CheckSeconds = 1f;
		const float StarSeconds = 120f;

		HomeRoom currentRoom;
		int happiness = CityScale.Start;
		/// <summary>How much of their happiness came from the budget.</summary>
		int fromBudget;
		float nextChat;
		float starUntil;
		bool hasBeenToSpace;
		float untilCheck;
		LivingConditions life;

		public int Comfort => currentRoom?.Benefit == RoomBenefit.Comfort ? currentRoom.Bonus : 0;
		public bool IsBackFromSpace => Time.time < starUntil;
		internal int KnownShops => life?.KnownShops ?? 0;

		public int Happiness => GameHandler.Instance != null && GameHandler.Instance.Mood is { Fixed: { } level } ? level : happiness;

		void Awake() => untilCheck = Random.value * CheckSeconds;

		void Start() => MeetLife();

		void MeetLife()
		{
			if (life == null && TryGetComponent<Citizen_Civilian>(out var resident))
				life = new LivingConditions(resident);
		}

		void Update()
		{
			untilCheck -= Time.deltaTime;
			if (untilCheck > 0f || life == null || Reach.Land == null || GameHandler.Instance == null || CitySaver.IsLoading)
				return;
			float passed = CheckSeconds - untilCheck;
			untilCheck = CheckSeconds;
			Feel(-life.NoticeTroubles(passed));
			Feel(life.NoticeShops());
		}

		/// <summary>
		/// Something happened that changes how happy this person is, for good. A gain lifts nobody above its limit.
		/// Use the everyday limit for whatever can happen again and again.
		/// </summary>
		internal void Feel(int change, int limit = CityScale.Highest, bool shows = true)
		{
			if (change == 0 || CitySaver.IsLoading)
				return;
			int before = happiness;
			happiness = change > 0
				? Mathf.Max(happiness, Mathf.Min(happiness + change, limit))
				: Mathf.Max(happiness + change, CityScale.Lowest);
			if (shows)
				HappinessSymbol.Show(GetComponent<CitizenBehaviour>(), happiness - before);
		}

		/// <summary>The budget lifts or lowers nobody by more than its limit, however long they have lived here.</summary>
		internal void FeelBudget(int change)
		{
			int before = fromBudget;
			fromBudget = Mathf.Clamp(fromBudget + change, -BankReplay.MoraleLimit, BankReplay.MoraleLimit);
			Feel(fromBudget - before, shows: false);
		}

		public void BeginVisit(HomeRoom room) => currentRoom = room;

		public void EndVisit(bool completed)
		{
			if (completed && currentRoom?.Benefit == RoomBenefit.Happiness)
				Feel(currentRoom.Bonus, HappinessRules.EverydayLimit);
			currentRoom = null;
		}

		public void EnjoyHoliday(int bonus) => Feel(bonus, HappinessRules.EverydayLimit);

		public void EnjoyChat()
		{
			if (Time.time < nextChat)
				return;
			nextChat = Time.time + HappinessRules.SecondsBetweenChats;
			Feel(HappinessRules.Chat, HappinessRules.EverydayLimit);
		}

		public void SufferRobbery() => Feel(HappinessRules.Robbed);

		internal void SeeDestruction()
		{
			if (life != null)
				Feel(-life.SeeDestruction());
		}

		/// <summary>The first trip is something for life. Later ones are a pleasure like any other.</summary>
		public void ReturnFromSpace(int boost)
		{
			bool hasStar = IsBackFromSpace;
			starUntil = Time.time + StarSeconds;
			Feel(boost, hasBeenToSpace ? HappinessRules.EverydayLimit : HappinessRules.SpaceLimit);
			hasBeenToSpace = true;
			if (!hasStar)
				TravellerStar.Show(GetComponent<CitizenBehaviour>());
		}
	}
}
