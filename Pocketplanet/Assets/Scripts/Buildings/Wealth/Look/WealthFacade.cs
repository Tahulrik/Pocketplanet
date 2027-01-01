using UnityEngine;

namespace Buildings
{
	/// <summary>Shows on the outside of a building how wealthy it is, from dirt and rubbish to flowers and gold.</summary>
	[DisallowMultipleComponent]
	internal sealed class WealthFacade : MonoBehaviour
	{
		const int Steps = 20;

		Building building;
		SpriteRenderer facade;
		WealthSheet sheet;
		FacadeDetails details;
		Sprite art;
		Color tint;
		int step = -1;
		int seed;

		public static void Follow(Building building)
		{
			var facade = building.Facade;
			if (facade == null || facade.sprite == null || FacadeMap.For(facade.sprite.name) == null)
				return;
			var look = building.gameObject.AddComponent<WealthFacade>();
			look.building = building;
			look.facade = facade;
			look.sheet = WealthSheet.Create(facade);
			look.seed = Mathf.Abs(Vector2Int.RoundToInt(building.transform.position * 1000).GetHashCode() % 1000);
		}

		void LateUpdate()
		{
			if (building.IsAbandoned)
			{
				Destroy(sheet.gameObject);
				enabled = false;
				return;
			}
			int next = Mathf.RoundToInt(building.Wealth.Value * Steps);
			if (next == step && facade.sprite == art && facade.color == tint)
				return;
			if (facade.sprite != art)
				Fit();
			step = next;
			tint = facade.color;
			sheet.Paint(art, details, (float)step / Steps, seed, tint);
		}

		void Fit()
		{
			art = facade.sprite;
			var map = FacadeMap.For(art.name);
			details = new FacadeDetails(art.bounds.size, map?.Door ?? default, map?.Windows ?? System.Array.Empty<Rect>(), seed);
		}
	}
}
