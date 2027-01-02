using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    // Chooses what stands on a roof: a chimney on homes, a flag on public buildings and the bank, a radar on the military base,
    // and the plumes over painted chimneys.
    internal static class Rooftop
    {
        const float ChimneyPosition = 0.76f;

        static readonly Color FireRed = new Color32(226, 72, 60, 255);
        static readonly Color HospitalGreen = new Color32(64, 180, 150, 255);
        static readonly Color PoliceBlue = new Color32(66, 118, 214, 255);
        static readonly Color BankGold = new Color32(255, 190, 60, 255);

        public static GameObject Furnish(Building building, SpriteRenderer wall)
        {
            if (building is Building_Normal_Residence)
                return Raise<Chimney>(building, wall, ChimneyPosition).gameObject;
            if (SmokeStacks.AreOn(wall.sprite))
                return Raise<SmokeStacks>(building, wall, 0f).gameObject;
            if (building is Building_PublicService_MilitaryBase)
                return Raise<RadarDish>(building, wall, 0.5f).gameObject;
            if (FlagColor(building) is not { } color)
                return null;
            float across = building is Building_PublicService_FireDepartment ? .134f / wall.sprite.bounds.size.x : .5f;
            var flag = Raise<RoofFlag>(building, wall, across);
            flag.Paint(color);
            return flag.gameObject;
        }

        static Color? FlagColor(Building building) => building switch
        {
            Building_PublicService_FireDepartment => FireRed,
            Building_PublicService_Hospital => HospitalGreen,
            Building_PublicService_PoliceStation => PoliceBlue,
            Building_Normal_Service_Bank => BankGold,
            _ => null
        };

        static T Raise<T>(Building building, SpriteRenderer wall, float across) where T : RooftopPiece
        {
            var piece = new GameObject(typeof(T).Name).AddComponent<T>();
            piece.gameObject.layer = wall.gameObject.layer;
            piece.transform.SetParent(wall.transform.parent, false);
            var bounds = wall.sprite.bounds;
            var roof = new Vector3(Mathf.Lerp(bounds.min.x, bounds.max.x, across), bounds.max.y);
            piece.transform.localPosition = wall.transform.localPosition + Vector3.Scale(wall.transform.localScale, roof);
            piece.Build(building, wall, building.GetComponent<RowDepthStyle>());
            return piece;
        }
    }
}
