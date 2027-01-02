using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// Lies on a sun chair and swims.
	internal sealed class MiniBather : MiniTerraceGuest
	{
		const int Order = -6;
		const float BodyDepth = 0.04f, FeetToMiddle = 0.07f;
		const float SwimDepth = 0.075f, Bob = 0.008f, BobsPerSecond = 0.8f;

		public MiniBather(Transform ground, Outings outings, TerraceFurniture furniture, RowDepthStyle style)
			: base(ground, "Bather", Order, outings, furniture, style) { }

		private protected override void Pose(Vector2 position, bool facingLeft, BeachMove move)
		{
			bool lying = move == BeachMove.Lying;
			var offset = move switch
			{
				BeachMove.Lying => new Vector2(-FeetToMiddle, BeachFront.ChairHeight + BodyDepth),
				BeachMove.Swimming => Vector2.up * (Bob * Mathf.Sin(Time * BobsPerSecond * 2f * Mathf.PI) - SwimDepth),
				_ => Step(Time)
			};
			Place(position, offset, facingLeft && !lying, lying ? -90f : 0f);
		}
	}
}
