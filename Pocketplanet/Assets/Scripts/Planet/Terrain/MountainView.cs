using UnityEngine;

namespace PocketPlanet.Planet
{
    public class MountainView : MonoBehaviour
    {
        // Shares its sorting order with the buildings in its row. The extra distance puts it behind what is built on it.
        const float BehindBuildings = 0.05f;

        [SerializeField] Sprite[] sprites = new Sprite[0];
        [SerializeField, Tooltip("The same mountains without snow, for green land.")] Sprite[] greenSprites = new Sprite[0];
        [SerializeField] Sprite[] desertSprites = new Sprite[0];

        void Start()
        {
            if (PlanetHost.Active == null || sprites.Length == 0 || greenSprites.Length == 0)
                return;
            var planet = PlanetHost.Active.Planet;
            foreach (var mountain in planet.Surface.Mountains)
                Create(mountain, planet.Frame);
        }

        void Create(MountainFeature mountain, PlanetFrame frame)
        {
            var looks = mountain.Climate switch
            {
                MountainKind.Desert when desertSprites.Length > 0 => desertSprites,
                MountainKind.Snow => sprites,
                _ => greenSprites
            };
            var sprite = looks[mountain.Variant % looks.Length];
            var arc = mountain.Range.Center;
            var root = new GameObject(mountain.Id);
            root.transform.SetParent(transform, false);
            var sink = RimFit.SinkDepth(mountain.Range.Length, frame.Radius);
            root.transform.SetPositionAndRotation(frame.ToWorld(new PlanetCoord(arc, 0f)), frame.UprightRotation(arc));

            // The sunk part hides behind the planet, so it's added to the height to keep the peak where it belongs.
            var size = sprite.bounds.size;
            root.transform.position += Vector3.forward * BehindBuildings;
            root.transform.localScale = new Vector3(
                mountain.Range.Length / size.x,
                (mountain.Height + sink) / size.y,
                1f);

            var body = new GameObject("Sprite");
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0f, -sprite.bounds.min.y - sink / root.transform.localScale.y, 0f);
            var renderer = body.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = Foliage.Material;

            RowDepthStyle.Apply(root, mountain.Row, RowDepthKind.Building);
            if (mountain.Climate == MountainKind.Woodland)
                root.AddComponent<Volcano>().Awaken(mountain, renderer);
        }
    }
}
