using UnityEngine;

namespace Citizens
{
	/// <summary>Blades on top of a helicopter. They turn while it flies.</summary>
	internal sealed class Rotor : MonoBehaviour
	{
		const float TurnsPerSecond = 5f;

		SpriteRenderer body;
		SpriteRenderer blades;
		Vehicle vehicle;

		internal static void Fit(Vehicle vehicle, SpriteRenderer body)
		{
			var rotor = new GameObject("Rotor").AddComponent<Rotor>();
			rotor.transform.SetParent(vehicle.transform, false);
			rotor.transform.localPosition = Vector3.up * body.sprite.bounds.max.y;
			rotor.vehicle = vehicle;
			rotor.body = body;
			rotor.blades = rotor.gameObject.AddComponent<SpriteRenderer>();
			rotor.blades.sprite = Resources.Load<Sprite>("StationVehicles/Rotor");
		}

		void LateUpdate()
		{
			blades.enabled = body.enabled;
			blades.sortingOrder = body.sortingOrder;
			float width = vehicle.IsMoving ? Mathf.Abs(Mathf.Cos(Time.time * TurnsPerSecond * Mathf.PI)) : 1f;
			transform.localScale = new Vector3(width, 1f, 1f);
		}
	}
}
