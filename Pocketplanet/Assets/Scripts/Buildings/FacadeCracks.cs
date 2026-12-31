using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    internal sealed class FacadeCracks : MonoBehaviour
    {
        static readonly Color32 Shadow = new(25, 21, 33, 190);

        Building building;
        SpriteRenderer facade;
        EffectMesh mesh;
        Sprite art;
        CrackPattern pattern;
        DamageStage shown;

        public static FacadeCracks Follow(Building building)
        {
            var facade = building.Facade;
            var mesh = EffectMesh.Create(facade.transform, "Cracks", facade.sortingOrder + 1);
            mesh.gameObject.layer = facade.gameObject.layer;
            var cracks = mesh.gameObject.AddComponent<FacadeCracks>();
            cracks.building = building;
            cracks.facade = facade;
            cracks.mesh = mesh;
            return cracks;
        }

        void LateUpdate()
        {
            var stage = BuildingDamage.StageOf(building);
            if (stage == shown && facade.sprite == art)
                return;
            if (facade.sprite != art)
                Fit();
            shown = stage;
            Draw();
        }

        void Fit()
        {
            art = facade.sprite;
            var bounds = facade.localBounds;
            transform.localPosition = bounds.min;
            var map = FacadeMap.For(art.name);
            pattern = map == null ? null : CrackPattern.Create(map, bounds.size, Seed());
        }

        int Seed()
        {
            var plot = Vector2Int.RoundToInt(building.transform.position * 1000);
            return plot.x * 397 ^ plot.y;
        }

        void Draw()
        {
            if (pattern != null)
                foreach (var cell in pattern.Cells(shown))
                    mesh.Block(cell.center, cell.width, cell.height, Shadow);
            mesh.Present();
        }
    }
}
