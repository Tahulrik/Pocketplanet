using System.Linq;
using UnityEngine;

namespace Citizens
{
	/// <summary>A small plus or minus that rises over someone's head and fades when something changed their happiness.</summary>
	internal sealed class HappinessSymbol : MonoBehaviour
	{
		const float Seconds = 1.8f;
		const float SolidShare = .4f;
		const float Size = .07f;
		const float StartHeight = .16f;
		const float Rise = .14f;
		const float BarLength = .85f;
		const float BarThickness = .36f;
		const float Outline = .14f;
		const float Sharpness = 64f;

		static readonly Color Better = new(.36f, .85f, .35f);
		static readonly Color Worse = new(.93f, .3f, .26f);
		static readonly Color Edge = new(.12f, .12f, .15f);
		static Sprite plus;
		static Sprite minus;

		CitizenBehaviour person;
		SpriteRenderer picture;
		float age;

		internal static void Show(CitizenBehaviour person, int change)
		{
			if (change == 0 || person == null || person.inBuilding || person.HiddenOnBridge)
				return;
			var symbol = new GameObject("Happiness " + (change > 0 ? "up" : "down")).AddComponent<HappinessSymbol>();
			symbol.Begin(person, change > 0 ? Plus : Minus);
		}

		static Sprite Plus => plus != null ? plus : plus = UiShapes.Create(point =>
			Paint(Mathf.Max(InsideBar(point.x, point.y), InsideBar(point.y, point.x)), Better));

		static Sprite Minus => minus != null ? minus : minus = UiShapes.Create(point =>
			Paint(InsideBar(point.x, point.y), Worse));

		static float InsideBar(float along, float across) =>
			Mathf.Min(BarLength - Mathf.Abs(along), BarThickness - Mathf.Abs(across));

		static Color Paint(float inside, Color fill)
		{
			var color = Color.Lerp(Edge, fill, (inside - Outline) * Sharpness);
			color.a = Mathf.Clamp01(inside * Sharpness);
			return color;
		}

		void Begin(CitizenBehaviour owner, Sprite sprite)
		{
			person = owner;
			picture = gameObject.AddComponent<SpriteRenderer>();
			picture.sprite = sprite;
			var front = CitizenLayers.Visible(owner.transform).LastOrDefault();
			if (front != null)
			{
				picture.sortingLayerID = front.sortingLayerID;
				picture.sortingOrder = front.sortingOrder + 1;
			}
			transform.localScale = Vector3.one * Size;
			Place();
		}

		void LateUpdate()
		{
			age += Time.deltaTime;
			if (age >= Seconds || person == null)
			{
				Destroy(gameObject);
				return;
			}
			Place();
		}

		void Place()
		{
			float progress = age / Seconds;
			picture.enabled = !person.HiddenOnBridge;
			var body = person.transform;
			transform.SetPositionAndRotation(body.position + body.up * (StartHeight + Rise * progress), body.rotation);
			picture.color = new Color(1f, 1f, 1f, Mathf.InverseLerp(1f, SolidShare, progress));
		}
	}
}
