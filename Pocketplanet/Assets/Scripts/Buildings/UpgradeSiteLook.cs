using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Buildings
{
    // Work on a building that is already there is green. The animator keeps choosing the blue pictures of new construction,
    // so each one is swapped for the green picture of the same name.
    internal sealed class UpgradeSiteLook : MonoBehaviour
    {
        const string Folder = "UpgradeSites/";

        readonly Dictionary<Sprite, Sprite> greenOf = new();
        SpriteRenderer picture;
        Sprite[] greens;

        public static void Dress(Building_ConstructionSite site)
        {
            var look = site.gameObject.AddComponent<UpgradeSiteLook>();
            look.picture = site.GetComponentInChildren<SpriteRenderer>();
            look.greens = Resources.LoadAll<Sprite>(Folder + look.picture.sprite.texture.name);
            look.LateUpdate();
        }

        void LateUpdate()
        {
            var shown = picture.sprite;
            if (shown == null)
                return;
            if (!greenOf.TryGetValue(shown, out var green))
            {
                green = greens.FirstOrDefault(sprite => sprite.name == shown.name) ?? shown;
                greenOf[shown] = green;
                greenOf[green] = green;
            }
            if (green != shown)
                picture.sprite = green;
        }
    }
}
