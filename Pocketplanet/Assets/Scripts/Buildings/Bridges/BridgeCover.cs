using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Tarps along a bridge that is worked on: blue for a new one, green for anything else.</summary>
	internal sealed class BridgeCover : MonoBehaviour, IWorkCover
	{
		const float Pixel = .01f;
		const float BayWidth = .32f;
		const int MostSteps = 5;
		const float Bottom = -.35f, Top = .16f, PoleTop = .24f;

		static readonly Color32 Outline = new(39, 49, 74, 255);
		static readonly Color32 Pole = new(255, 214, 51, 255);
		static readonly Color32 White = new(250, 246, 232, 255);
		static readonly Color32 Red = new(214, 72, 60, 255);
		static readonly Color32[] Blue = { new(62, 124, 200, 255), new(44, 96, 168, 255), new(108, 168, 228, 255) };
		static readonly Color32[] Green = { new(67, 160, 104, 255), new(49, 128, 86, 255), new(104, 192, 132, 255) };

		BridgeCurve curve;
		EffectMesh mesh;
		CoverStages stages;
		int bays;
		int last;
		int drawn = -1;
		bool isNew;

		public static BridgeCover Raise(SpriteRenderer picture, BridgeCurve curve, bool isNew)
		{
			var mesh = EffectMesh.Create(picture.transform, "Bridge cover", picture.sortingOrder + 2);
			mesh.gameObject.layer = picture.gameObject.layer;
			var cover = mesh.gameObject.AddComponent<BridgeCover>();
			cover.mesh = mesh;
			RoadLayer.Attach(mesh.gameObject);
			cover.curve = curve;
			cover.isNew = isNew;
			cover.bays = Mathf.Max(2, Mathf.RoundToInt(curve.Span / BayWidth));
			cover.last = Mathf.Min(cover.bays, MostSteps);
			cover.stages = new CoverStages(cover.last);
			return cover;
		}

		public void CatchUp(float seconds) => stages.CatchUp(seconds);

		public void TakeDown(bool completed)
		{
			stages.ComeDown();
			if (!completed)
				Remove();
		}

		void Remove()
		{
			gameObject.SetActive(false);
			Destroy(gameObject);
		}

		void LateUpdate()
		{
			stages.Advance(Time.deltaTime);
			if (stages.IsGone)
				Remove();
			else if (stages.Current != drawn)
				Draw(isNew ? Blue : Green);
		}

		void Draw(Color32[] sheet)
		{
			drawn = stages.Current;
			int hung = Mathf.CeilToInt(bays * drawn / (float)last);
			float bay = curve.Span / bays;
			for (int i = 0; i < hung; i++)
				Sheet(i * bay - curve.Half, bay, sheet);
			for (int i = 0; i <= Mathf.Min(bays, hung + 1); i++)
				Block(i * bay - curve.Half, (Bottom + PoleTop) / 2f, 3 * Pixel, PoleTop - Bottom, Pole);
			if (isNew)
				for (int i = 0; i < hung * 2; i++)
					Block((i + .5f) * bay / 2f - curve.Half, PoleTop - 4 * Pixel, bay / 2f, 5 * Pixel, i % 2 == 0 ? Red : White);
			mesh.Present();
		}

		void Sheet(float left, float width, Color32[] sheet)
		{
			float middle = (Bottom + Top) / 2f, height = Top - Bottom;
			Block(left + width / 2f, middle, width, height + 2 * Pixel, Outline);
			Block(left + width / 2f, middle, width, height, sheet[0]);
			Block(left + width * .3f, middle, 2 * Pixel, height, sheet[2]);
			Block(left + width * .7f, middle, 3 * Pixel, height, sheet[1]);
			Block(left + width / 2f, Top - 2 * Pixel, width, 2 * Pixel, sheet[1]);
		}

		void Block(float along, float height, float width, float tall, Color32 color)
		{
			float left = along - width / 2f, right = along + width / 2f, low = height - tall / 2f, high = height + tall / 2f;
			mesh.Quad(curve.Bend(left, low), curve.Bend(right, low), curve.Bend(right, high), curve.Bend(left, high), color);
		}
	}
}
