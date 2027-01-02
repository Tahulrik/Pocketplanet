using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	internal static class SiloParts
	{
		// Measured in source pixels from the silo picture's bottom left: each bay's bottom centre. The right one, the left one and the one on the roof.
		static readonly Vector2[] Bays = { new(1010, 0), new(190, 0), new(600, 520) };
		// These are measured from a bay's bottom centre.
		static readonly Vector2 PadStand = new(0, 90);
		static readonly Vector2 RocketStand = new(70, 150);
		static readonly Vector2 SpaceplaneStand = new(30, 130);
		static readonly Vector2 Shaft = new(0, -450);
		const float PixelsPerUnit = 1000f;
		// Parts share one sorting order with the bay they stand on, so they sit slightly closer to the camera.
		const float InFrontOfBay = -.01f;

		public static Sprite Icon(SiloPart part) => Art(part switch
		{
			SiloPart.Missiles => "MissilesIcon",
			SiloPart.SpaceplanePad => "SpaceplaneIcon",
			_ => "RocketPad"
		});

		public static Sprite RocketArt(string picture = "") => Art("Rocket" + picture);

		public static Sprite Art(string picture) => Resources.Load<Sprite>("SiloParts/" + picture);

		// The prefab shows a fence where the second bay is still locked. The one on the roof comes with the taller front.
		public static void OpenBay(Building silo, int slot)
		{
			string name = $"Bay {slot + 1}";
			if (silo.Facade.transform.Find(name) is { } locked)
				locked.GetComponent<SpriteRenderer>().sprite = Art("Bay");
			else
				Attach(silo, name, "Bay", BayPoint(silo.Facade, slot, Vector2.zero));
		}

		/// <summary>A scaffold around one bay, as high as the tallest part.</summary>
		public static IWorkCover RaiseBayCover(Building silo, int slot, ScaffoldPurpose purpose)
		{
			var facade = silo.Facade;
			var site = new GameObject("Bay site").AddComponent<SpriteRenderer>();
			site.gameObject.layer = facade.gameObject.layer;
			site.transform.SetParent(facade.transform, false);
			site.transform.localPosition = OnBay(facade, slot, Vector2.zero);
			site.sortingOrder = facade.sortingOrder;
			var cover = WorkScaffold.Raise(site, silo.transform, purpose, Art("RocketPad"));
			Object.Destroy(site.gameObject);
			return cover;
		}

		public static void MountPad(Building silo, int slot) =>
			Attach(silo, PadName(slot), "RocketPad", OnBay(silo.Facade, slot, PadStand));

		public static void FitSpaceplane(Building silo, int slot) =>
			silo.Facade.transform.Find(PadName(slot)).GetComponent<SpriteRenderer>().sprite = Art("SpaceplanePad");

		static string PadName(int slot) => $"{SiloPart.RocketPad} {slot + 1}";

		public static SpriteRenderer MountHatch(Building silo, int slot) =>
			Attach(silo, $"{SiloPart.Missiles} {slot + 1}", "Hatch", OnBay(silo.Facade, slot, Vector2.zero));

		public static Vector2 ShaftPoint(SpriteRenderer facade, int slot) =>
			facade.transform.TransformPoint(BayPoint(facade, slot, Shaft));

		public static Vector2 RocketPoint(SpriteRenderer facade, int slot) => BayPoint(facade, slot, RocketStand);

		public static Vector2 SpaceplanePoint(SpriteRenderer facade, int slot) => BayPoint(facade, slot, SpaceplaneStand);

		static Vector2 BayPoint(SpriteRenderer facade, int slot, Vector2 offset) =>
			(Vector2)facade.sprite.bounds.min + (Bays[slot] + offset) / PixelsPerUnit;

		static Vector3 OnBay(SpriteRenderer facade, int slot, Vector2 offset) =>
			(Vector3)BayPoint(facade, slot, offset) + Vector3.forward * InFrontOfBay;

		static SpriteRenderer Attach(Building silo, string name, string art, Vector3 position)
		{
			var facade = silo.Facade;
			var picture = new GameObject(name).AddComponent<SpriteRenderer>();
			picture.gameObject.layer = facade.gameObject.layer;
			picture.transform.SetParent(facade.transform, false);
			picture.transform.localPosition = position;
			picture.sprite = Art(art);
			picture.sortingLayerID = facade.sortingLayerID;
			picture.sortingOrder = facade.sortingOrder + 1;
			silo.GetComponent<RowDepthStyle>().SetBaseColor(picture, Color.white);
			return picture;
		}
	}
}
