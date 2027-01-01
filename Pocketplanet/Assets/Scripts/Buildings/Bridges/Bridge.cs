using System.Collections.Generic;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Joins two shores for vehicles, and with a walkway for people on foot too.</summary>
	public sealed partial class Bridge : Building, ILandmark, IStandsAcrossLayers, IPlacementPreview, IShapedTarget
	{
		// Vehicles are drawn in front of the bridge and ships behind it, all in the same order.
		internal const float Depth = .05f;

		ArcRange sea;
		Crossing road;
		Crossing footpath;
		UpgradeWork work;
		BridgeKind? kind;
		BridgeKind? previewed;
		DamageStage shown;

		public override bool IsOperational => Ready && !IsBroken;
		internal override IWorkInProgress Work => work != null ? work : base.Work;
		internal override int UpgradeSteps => base.UpgradeSteps + (HasWalkway ? 1 : 0);
		protected override bool CanBurn => false;

		internal bool HasWalkway { get; private set; }
		internal BridgeKind Kind
		{
			get => kind ??= BridgeKinds.TakeUpcoming();
			set => kind = value;
		}
		internal float Span => sea.Length;
		/// <summary>From shore to shore.</summary>
		internal ArcRange Sea => sea;
		internal bool IsUpgrading => work != null;
		/// <summary>What is being built on it right now, already paid for.</summary>
		internal BridgeUpgrade? PendingUpgrade { get; private set; }
		internal string WorkReport => PendingUpgrade is { } pending ? $"{pending.Name} {Mathf.FloorToInt(work.Progress * 100f)}%" : "";
		internal bool CanUpgrade => Ready && !IsUnderWork && !IsBroken;
		BridgeCurve Curve => BridgeCurve.Across(sea);

		protected override void Start()
		{
			base.Start();
			transform.position += Vector3.forward * (Depth - transform.position.z);
			CrossSea();
		}

		void CrossSea()
		{
			if (SeaAt(PlanetHost.Active.Planet.Frame.ToCoord(transform.position).Arc) is not { } found)
				return;
			sea = found;
			road = new Crossing(sea);
			footpath = new Crossing(sea);
			GetComponentInChildren<PolygonCollider2D>().points = Curve.Outline(BridgeDesign.DeckBottom, BridgeDesign.DeckTop);
			Repaint();
		}

		void OnEnable() => OnDestroyed += CollapseWith;

		void OnDisable()
		{
			OnDestroyed -= CollapseWith;
			Close();
		}

		protected override void Update()
		{
			base.Update();
			if (road == null || !Ready)
				return;
			if (IsBroken)
				StayBroken();
			else
			{
				road.Set(Reach.Roads, true);
				footpath.Set(Reach.Land, HasWalkway);
			}
			if (shown != BuildingDamage.StageOf(this))
				Repaint();
		}

		public Sprite PictureAt(PlacementResult placement) =>
			placement.Reason != PlacementReason.NoSea && SeaAt(placement.Range.Center) is { } crossed
				? BridgeArt.Of(BridgeCurve.Across(crossed), BridgeKinds.Upcoming, false) : null;

		static ArcRange? SeaAt(float arc) => Seas.Near(PlanetHost.Active.Planet.Surface.Profile, arc);

		public bool Covers(Vector2 worldPoint, float margin) =>
			BridgeDesign.Covers(Curve, Kind, HasWalkway, transform.InverseTransformPoint(worldPoint), margin);

		internal override IWorkCover RaiseCover(ScaffoldPurpose purpose) =>
			BridgeCover.Raise(Facade, Curve, false);

		/// <summary>Shows another look for as long as the player considers it, or the own one again.</summary>
		internal void Preview(BridgeKind? look)
		{
			previewed = look;
			Repaint();
		}

		internal bool TryUpgrade(BridgeUpgrade upgrade, GameHandler payer)
		{
			if (!CanUpgrade || Has(upgrade) || payer == null || payer.gamePoints < upgrade.Cost)
				return false;
			payer.SpendGamePoint(upgrade.Cost);
			Begin(upgrade);
			return true;
		}

		void Begin(BridgeUpgrade upgrade)
		{
			PendingUpgrade = upgrade;
			work = UpgradeWork.Begin(this, upgrade.Seconds, EndUpgrade);
			RefreshActions();
			RefreshCondition();
		}

		internal bool Has(BridgeUpgrade upgrade) => upgrade.Look is { } look ? look == Kind : HasWalkway;

		internal void Apply(BridgeUpgrade upgrade)
		{
			if (upgrade.Look is { } look)
				Kind = look;
			else
				HasWalkway = true;
		}

		void EndUpgrade(bool completed)
		{
			var upgrade = PendingUpgrade;
			work = null;
			PendingUpgrade = null;
			if (!completed || upgrade is not { } finished)
				return;
			Apply(finished);
			Repaint();
			AudioManager.Active?.At(Cue.Build, transform.position, .42f);
			RefreshActions();
			RefreshCondition();
		}

		void Repaint()
		{
			shown = BuildingDamage.StageOf(this);
			Facade.sprite = BridgeArt.Of(Curve, previewed ?? Kind, HasWalkway, shown);
			BridgeSurface.Apply(Facade, sea, HasWalkway, fall);
		}

		internal override Sprite LookAt(PlacementResult plot) =>
			SeaAt(plot.Range.Center) is { } crossed ? BridgeArt.Of(BridgeCurve.Across(crossed), Kind, HasWalkway) : base.LookAt(plot);

		internal override IWorkCover RaiseCoverOn(SpriteRenderer picture, PlacementResult plot) =>
			SeaAt(plot.Range.Center) is { } crossed ? BridgeCover.Raise(picture, BridgeCurve.Across(crossed), false) : base.RaiseCoverOn(picture, plot);

		protected override void OnRelocated()
		{
			Clear(false);
			CrossSea();
		}

		void CollapseWith(GameObject destroyed)
		{
			if (destroyed == gameObject)
				Clear(true);
		}

		void Clear(bool byFalling)
		{
			bool peopleCross = footpath is { IsOpen: true };
			Close();
			if (peopleCross)
				BringAshore(byFalling);
		}

		void Close()
		{
			road?.Set(null, false);
			footpath?.Set(null, false);
		}

		// Nobody ends up in the sea. They land on the nearest shore, and need a moment after a fall.
		void BringAshore(bool byFalling)
		{
			foreach (var person in new List<CitizenBehaviour>(WorldObjects.People))
			{
				if (person == null || person.inBuilding || person.Travel.Riding || person.TryGetComponent<AirborneAgent>(out _)
					|| !sea.Contains(Reach.ArcOf(person)))
					continue;
				Vector3 shore = Reach.Frame.ToWorld(new PlanetCoord(Reach.Land.Shore(Reach.ArcOf(person)), 0f));
				shore.z = person.transform.position.z;
				person.transform.position = shore;
				if (byFalling && person.CurrentAction is not StunAction)
					person.CurrentAction = new StunAction(person, person.gameObject, Random.Range(5f, 10f), transform.position, person.CurrentAction);
			}
		}
	}
}
