using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Military
{
	/// <summary>What a soldier holds in both hands.</summary>
	internal sealed class Rifle : MonoBehaviour
	{
		const int InFrontOfUniform = 9;
		static readonly Vector2 Hands = new(.022f, .045f);
		static readonly Color Steel = new Color32(46, 52, 60, 255);
		static readonly Color Wood = new Color32(128, 86, 52, 255);

		internal Vector2 Muzzle => transform.TransformPoint(.05f * Vector3.right);

		internal static Rifle GiveTo(GameObject soldier)
		{
			var body = soldier.transform.Find(WorkUniform.LooksPath);
			var rifle = new GameObject("Rifle").AddComponent<Rifle>();
			rifle.transform.SetParent(body, false);
			rifle.transform.position = soldier.transform.position + soldier.transform.rotation * Hands;
			int order = soldier.GetComponent<Citizen>().layerIndex + InFrontOfUniform;
			rifle.Part(new Vector2(.012f, 0f), new Vector2(.076f, .01f), Steel, order);
			rifle.Part(new Vector2(-.024f, -.006f), new Vector2(.03f, .016f), Wood, order);
			return rifle;
		}

		void Part(Vector2 centre, Vector2 size, Color colour, int order)
		{
			var part = new GameObject("Part").AddComponent<SpriteRenderer>();
			part.gameObject.layer = transform.parent.gameObject.layer;
			part.transform.SetParent(transform, false);
			part.transform.localPosition = centre;
			part.transform.localScale = new Vector3(size.x, size.y, 1f);
			part.sprite = SolidSprite.White;
			part.color = colour;
			part.sortingOrder = order;
		}
	}
}
