using System.Linq;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Shows at the windows how happy the people of a building are: flower boxes when they are, closed shutters when they are not.</summary>
	[DisallowMultipleComponent]
	internal sealed class WindowMood : MonoBehaviour
	{
		// In front of the glass, which is drawn in the same order.
		const float InFrontOfGlass = -.012f;
		const float CheckSeconds = 2;
		const float HappiestFrom = 60;
		const float AllClosedBelow = -80;
		const float BoardedBelow = -60;
		// A short chat moves happiness by less than this, and nobody opens and closes shutters for that.
		const float SmallestChange = 5;

		Building building;
		SpriteRenderer facade;
		EffectMesh mesh;
		Sprite art;
		Color tint;
		Rect[] windows = System.Array.Empty<Rect>();
		float? shown;
		float nextCheck;
		int seed;
		int closed;
		WealthLevel? trim;

		public static void Follow(Building building)
		{
			var facade = building.Facade;
			if (building is AlienShip || facade == null || facade.sprite == null || FacadeMap.For(facade.sprite.name) == null && building is not TimeMachine)
				return;
			var mood = building.gameObject.AddComponent<WindowMood>();
			mood.building = building;
			mood.facade = facade;
			mood.seed = Vector2Int.RoundToInt(building.transform.position * 1000).GetHashCode();
			mood.mesh = EffectMesh.Create(facade.transform, "Window mood", facade.sortingOrder + 1);
			mood.mesh.gameObject.layer = facade.gameObject.layer;
			mood.mesh.transform.localPosition = Vector3.forward * InFrontOfGlass;
			mood.mesh.GetComponent<MeshRenderer>().sortingLayerID = facade.sortingLayerID;
		}

		/// <summary>Whether someone could look out of this window of the FacadeMap.</summary>
		public bool IsOpen(Rect window)
		{
			int place = System.Array.IndexOf(windows, window);
			return place < 0 || place >= closed;
		}

		void LateUpdate()
		{
			if (building.IsAbandoned)
			{
				Destroy(mesh.gameObject);
				closed = 0;
				enabled = false;
				return;
			}
			bool repaint = facade.sprite != art || facade.color != tint;
			if (Time.time >= nextCheck)
			{
				nextCheck = Time.time + CheckSeconds;
				repaint |= Notice();
				if (building is TimeMachine && trim != building.Wealth.Level)
				{
					trim = building.Wealth.Level;
					repaint = true;
				}
			}
			if (repaint)
				Paint();
		}

		bool Notice()
		{
			float now = Happiness();
			if (shown is { } before && Mathf.Abs(now - before) < SmallestChange)
				return false;
			shown = now;
			return true;
		}

		// Nobody lives in a shop or a station, so those feel like the city does.
		float Happiness() => building is Building_Normal_Residence
			? BuildingMood.Of(building) ?? 0
			: GameHandler.Instance.Mood.Average;

		void Paint()
		{
			if (facade.sprite != art)
				Fit();
			tint = facade.color;
			float mood = shown ?? 0;
			closed = Share(-CityScale.Look(mood, HappiestFrom) / -CityScale.Look(AllClosedBelow, HappiestFrom));
			int flowering = Share(CityScale.Look(mood, HappiestFrom));
			var dressing = new WindowDressing(mesh, art.bounds.min, tint, seed);
			for (int i = 0; i < closed; i++)
				dressing.Shutters(windows[i], mood < BoardedBelow && i % 2 == 0);
			for (int i = 0; i < flowering; i++)
				dressing.FlowerBox(windows[i]);
			if (windows.Length == 0)
				dressing.Entrance(art.bounds.size, CityScale.Look(mood, HappiestFrom), trim);
			mesh.Present();
		}

		void Fit()
		{
			art = facade.sprite;
			var random = new System.Random(seed);
			windows = FacadeMap.For(art.name)?.Windows.OrderBy(_ => random.Next()).ToArray() ?? System.Array.Empty<Rect>();
		}

		int Share(float share) => Mathf.CeilToInt(Mathf.Clamp01(share) * windows.Length);
	}
}
