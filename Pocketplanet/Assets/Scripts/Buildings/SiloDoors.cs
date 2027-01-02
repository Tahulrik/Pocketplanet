using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// The two doors over a missile shaft. They are open around each launch they were told about and shut otherwise.
	internal sealed class SiloDoors : MonoBehaviour
	{
		const float OpensBefore = .8f;
		const float ShutsAfter = 1f;
		const float SwingTime = .6f;
		const float OpenAngle = 90f;
		static readonly Vector2 Hinge = new(.16f, .09f);

		readonly Queue<float> launches = new();
		readonly Transform[] leaves = new Transform[2];
		float swing;

		internal float Openness => Mathf.SmoothStep(0f, 1f, swing);

		public static SiloDoors Create(SpriteRenderer hatch, RowDepthStyle row)
		{
			var doors = hatch.gameObject.AddComponent<SiloDoors>();
			for (int side = 0; side < doors.leaves.Length; side++)
				doors.leaves[side] = Leaf(hatch, row, right: side == 1);
			doors.enabled = false;
			return doors;
		}

		public void OpenFor(float launchTime)
		{
			launches.Enqueue(launchTime);
			enabled = true;
		}

		void Update()
		{
			while (launches.Count > 0 && Time.time > launches.Peek() + ShutsAfter)
				launches.Dequeue();
			bool open = launches.Count > 0 && Time.time >= launches.Peek() - OpensBefore;
			swing = Mathf.MoveTowards(swing, open ? 1f : 0f, Time.deltaTime / SwingTime);
			leaves[0].localRotation = Quaternion.Euler(0f, 0f, Openness * OpenAngle);
			leaves[1].localRotation = Quaternion.Euler(0f, 0f, -Openness * OpenAngle);
			enabled = launches.Count > 0 || swing > 0f;
		}

		static Transform Leaf(SpriteRenderer hatch, RowDepthStyle row, bool right)
		{
			var leaf = new GameObject(right ? "Right door" : "Left door").AddComponent<SpriteRenderer>();
			leaf.gameObject.layer = hatch.gameObject.layer;
			leaf.transform.SetParent(hatch.transform, false);
			leaf.transform.localPosition = new Vector2(right ? Hinge.x : -Hinge.x, Hinge.y);
			leaf.sprite = SiloParts.Art("HatchDoor");
			leaf.flipX = right;
			leaf.sortingLayerID = hatch.sortingLayerID;
			leaf.sortingOrder = hatch.sortingOrder + 1;
			row.SetBaseColor(leaf, Color.white);
			return leaf.transform;
		}
	}
}
