using System.Linq;
using Buildings;
using UnityEngine;

namespace Citizens
{
	/// <summary>A small star over somebody who is back from space, for as long as they still feel it.</summary>
	internal sealed class TravellerStar : MonoBehaviour
	{
		// Beside the head, because the happiness symbols rise right above it.
		const float Side = .09f;
		const float Height = .15f;
		const float Sway = .01f;
		const float SwaySpeed = 3f;

		CitizenBehaviour person;
		SpriteRenderer picture;

		internal static void Show(CitizenBehaviour person)
		{
			var star = new GameObject("Traveller star").AddComponent<TravellerStar>();
			star.person = person;
			star.picture = star.gameObject.AddComponent<SpriteRenderer>();
			star.picture.sprite = SiloParts.Art("TravellerStar");
			star.picture.enabled = false;
		}

		void LateUpdate()
		{
			if (person == null || !person.mood.IsBackFromSpace)
			{
				Destroy(gameObject);
				return;
			}
			bool visible = !person.inBuilding && !person.HiddenOnBridge;
			if (visible && !picture.enabled)
				SortAbovePerson();
			picture.enabled = visible;
			var body = person.transform;
			transform.SetPositionAndRotation(body.position + body.right * Side + body.up * (Height + Sway * Mathf.Sin(Time.time * SwaySpeed)), body.rotation);
		}

		void SortAbovePerson()
		{
			var front = CitizenLayers.Visible(person.transform).LastOrDefault();
			if (front == null)
				return;
			picture.sortingLayerID = front.sortingLayerID;
			picture.sortingOrder = front.sortingOrder + 1;
		}
	}
}
