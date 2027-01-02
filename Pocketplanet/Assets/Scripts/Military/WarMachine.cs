using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Military
{
	/// <summary>A tank or a jet. It goes out with one soldier aboard, uses up its ammunition and comes home for more.</summary>
	internal abstract class WarMachine : StationVehicle, IRide, IAircraft
	{
		const float OffTheGround = .5f;

		readonly SmallCrash crash = new();
		SubwayRider crew;
		int ammunition;
		float rearmedAt;
		bool isOut;
		bool isHeadingHome;
		bool isRetired;

		protected SpriteRenderer Picture { get; private set; }
		protected Building_PublicService_MilitaryBase Base { get; private set; }
		protected BlockZillaBehaviour Monster { get; private set; }
		AlienShip raider;
		protected Component Enemy => raider != null ? raider : Monster;
		protected bool InSight => raider != null ? raider.IsThreat : Threats.IsInSight(Monster);
		protected float Arc { get; set; }
		protected float Height { get; set; }

		public float ExitArc { get; private set; }
		internal bool IsOut => isOut;
		internal override bool IsFree => Driver is null && !isOut && !isRetired && !crash.IsLost && Time.time >= rearmedAt;
		public Vector2? InTheAir => Flies && isOut && !crash.IsFalling && Height > OffTheGround ? transform.position : null;

		protected abstract int Magazine { get; }
		protected abstract ShellModel Weapon { get; }
		protected abstract float Strength { get; }
		protected abstract Vector2 Muzzle { get; }

		internal abstract bool CanReach(BlockZillaBehaviour monster);
		/// <summary>Whether it still gets there from where it is now.</summary>
		protected virtual bool HasWayTo(BlockZillaBehaviour monster) => true;
		protected virtual void OnNewTarget() { }
		protected virtual bool Flies => false;
		/// <summary>1 or -1 along the rim, the way it flies at this moment.</summary>
		protected virtual float Heading => -Mathf.Sign(transform.localScale.x);
		protected virtual void OnHit() { }
		protected abstract void SetOff();
		protected abstract void Attack();
		/// <summary>True once it stands at home.</summary>
		protected abstract bool GoHome();
		protected abstract void Park();
		/// <summary>Its base is gone while it is out. True once it is gone too.</summary>
		protected abstract bool Vanish();
		protected abstract void Show();

		internal static T Create<T>(Building_PublicService_MilitaryBase home, Sprite picture) where T : WarMachine
		{
			var machine = new GameObject(picture.name).AddComponent<T>();
			machine.Base = home;
			machine.Picture = machine.gameObject.AddComponent<SpriteRenderer>();
			machine.Picture.sprite = picture;
			machine.Picture.enabled = false;
			if (!machine.Flies)
				RoadLayer.Attach(machine.gameObject);
			AirTraffic.Enter(machine);
			return machine;
		}

		internal void Deploy(CitizenBehaviour soldier, BlockZillaBehaviour monster)
		{
			raider = null;
			Monster = monster;
			Launch(soldier);
		}

		protected void Intercept(CitizenBehaviour pilot, AlienShip ship)
		{
			raider = ship;
			Monster = null;
			Launch(pilot);
		}

		void Launch(CitizenBehaviour soldier)
		{
			Driver = soldier;
			ammunition = Magazine;
			ExitArc = Arc = Reach.ArcOf(Base);
			Height = 0f;
			isHeadingHome = false;
			isOut = true;
			crew = new SubwayRider(soldier);
			crew.Board(this);
			Picture.enabled = true;
			SetOff();
			Show();
		}

		internal override void TakeBack() => Driver = null;

		internal override void Retire()
		{
			isRetired = true;
			if (!isOut)
				Destroy(gameObject);
		}

		void OnDestroy() => AirTraffic.Leave(this);

		public void Strike() => BringDown();

		internal bool Exposed => isOut && !isRetired && !isHeadingHome && !crash.IsLost
			&& crew != null && crew.Exists && (!Flies || InTheAir.HasValue);

		internal void DisableByRay()
		{
			if (!Exposed || GodMode.ProtectCity)
				return;
			if (Flies)
				BringDown();
			else
				crash.Begin(Reach.Frame, transform.position, 0f);
		}

		public void BringDown()
		{
			if (InTheAir is not { } place)
				return;
			Face(Heading);
			OnHit();
			crash.Begin(Reach.Frame, place, Heading * ArmyRules.JetSpeed);
		}

		void FallDown()
		{
			bool isDown = crash.Fall(transform, Reach.Frame, Time.deltaTime);
			if (crew.Exists)
				crew.MoveTo(transform.position);
			if (isDown)
				LieInPieces();
		}

		void LieInPieces()
		{
			isOut = false;
			Driver = null;
			Picture.enabled = false;
			CrashLanding.Surface(new[] { crew }, Reach.Frame, Reach.ArcOf(this));
			crew = null;
			if (isRetired)
				Destroy(gameObject);
		}

		void Update()
		{
			if (crash.IsReplacedNow() && !isOut)
				Park();
			if (!isOut || Time.deltaTime <= 0f)
				return;
			if (crash.IsFalling)
			{
				FallDown();
				return;
			}
			if (isRetired)
			{
				if (Vanish())
					Destroy(gameObject);
				else
					Show();
				return;
			}
			isHeadingHome |= ammunition <= 0 || !crew.Exists || !FindEnemy();
			if (!isHeadingHome)
				Attack();
			else if (GoHome())
			{
				Arrive();
				return;
			}
			Show();
			if (crew.Exists)
				crew.MoveTo(transform.position);
		}

		bool FindEnemy()
		{
			if (raider != null && raider.IsThreat)
				return true;
			raider = null;
			if (IsWithinReach(Monster))
				return true;
			foreach (var monster in Threats.Loose)
				if (IsWithinReach(monster))
				{
					Monster = monster;
					OnNewTarget();
					return true;
				}
			return false;
		}

		bool IsWithinReach(BlockZillaBehaviour monster) => Threats.IsLoose(monster) && CanReach(monster) && HasWayTo(monster);

		protected void Fire()
		{
			ammunition--;
			var aim = raider != null ? Target.Ship(raider) : Target.From(Arc, Monster);
			Shell.Fire(Weapon, transform.TransformPoint(Muzzle), aim, Base.Strengthen(Strength), Picture.sortingOrder);
		}

		void Arrive()
		{
			isOut = false;
			rearmedAt = Time.time + ArmyRules.RearmSeconds;
			if (crew.Exists)
				crew.Surface(Reach.Frame.ToWorld(new PlanetCoord(ExitArc, 0f)));
			crew = null;
			Park();
		}

		protected void PlaceUpright()
		{
			transform.position = Reach.Frame.ToWorld(new PlanetCoord(Arc, Height));
			transform.rotation = Reach.Frame.UprightRotation(Arc);
		}

		/// <summary>1 or -1 along the rim. The pictures look the other way.</summary>
		protected void Face(float heading, float width = 1f) => transform.localScale = new Vector3(heading > 0f ? -width : width, 1f, 1f);

		protected void Advance(float distance) => Arc = ArcRange.Wrap(Arc + distance, Reach.Frame.Circumference);
	}
}
