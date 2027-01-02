using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    // Snow on the roof and the window sills of a building, for as long as it stands in a snow zone.
    [DisallowMultipleComponent]
    internal sealed class RoofSnow : MonoBehaviour
    {
        SpriteRenderer facade;
        IPlanet planet;
        SnowMesh snow;
        Sprite art;
        Color tint;
        Vector3 place;
        bool looked;

        public bool Lies { get; private set; }

        public static void Follow(Building building)
        {
            var facade = building.Facade;
            if (facade == null || PlanetHost.Active == null)
                return;
            var snow = building.gameObject.AddComponent<RoofSnow>();
            snow.facade = facade;
            snow.planet = PlanetHost.Active.Planet;
        }

        void LateUpdate()
        {
            if (!looked || transform.position != place)
                LookAround();
            if (Lies && facade.sprite != null && (facade.sprite != art || facade.color != tint))
                Draw();
        }

        void LookAround()
        {
            looked = true;
            place = transform.position;
            Lies = ColdAir.IsSnowy(planet, planet.Frame.ToCoord(place).Arc);
            if (snow != null)
                snow.gameObject.SetActive(Lies);
        }

        void Draw()
        {
            art = facade.sprite;
            tint = facade.color;
            if (snow == null)
                snow = SnowMesh.Create(facade);
            snow.Cover(art, FacadeMap.For(art.name)?.Windows, tint);
        }
    }
}
