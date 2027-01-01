using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Water thrown up where the two halves of a broken bridge hit the sea.</summary>
	internal sealed class WaterSplash : MonoBehaviour
	{
		const float Seconds = .8f;
		const int Drops = 14;
		const float Size = .07f;

		static readonly Color32 Foam = new(211, 245, 240, 255);
		static readonly Color32 Water = new(101, 193, 212, 255);

		EffectMesh mesh;
		BridgeCurve curve;
		float offset;
		float age;

		/// <param name="offset">How far from the middle of the bridge each half hits the water.</param>
		public static void Play(SpriteRenderer bridge, BridgeCurve curve, float offset)
		{
			var mesh = EffectMesh.Create(bridge.transform, "Water splash", bridge.sortingOrder + 1);
			mesh.gameObject.layer = bridge.gameObject.layer;
			mesh.GetComponent<Renderer>().forceRenderingOff = bridge.forceRenderingOff;
			var splash = mesh.gameObject.AddComponent<WaterSplash>();
			splash.mesh = mesh;
			splash.curve = curve;
			splash.offset = offset;
		}

		void LateUpdate()
		{
			age += Time.deltaTime / Seconds;
			if (age >= 1f)
			{
				Destroy(gameObject);
				return;
			}
			for (int i = 0; i < Drops; i++)
			{
				Drop(-offset, i);
				Drop(offset, i);
			}
			mesh.Present();
		}

		void Drop(float from, int index)
		{
			float spread = 2f * index / (Drops - 1) - 1f;
			float height = (1f - .7f * Mathf.Abs(spread)) * (index % 2 == 0 ? 2.6f : 1.7f) * age * (1f - age);
			float size = Size * (1f - .6f * age);
			mesh.Block(curve.Bend(from + spread * .45f * (.4f + .6f * age), BridgeSurface.WaterLine + height), size, size, index % 3 == 0 ? Water : Foam);
		}
	}
}
