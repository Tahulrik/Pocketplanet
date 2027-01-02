using Buildings;
using Citizens.Actions;
using Saving;
using UnityEngine;

namespace Citizens
{
	/// <summary>How happy one person is. Every good thing is a buff that lasts until something bad happens.</summary>
	public partial class PersonMood : MonoBehaviour
	{
		const float CheckSeconds = 1f;
		const float StarSeconds = 120f;

		HomeRoom currentRoom;
		float nextChat;
		float starUntil;
		float untilCheck;
		LivingConditions life;

		public bool IsBackFromSpace => Time.time < starUntil;
		internal bool Sick { get; set; }
		internal int KnownShops => life?.KnownShops ?? 0;

		public int Happiness => GameHandler.Instance != null && GameHandler.Instance.Mood is { Fixed: { } level } ? level
			: Sick ? CityScale.Lowest
			: Mathf.Clamp(Sum, CityScale.Lowest, Buffs.HasBeenToSpace ? HappinessRules.SpaceLimit : CityScale.Highest);

		internal Buffs Buffs { get; } = new();
		/// <summary>What bad events cost and nothing has made up for yet.</summary>
		internal int Setbacks { get; private set; }
		/// <summary>Below zero it is what overspending costs.</summary>
		internal int Budget { get; private set; }
		internal HomeTrouble HomeTrouble { get; private set; }
		/// <summary>What the trouble with their home costs, for as long as it lasts.</summary>
		internal int HomeCost => HomeTrouble == HomeTrouble.None ? 0 : HappinessRules.HomeTrouble;
		int Sum => CityScale.Start + Buffs.Total + Budget - HomeCost - Setbacks;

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
			Suffer(life.NoticeTroubles(passed));
			int before = Happiness;
			HomeTrouble = life.NoticeHome();
			life.NoticeShops(Buffs);
			ShowChange(before);
			life.NoticeSatellites(PlanetDistricts.Current?.Orbit.Satellites ?? 0, Buffs);
		}

		/// <summary>Something good happened. A source that is felt already makes up for bad events instead of adding more.</summary>
		internal void Enjoy(BuffKind kind, string source, int strength)
		{
			if (strength <= 0 || CitySaver.IsLoading)
				return;
			int before = Happiness;
			Recover(Buffs.Enjoy(kind, source, strength));
			ShowChange(before);
		}

		/// <summary>Something bad happened, which costs this much once. Good things make up for it in time.</summary>
		internal void Suffer(int amount)
		{
			if (amount <= 0 || CitySaver.IsLoading)
				return;
			int cost = Mathf.Clamp(Sum - CityScale.Lowest, 0, amount);
			Setbacks += cost;
			ShowSymbol(-cost);
		}

		/// <summary>Fainting and the mafia take away everything good. Only overspending, trouble with their home and bad events stay.</summary>
		internal void LoseBuffs()
		{
			int before = Happiness;
			Buffs.Clear();
			Budget = Mathf.Min(Budget, 0);
			life?.LoseShops();
			Recover(CityScale.Lowest - Sum);
			ShowChange(before);
		}

		/// <summary>A bank day. What overspending costs comes back only on budget.</summary>
		internal void FeelBudget(int change) =>
			Budget = Mathf.Clamp(Budget + change, -BankReplay.MoraleLimit, BankReplay.MoraleLimit);

		internal void MoveIntoNewHome()
		{
			int before = Happiness;
			Recover(HappinessRules.NewHome);
			ShowChange(before);
		}

		internal void BuyAt(int kinds)
		{
			int before = Happiness;
			life?.BuyAt(kinds, Buffs);
			ShowChange(before);
		}

		/// <summary>Care that takes back part of what bad events cost.</summary>
		internal void Treat(int amount) => Recover(amount);

		void Recover(int amount) => Setbacks = Mathf.Max(0, Setbacks - Mathf.Max(0, amount));

		void ShowChange(int before) => ShowSymbol(Happiness - before);

		void ShowSymbol(int change) => HappinessSymbol.Show(GetComponent<CitizenBehaviour>(), change);

		public void BeginVisit(HomeRoom room) => currentRoom = room;

		public void EndVisit(bool completed)
		{
			if (completed && currentRoom?.Benefit == RoomBenefit.Happiness)
				Enjoy(BuffKind.Home, currentRoom.Name, currentRoom.Bonus);
			currentRoom = null;
			if (completed)
				WatchTelevision();
		}

		/// <summary>Whoever lost the buff of the satellites gets it back at home.</summary>
		void WatchTelevision()
		{
			int before = Happiness;
			life?.EnjoySatellites(Buffs);
			ShowChange(before);
		}

		internal void EnjoyOuting(string place, int fun) => Enjoy(BuffKind.Outings, place, fun);

		public void EnjoyChat()
		{
			if (Time.time < nextChat)
				return;
			nextChat = Time.time + HappinessRules.SecondsBetweenChats;
			Enjoy(BuffKind.Chats, "", HappinessRules.Chat);
		}

		public void SufferRobbery() => Suffer(HappinessRules.Robbed);

		internal void SeeDestruction()
		{
			if (life != null)
				Suffer(life.SeeDestruction());
		}

		public void ReturnFromSpace(int boost)
		{
			bool hasStar = IsBackFromSpace;
			starUntil = Time.time + StarSeconds;
			Enjoy(BuffKind.SpaceStation, "", boost);
			if (!hasStar)
				TravellerStar.Show(GetComponent<CitizenBehaviour>());
		}
	}
}
