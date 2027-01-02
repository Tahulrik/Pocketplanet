using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;

namespace Citizens
{
	/// <summary>Shows the driver behind the see-through front window of a car.</summary>
	internal sealed class CarWindow : MonoBehaviour
	{
		const int BehindTheDoor = -2;
		const float Top = .165f;
		const float Middle = .025f;
		const float FigureHeight = .12f;

		MiniFigure driver;
		SortingGroup group;

		internal int Order { set => group.sortingOrder = value; }

		internal static CarWindow Fit(Vehicle vehicle)
		{
			var window = vehicle.gameObject.AddComponent<CarWindow>();
			window.group = vehicle.gameObject.AddComponent<SortingGroup>();
			return vehicle.Window = window;
		}

		internal void Show(CitizenBehaviour person)
		{
			Clear();
			driver = new MiniFigure(transform, person.gameObject, "Driver", BehindTheDoor, null);
			driver.Show(true);
			if (!RoadLayer.Visible)
				RoadLayer.HideRenderers(driver.Root.gameObject, true);
			Face(false);
		}

		internal void Face(bool mirrored)
		{
			if (driver == null)
				return;
			float side = mirrored ? -1f : 1f;
			float scale = FigureHeight / driver.Height;
			driver.Root.localPosition = new Vector3(side * Middle, Top - FigureHeight, 0f);
			driver.Root.localScale = new Vector3(side * scale, scale, 1f);
		}

		internal void Clear()
		{
			driver?.Remove();
			driver = null;
		}
	}
}
