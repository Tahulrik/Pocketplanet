using System.Collections;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;

namespace Buildings
{
	/// <summary>A window with its sash pushed up and somebody in it. It closes and disappears by itself.</summary>
	internal sealed class OpenWindow : MonoBehaviour
	{
		const float Frame = .01f;
		const float Block = .01f;
		const int AboveTheGlass = 2;
		const int RoomOrder = 0, PersonOrder = 1, SashOrder = 2, PlantOrder = 3;
		const float SlideSeconds = .4f;
		const float StepSeconds = .6f;
		const float ShortestLook = 4f;
		const float LongestLook = 9f;
		const float StepHeight = .006f;
		const float Headroom = -.01f;
		static readonly Color DimRoom = new Color32(46, 58, 92, 255);
		static readonly Color LitRoom = new Color32(238, 170, 84, 255);
		static readonly Color Sash = new Color32(54, 74, 110, 255);
		static Sprite block;

		SpriteRenderer facade;
		EffectMesh room;
		EffectMesh sash;
		MiniFigure person;
		Vector2 size;
		Color wall;
		float side = 1f;
		bool leaving;

		static Sprite BlockSprite => block != null ? block
			: block = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), Vector2.zero, 1);

		public static OpenWindow Create(SpriteRenderer facade, Rect opening, GameObject onlooker, bool lit, RowDepthStyle style)
		{
			var window = new GameObject("Open window") { layer = facade.gameObject.layer }.AddComponent<OpenWindow>();
			window.transform.SetParent(facade.transform, false);
			window.transform.localPosition = (Vector2)facade.sprite.bounds.min + opening.min + Vector2.one * Frame;
			var group = window.gameObject.AddComponent<SortingGroup>();
			group.sortingLayerID = facade.sortingLayerID;
			group.sortingOrder = facade.sortingOrder + AboveTheGlass;
			window.size = opening.size - 2f * Frame * Vector2.one;
			window.facade = facade;
			window.wall = lit ? LitRoom : DimRoom;
			window.room = window.Layer("Room", RoomOrder);
			window.sash = window.Layer("Sash", SashOrder);
			window.Seat(onlooker, style);
			window.KeepPlants(opening);
			window.StartCoroutine(window.LookOut());
			return window;
		}

		/// <summary>Steps back from the window earlier than planned.</summary>
		public void Leave() => leaving = true;

		EffectMesh Layer(string title, int order)
		{
			var mesh = EffectMesh.Create(transform, title, order);
			mesh.gameObject.layer = gameObject.layer;
			return mesh;
		}

		void Seat(GameObject onlooker, RowDepthStyle style)
		{
			var mask = new GameObject("Opening").AddComponent<SpriteMask>();
			mask.transform.SetParent(transform, false);
			mask.transform.localScale = new Vector3(size.x, size.y, 1f);
			mask.sprite = BlockSprite;
			person = new MiniFigure(transform, onlooker, "Onlooker", PersonOrder, style);
			foreach (var layer in person.Root.GetComponentsInChildren<SpriteRenderer>(true))
				layer.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
			Straighten(person.Root);
		}

		// People go indoors in the middle of a step, which may leave them leaning over.
		static void Straighten(Transform figure)
		{
			var upright = Quaternion.Inverse(figure.GetChild(0).localRotation);
			foreach (Transform layer in figure)
				layer.SetLocalPositionAndRotation(upright * layer.localPosition, upright * layer.localRotation);
		}

		// The plants painted on a window sill stand in front of whoever looks out.
		void KeepPlants(Rect opening)
		{
			var plants = PictureMesh.Create(facade, "Plants", Resources.Load<Material>("WindowPlants"), PlantOrder);
			plants.Use(facade.sprite);
			plants.Add(opening, new LeafShape(opening, false, 0f), facade.color);
			plants.Present();
			plants.transform.SetParent(transform, true);
		}

		IEnumerator LookOut()
		{
			yield return Slide(0f, 1f);
			float outside = size.x;
			side = Random.value < .5f ? 1f : -1f;
			person.Show(true);
			yield return Step(-side * outside, 0f);
			yield return Watch();
			side = Random.value < .5f ? 1f : -1f;
			yield return Step(0f, side * outside);
			person.Show(false);
			yield return Slide(1f, 0f);
			Destroy(gameObject);
		}

		IEnumerator Slide(float from, float to)
		{
			for (float time = 0f; time < SlideSeconds; time += Time.deltaTime)
			{
				Draw(Mathf.SmoothStep(from, to, time / SlideSeconds));
				yield return null;
			}
			Draw(to);
		}

		IEnumerator Step(float from, float to)
		{
			for (float time = 0f; time < StepSeconds; time += Time.deltaTime)
			{
				float way = time / StepSeconds;
				Stand(Mathf.Lerp(from, to, way), StepHeight * Mathf.Abs(Mathf.Sin(way * 2f * Mathf.PI)));
				yield return null;
			}
			Stand(to, 0f);
		}

		IEnumerator Watch()
		{
			float end = Time.time + Random.Range(ShortestLook, LongestLook);
			float place = 0f;
			while (Time.time < end && !leaving)
			{
				side = -side;
				float next = side * Random.Range(0f, 1.5f) * Block;
				float turn = Mathf.Min(end, Time.time + Random.Range(1f, 2.5f));
				while (Time.time < turn && !leaving)
				{
					place = Mathf.MoveTowards(place, next, Block * 3f * Time.deltaTime);
					Stand(place, 0f);
					yield return null;
				}
			}
		}

		void Stand(float x, float lift)
		{
			float feet = size.y - Headroom - person.Height * MiniFigure.Size;
			person.Root.localPosition = new Vector3(size.x / 2f + x, feet + lift, 0f);
			person.Root.localScale = new Vector3(side, 1f, 1f) * MiniFigure.Size;
		}

		void Draw(float openness)
		{
			float top = size.y * openness;
			Fill(room, 0f, top, wall);
			if (openness < 1f)
				Fill(sash, top, Mathf.Min(size.y, top + Block), Sash);
			room.Present();
			sash.Present();
		}

		void Fill(EffectMesh mesh, float bottom, float top, Color color) =>
			mesh.Quad(new Vector2(0f, bottom), new Vector2(size.x, bottom), new Vector2(size.x, top), new Vector2(0f, top), color * facade.color);
	}
}
