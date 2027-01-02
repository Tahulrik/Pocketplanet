using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Turns a construction site into a whole bridge that takes shape behind blue tarps.</summary>
	internal sealed class BridgeSite : MonoBehaviour, IShapedTarget
	{
		const float Faintest = .3f;

		Building_ConstructionSite site;
		SpriteRenderer picture;
		Sprite bridge;
		BridgeCurve curve;
		BridgeCover cover;

		public BridgeKind Kind { get; private set; }

		public static void Dress(Building_ConstructionSite site)
		{
			var planet = PlanetHost.Active.Planet;
			if (Seas.Near(planet.Surface.Profile, planet.Frame.ToCoord(site.transform.position).Arc) is not { } sea)
				return;
			var look = site.gameObject.AddComponent<BridgeSite>();
			look.site = site;
			look.curve = BridgeCurve.Across(sea);
			look.Kind = site.PlannedLook ?? BridgeKinds.TakeUpcoming();
			look.bridge = BridgeArt.Of(look.curve, look.Kind, false);
			look.picture = site.GetComponentInChildren<SpriteRenderer>();
			look.cover = BridgeCover.Raise(look.picture, look.curve, true);
			look.cover.CatchUp(site.BuildingProgress / site.buildingSpeed);
			look.LateUpdate();
		}

		public bool Covers(Vector2 worldPoint, float margin) =>
			BridgeDesign.Covers(curve, Kind, false, transform.InverseTransformPoint(worldPoint), margin);

		// The animator keeps choosing the pictures of an ordinary site.
		void LateUpdate()
		{
			picture.sprite = bridge;
			picture.transform.localPosition = Vector3.zero;
			picture.transform.localScale = Vector3.one;
			picture.color = new Color(1f, 1f, 1f, Mathf.Lerp(Faintest, 1f, site.Progress));
			if (site.Progress >= 1f && cover != null)
				cover.TakeDown(true);
		}
	}
}
