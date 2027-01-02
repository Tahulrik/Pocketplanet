using System.Collections;
using Buildings;
using UnityEngine;
using UnityEngine.Rendering;
using Citizens.Actions;

namespace Citizens
{
	// Shows somebody walking through a front door. A copy of them does the walking: in the street and on the step it is drawn
	// in front of everything, like people are, and in the doorway between the hall and the door, so the door can shut on it.
	internal sealed class DoorstepWalk : MonoBehaviour
	{
		const float Pace = .45f;
		const float LongestApproach = .8f;
		const float ClimbSeconds = .25f;
		const float StepSeconds = .15f;
		const float ShutSeconds = .3f;
		const float SizeInside = .9f;
		const float FloorInside = .03f;
		static readonly int Movement = Animator.StringToHash("Movement");

		FrontDoor door;
		CitizenBehaviour waiting;
		Transform figure;
		Animator body;
		SortingGroup sorting;
		Vector2 street;
		Vector2 step;
		Vector2 hall;
		bool holding;

		/// <summary>Call while they are still visible in the street.</summary>
		internal static DoorstepWalk In(CitizenBehaviour person, Building building)
		{
			if (building is AlienShip ship)
			{
				ship.Beam(person, false);
				return null;
			}
			var walk = Begin(person, building);
			if (walk != null)
				walk.StartCoroutine(walk.GoIn());
			return walk;
		}

		/// <summary>Call once they are back in the street. They wait, unseen, until their copy has come out.</summary>
		internal static void Out(CitizenBehaviour person, Building building)
		{
			if (building is AlienShip ship && ship != null)
			{
				ship.Beam(person, true);
				return;
			}
			if (Begin(person, building) is not { } walk)
				return;
			walk.waiting = person;
			person.WaitOnDoorstep(true);
			walk.StartCoroutine(walk.GoOut());
		}

		static DoorstepWalk Begin(CitizenBehaviour person, Building building)
		{
			var original = person.transform.GetChild(0);
			if (!original.gameObject.activeInHierarchy || FrontDoor.Seen(building) is not { } door)
				return null;

			var walk = new GameObject("On the doorstep").AddComponent<DoorstepWalk>();
			walk.door = door;
			walk.transform.SetPositionAndRotation(person.transform.position, door.Wall.rotation);
			walk.figure = Copy(original, walk.transform);
			walk.street = door.Wall.InverseTransformPoint(OutsideTheDoor(door, person.transform.position));
			walk.step = door.Step - Vector2.up * walk.Feet();
			walk.hall = walk.step + Vector2.up * FloorInside;
			walk.body = walk.figure.GetComponentInChildren<Animator>();
			walk.door.Hold();
			walk.holding = true;
			return walk;
		}

		// Seen from the middle of the planet, so nobody gains or loses height on the way to a door off to the side.
		static Vector3 OutsideTheDoor(FrontDoor door, Vector3 person)
		{
			Vector2 centre = Planet.PlanetObject.transform.position;
			Vector2 doorstep = door.Wall.TransformPoint(door.Step);
			Vector3 place = centre + (doorstep - centre).normalized * Vector2.Distance(person, centre);
			place.z = person.z;
			return place;
		}

		// Copied while switched off and without its scripts, because those would dress the copy anew.
		static Transform Copy(Transform original, Transform parent)
		{
			var wardrobe = new GameObject("Wardrobe");
			wardrobe.SetActive(false);
			var copy = Instantiate(original, wardrobe.transform, false);
			foreach (var script in copy.GetComponentsInChildren<MonoBehaviour>(true))
				DestroyImmediate(script);
			foreach (var part in copy.GetComponentsInChildren<Collider2D>(true))
				DestroyImmediate(part);
			foreach (var body in copy.GetComponentsInChildren<Animator>(true))
				body.fireEvents = false;
			copy.SetParent(parent, false);
			Destroy(wardrobe);
			return copy;
		}

		Vector2 Place
		{
			get => door.Wall.InverseTransformPoint(transform.position);
			set => transform.position = door.Wall.TransformPoint(value);
		}

		/// <summary>How far their soles are from the point they are placed by.</summary>
		float Feet()
		{
			float lowest = 0f;
			foreach (var part in figure.GetComponentsInChildren<SpriteRenderer>())
				if (part.enabled && part.sprite != null)
					lowest = Mathf.Min(lowest, transform.InverseTransformPoint(part.transform.TransformPoint(part.localBounds.min)).y);
			return lowest;
		}

		void DrawInDoorway()
		{
			transform.SetParent(door.Wall, true);
			sorting = gameObject.AddComponent<SortingGroup>();
			sorting.sortingOrder = door.VisitorOrder;
			SortingGroup.UpdateAllSortingGroups();
		}

		void DrawInStreet()
		{
			Destroy(sorting);
			transform.SetParent(null, true);
		}

		IEnumerator GoIn()
		{
			yield return Approach();
			yield return WaitForDoor();
			yield return Walk(street, step, ClimbSeconds);
			DrawInDoorway();
			yield return Cross(step, hall, 1f, SizeInside);
			Stand();
			LetGo();
			yield return new WaitForSeconds(ShutSeconds);
			Destroy(gameObject);
		}

		IEnumerator GoOut()
		{
			waiting.transform.position = OutsideTheDoor(door, waiting.transform.position);
			Place = hall;
			DrawInDoorway();
			figure.localScale = Vector3.one * SizeInside;
			figure.gameObject.SetActive(false);
			yield return null;
			figure.gameObject.SetActive(true);
			SortingGroup.UpdateAllSortingGroups();
			yield return WaitForDoor();
			yield return Cross(hall, step, SizeInside, 1f);
			DrawInStreet();
			yield return Walk(step, street, ClimbSeconds);
			Destroy(gameObject);
		}

		IEnumerator Approach()
		{
			var from = Place;
			var way = door.Wall.TransformVector(street - from);
			float seconds = Mathf.Min(way.magnitude / Pace, LongestApproach);
			bool left = Vector3.Dot(way, door.Wall.right) < 0f;
			figure.localRotation = Quaternion.Euler(0f, left ? 180f : 0f, 0f);
			yield return Walk(from, street, seconds);
		}

		// The floor inside lies further back and so a little higher, which keeps their feet behind the door when it shuts.
		IEnumerator Cross(Vector2 from, Vector2 to, float size, float finalSize)
		{
			for (float passed = 0f; passed < StepSeconds; passed += Time.deltaTime)
			{
				float share = passed / StepSeconds;
				body.SetInteger(Movement, 1);
				Place = Vector2.Lerp(from, to, share);
				figure.localScale = Vector3.one * Mathf.Lerp(size, finalSize, share);
				yield return null;
			}
			Place = to;
			figure.localScale = Vector3.one * finalSize;
		}

		IEnumerator Walk(Vector2 from, Vector2 to, float seconds)
		{
			for (float passed = 0f; passed < seconds; passed += Time.deltaTime)
			{
				body.SetInteger(Movement, 1);
				Place = Vector2.Lerp(from, to, passed / seconds);
				yield return null;
			}
			Place = to;
		}

		IEnumerator WaitForDoor()
		{
			while (!door.IsPassable)
			{
				Stand();
				yield return null;
			}
		}

		void Stand() => body.SetInteger(Movement, 0);

		void Update()
		{
			bool houseIsGone = !door || !door.Wall.gameObject.activeInHierarchy;
			if (houseIsGone || waiting != null && (waiting.inBuilding || waiting.CurrentAction is StunAction))
				Destroy(gameObject);
		}

		// Also when the building collapses or its facade is hidden halfway.
		void OnDisable()
		{
			LetGo();
			if (waiting != null)
				waiting.WaitOnDoorstep(false);
			waiting = null;
			Destroy(gameObject);
		}

		void LetGo()
		{
			if (holding)
				door.Release();
			holding = false;
		}
	}
}
