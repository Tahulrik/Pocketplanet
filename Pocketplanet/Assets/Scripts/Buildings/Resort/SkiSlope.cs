using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// The chairlift, the snow run and the skiers on a mountain.
	public sealed class SkiSlope : ResortGrounds
	{
		const int PisteOrder = -10, PylonOrder = -9, CableOrder = -8;
		internal const float CableHeight = 0.2f;
		const float CableThickness = 0.008f;
		const float PylonScale = 0.5f;
		internal static readonly Vector2 ReturnCable = new(0.07f, -0.03f);
		static readonly float[] PylonShares = { 0.22f, 0.5f, 0.78f };
		static readonly Color Steel = new Color32(41, 52, 81, 255);

		[SerializeField] Sprite chair;
		[SerializeField] Sprite cabin;
		[SerializeField] Sprite pylon;
		[SerializeField] Sprite station;
		[SerializeField] Sprite skis;
		[SerializeField] Sprite flag;

		SkiRun run;
		ChairLift lift;
		LiftCars cars;

		// Long enough for as many riders as the lift has places. A fuller hotel leaves some guests inside.
		internal override float StaySeconds(int outings) => outings * run.Duration + lift.Rotation + Slack;

		private protected override bool TryBuild(IPlanet planet)
		{
			var mountain = planet.Surface.MountainAt(Style.Row, planet.Frame.ToCoord(Owner.transform.position).Arc);
			if (mountain == null)
				return false;
			run = new SkiRun(mountain, planet.Frame.Radius);
			lift = new ChairLift(run.LiftLength, SkiRun.LiftSpeed, Owner.Chairs);
			cars = new LiftCars(transform, Style, run, lift, chair, cabin);
			AddPainted("Piste", PisteArt.Paint(run), PisteOrder);
			foreach (float share in PylonShares)
				Add("Pylon", pylon, PylonOrder, Vector2.Lerp(run.Base, run.Top, share)).transform.localScale = Vector3.one * PylonScale;
			Add("Lift station", station, PylonOrder, run.Base);
			Add("Lift station", station, PylonOrder, run.Top);
			MarkTurns();
			StretchCable(Vector2.zero);
			StretchCable(ReturnCable);
			return true;
		}

		void MarkTurns()
		{
			for (int gate = 1; gate <= 5; gate++)
			{
				float side = gate % 2 == 0 ? -1 : 1;
				var edge = run.Piste.Line(gate / 6f) + Vector2.right * (side * run.Piste.Margin);
				var marker = Add("Slalom flag", flag, PylonOrder, edge + Vector2.right * (side * .04f));
				marker.transform.localScale = Vector3.one * .52f;
				marker.flipX = side < 0;
			}
		}

		private protected override void Fit() => cars.Fit(Owner.Chairs, Owner.HasCabins);

		private protected override IMiniGuest Welcome(GameObject visitor) =>
			new MiniSkier(transform, visitor, run, lift, skis, cars, Style);

		private protected override void Run(float seconds)
		{
			lift.Advance(seconds);
			cars.Move();
		}

		void StretchCable(Vector2 offset)
		{
			var span = run.Top - run.Base;
			var cable = Add("Cable", SolidSprite.White, CableOrder, (run.Base + run.Top) / 2f + Vector2.up * CableHeight + offset);
			cable.transform.localRotation = Quaternion.FromToRotation(Vector3.right, span);
			cable.transform.localScale = new Vector3(span.magnitude, CableThickness, 1f);
			Style.SetBaseColor(cable, Steel);
		}
	}
}
