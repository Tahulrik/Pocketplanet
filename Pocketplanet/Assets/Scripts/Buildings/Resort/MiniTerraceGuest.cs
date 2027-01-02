using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// A small copy of a visitor. It waits in the resort for a free seat, then has its time outdoors.
	internal abstract class MiniTerraceGuest : IMiniGuest
	{
		const float StepHeight = 0.012f, StepsPerSecond = 3f;

		private protected readonly Outings outings;
		private protected readonly TerraceFurniture furniture;
		private protected readonly MiniFigure figure;

		public GameObject Visitor => outings.Visitor;
		private protected float Time => outings.Time;

		private protected MiniTerraceGuest(Transform ground, string name, int order, Outings outings, TerraceFurniture furniture, RowDepthStyle style)
		{
			this.outings = outings;
			this.furniture = furniture;
			figure = new MiniFigure(ground, outings.Visitor, name, order, style);
		}

		private protected abstract void Pose(Vector2 position, bool facingLeft, BeachMove move);

		public void Advance(float seconds)
		{
			outings.Advance(seconds);
			figure.Show(outings.IsOut);
			if (!outings.IsOut)
				return;
			var (position, facingLeft, move) = outings.Now;
			Pose(position, facingLeft, move);
		}

		public void Remove()
		{
			outings.GoIn();
			figure.Remove();
		}

		private protected static Vector2 Step(float time) =>
			Vector2.up * (StepHeight * Mathf.Abs(Mathf.Sin(time * StepsPerSecond * Mathf.PI)));

		private protected void Place(Vector2 position, Vector2 offset, bool mirrored, float turn = 0f) =>
			PlaceLocal(furniture.Local(position) + offset, mirrored, turn);

		private protected void PlaceLocal(Vector2 position, bool mirrored, float turn = 0f)
		{
			var root = figure.Root;
			root.localPosition = position;
			root.localRotation = Quaternion.Euler(0f, 0f, turn);
			root.localScale = new Vector3(mirrored ? -1f : 1f, 1f, 1f) * MiniFigure.Size;
		}
	}
}
