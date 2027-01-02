using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// Sits on a log and holds a marshmallow towards the campfire.
	internal sealed class MiniCamper : MiniTerraceGuest
	{
		// Behind the logs, which hide the legs of whoever sits down.
		const int Order = -7;
		const float SeatDepth = 0.02f;
		const float Turning = 4f, TurnsPerSecond = 0.35f;
		static readonly Vector2 Hand = new(0.02f, 0.085f);

		readonly SpriteRenderer stick;
		readonly MountainTrail trail;
		Vector2 seat;

		public MiniCamper(Transform ground, Outings outings, TerraceFurniture furniture, RowDepthStyle style, Sprite marshmallow, MountainTrail trail)
			: base(ground, "Camper", Order, outings, furniture, style)
		{
			this.trail = trail;
			stick = figure.Wear("Marshmallow", marshmallow);
			stick.transform.localPosition = Hand;
		}

		private protected override void Pose(Vector2 position, bool facingLeft, BeachMove move)
		{
			if (trail != null && outings.Seat == 0 && outings.Progress >= .25f)
			{
				stick.enabled = false;
				var (point, left, stopped) = trail.Walk((outings.Progress - .25f) / .75f, furniture.Local(seat));
				PlaceLocal(point + (stopped ? Vector2.zero : Step(Time)), left);
				return;
			}
			bool sitting = move == BeachMove.Lying;
			stick.enabled = sitting;
			if (!sitting)
			{
				Place(position, Step(Time), facingLeft);
				return;
			}
			seat = position;
			stick.transform.localRotation = Quaternion.Euler(0f, 0f, Turning * Mathf.Sin(Time * TurnsPerSecond * 2f * Mathf.PI));
			float fire = position.x > 0f ? OutdoorSeats.Campfire : -OutdoorSeats.Campfire;
			Place(position, Vector2.down * SeatDepth, fire < position.x);
		}
	}
}
