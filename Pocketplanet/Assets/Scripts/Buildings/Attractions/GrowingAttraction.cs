using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>An attraction that keeps guests longer and makes residents happier at each of its three levels.</summary>
	public abstract partial class GrowingAttraction : AttractionBuilding, IGrows
	{
		static readonly float[] AppealPerLevel = { 1f, 1.5f, 2f };

		BuildingGrowth growth;
		internal BuildingGrowth Growth => growth ??= new BuildingGrowth(this);
		BuildingGrowth IGrows.Growth => Growth;
		internal override float Appeal => LevelRules.At(AppealPerLevel, Growth.Level);
		internal override IWorkInProgress Work => Growth.Work ?? base.Work;
		internal override IWorkCover RaiseCover(ScaffoldPurpose purpose) =>
			purpose == ScaffoldPurpose.Upgrade ? Growth.RaiseScaffold() : base.RaiseCover(purpose);

		internal virtual string Benefit => WhatComesNext
			+ $"\nGuests stay {Citizens.Citizen_Guest.SecondsPerVisit * LevelRules.At(AppealPerLevel, Growth.Level + 1):0} s longer for it";
		string IGrows.NextBenefit => Benefit;
		float IGrows.RoomFrontHeight => Facade.sprite.rect.height;
		Sprite IGrows.FrontAt(int level) => FrontAt(level);
		internal virtual Sprite FrontAt(int level) => StationFront.Raised(Key, level);
		ArcRange? IGrows.NextReach(float arc) => null;

		private protected abstract string WhatComesNext { get; }

		void IGrows.Grow()
		{
			Growth.Raise();
			Expanded();
			ShowParts();
		}

		public override bool TryLoseLevel()
		{
			if (!Growth.TryLower())
				return false;
			Reduced();
			ShowParts();
			return true;
		}

		protected override void Start()
		{
			base.Start();
			ShowParts();
		}

		internal virtual void Expanded() { }
		internal virtual void Reduced() { }

		internal virtual void ShowParts()
		{
			foreach (var part in GetComponentsInChildren<LevelPart>(true))
				part.gameObject.SetActive(part.Level == Growth.Level);
		}
	}
}
