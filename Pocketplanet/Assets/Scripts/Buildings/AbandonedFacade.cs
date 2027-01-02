using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	internal static class AbandonedFacade
	{
		public static void Apply(Building building)
		{
			var facade = building.Facade;
			var grey = Resources.Load<Material>("Abandoned/Grey");
			foreach (var part in facade.GetComponentsInChildren<SpriteRenderer>())
				part.sharedMaterial = grey;
			StandStill(building);

			var openings = building.Openings;
			if (openings == null)
				return;
			openings.Close();
			if (openings.Map.BoardArt == null)
				return;

			var damage = new GameObject("Boarded windows").AddComponent<SpriteRenderer>();
			damage.transform.SetParent(facade.transform, false);
			damage.gameObject.layer = facade.gameObject.layer;
			damage.sortingOrder = facade.sortingOrder + 3;
			damage.sprite = Resources.Load<Sprite>("Abandoned/" + openings.Map.BoardArt);
			var size = facade.sprite.bounds.size;
			var mask = damage.sprite.bounds.size;
			damage.transform.localScale = new Vector3(size.x / mask.x, size.y / mask.y, 1f);
			building.GetComponent<RowDepthStyle>().SetBaseColor(damage, Color.white);
		}

		static void StandStill(Building building)
		{
			foreach (var part in building.GetComponentsInChildren<MonoBehaviour>(true))
				if (part is PictureLoop or Ride or ExhibitDisplay)
					part.enabled = false;
		}
	}
}
