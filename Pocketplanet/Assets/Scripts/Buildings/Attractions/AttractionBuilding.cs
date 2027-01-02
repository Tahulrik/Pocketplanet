using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using Saving;
using UnityEngine;

namespace Buildings
{
	/// <summary>A place that special guests come for. Each one they see keeps them in the city longer.</summary>
	public class AttractionBuilding : Building, ILandmark, IComesByItself, IBusiness
	{
		const int MostVisitors = 12;
		const int PlainFun = 4;

		static readonly List<AttractionBuilding> active = new();
		internal static IReadOnlyList<AttractionBuilding> Active => active;

		[SerializeField] string title;
		float attendedUntil;

		internal string Title => title;
		internal string Key => BuildingCatalog.NameOf(gameObject);
		/// <summary>How much longer a guest stays for it, compared with a plain one.</summary>
		internal virtual float Appeal => 1f;

		/// <summary>How much happier residents are for a while after a visit.</summary>
		internal int Fun => Mathf.RoundToInt(PlainFun * Appeal);
		/// <summary>Whether anybody can still come.</summary>
		internal virtual bool IsOpen => true;
		internal bool HasRoom => PeopleInside.Count < MostVisitors;

		/// <summary>The room that the next visitor goes to.</summary>
		internal virtual InteriorRoom RoomForVisitor => InteriorRooms[Random.Range(0, InteriorRooms.Count)];
		internal bool TakesVisitors => IsOpen && IsOperational && !IsOnFire && IsAttended;
		/// <summary>Whether somebody works here, or has only just left for a meal.</summary>
		internal bool IsAttended => IsStaffed || Time.time < attendedUntil;
		internal override int Posts => IsOpen ? 1 : 0;
		internal override bool AdmitsStaff => IsOpen && IsOperational;

		public virtual bool TryLoseLevel() => false;

		protected override void Start()
		{
			base.Start();
			gameObject.AddComponent<AttractionCrowd>();
		}

		protected override void Update()
		{
			base.Update();
			if (IsStaffed)
				attendedUntil = Time.time + ShopAppeal.UnattendedSeconds;
		}

		/// <summary>Any attraction that this person can go to now, or null.</summary>
		internal static AttractionBuilding Pick(CitizenBehaviour person)
		{
			AttractionBuilding picked = null;
			int count = 0;
			foreach (var attraction in active)
				if (attraction.TakesVisitors && attraction.HasRoom && Reach.CanReach(person, attraction)
					&& Random.Range(0, ++count) == 0)
					picked = attraction;
			return picked;
		}

		void OnEnable() => active.Add(this);
		void OnDisable() => active.Remove(this);
	}
}
