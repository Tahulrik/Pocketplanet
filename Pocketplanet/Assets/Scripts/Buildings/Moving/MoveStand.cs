using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;

namespace Buildings
{
	/// <summary>The scaffolding at one end of a move: around the building that leaves, or on the plot that waits for it.</summary>
	internal sealed class MoveStand : MonoBehaviour, IWorkInProgress, IHarborSite
	{
		const float InFront = .01f;
		static readonly Color Faint = new(1f, 1f, 1f, .35f);

		SpriteRenderer picture;
		IWorkCover cover;
		bool isLeaving;

		BuildingMove move;

		public float Progress => move != null ? move.Progress : 1f;
		public float SecondsLeft => move != null ? move.SecondsLeft : 0f;
		public Building Building { get; private set; }
		bool IHarborSite.IsHarbor => Building is Harbor;
		public PlanetOccupant Plot { get; private set; }

		/// <summary>Around a building, which keeps its own plot until it leaves.</summary>
		public static MoveStand Around(Building building)
		{
			var stand = Create(building, "Moving away");
			stand.transform.rotation = building.transform.rotation;
			if (building.TryGetComponent<RowDepthStyle>(out var style))
				RowDepthStyle.Apply(stand.gameObject, style.Row, RowDepthKind.Scaffold);
			else
				stand.gameObject.AddComponent<SortingGroup>().sortingOrder = RowDepth.AcrossLayers;
			if (building is Bridge)
				RoadLayer.Attach(stand.gameObject);
			stand.picture.enabled = false;
			return stand;
		}

		/// <summary>For the plot it goes to. It still has to be settled there.</summary>
		public static MoveStand ForPlotOf(Building building)
		{
			var stand = Create(building, "Moving here");
			if (building.TryGetComponent<IShapesItsGround>(out _))
				stand.gameObject.AddComponent<ShapedGround>();
			if (building.TryGetComponent<IStandsAcrossLayers>(out _))
				stand.gameObject.AddComponent<AcrossLayers>();
			stand.Plot = PlanetOccupant.On(stand.gameObject, OccupantKind.ConstructionSite);
			return stand;
		}

		static MoveStand Create(Building building, string title)
		{
			var stand = new GameObject(title).AddComponent<MoveStand>();
			stand.Building = building;
			stand.gameObject.layer = building.gameObject.layer;
			stand.transform.position = building.transform.position + Vector3.back * InFront;
			var facade = building.Facade;
			stand.picture = new GameObject("Building").AddComponent<SpriteRenderer>();
			stand.picture.gameObject.layer = facade.gameObject.layer;
			stand.picture.transform.SetParent(stand.transform, false);
			stand.picture.sortingOrder = facade.sortingOrder;
			stand.picture.color = Faint;
			return stand;
		}

		public void Raise(BuildingMove work, PlacementResult plot, float seconds)
		{
			move = work;
			FacadePose.Of(Building.gameObject, Building.Facade).Put(picture);
			picture.sprite = Building.LookAt(plot);
			cover = Building.RaiseCoverOn(picture, plot);
			cover.CatchUp(seconds);
		}

		public void TakeDown(bool completed)
		{
			isLeaving = true;
			picture.enabled = false;
			Vacate();
			cover.TakeDown(completed);
		}

		void Vacate()
		{
			if (Plot == null)
				return;
			Plot.Release();
			var foundation = transform.Find(BuildingFoundation.ChildName);
			if (foundation != null)
				foundation.gameObject.SetActive(false);
		}

		void Update()
		{
			if (isLeaving && (Component)cover == null)
				Destroy(gameObject);
		}
	}
}
