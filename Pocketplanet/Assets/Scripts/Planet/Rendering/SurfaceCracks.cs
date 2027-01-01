using System.Threading.Tasks;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Gives the planet's face the same cracks as the ground below it, so they line up when the view goes underground.</summary>
    public sealed class SurfaceCracks : MonoBehaviour
    {
        PlanetView view;
        Task<byte[]> tracing;
        Texture2D texture;

        void Start()
        {
            view = PlanetHost.Active != null ? PlanetHost.Active.GetComponentInChildren<PlanetView>() : null;
            if (view == null)
                return;
            var planet = PlanetHost.Active.Planet;
            tracing = Task.Run(() => SurfaceCrackMap.Trace(SubsoilPattern.OfPlanet(), planet.Frame.Radius, position => IsLand(planet, position)));
        }

        static bool IsLand(IPlanet planet, Vector2 position) =>
            planet.BlockMap.TryGetBlock(position, out int x, out int y) && planet.Biomes.IsLand(planet.BlockMap[x, y]);

        void Update()
        {
            if (tracing == null || !tracing.IsCompleted)
                return;
            var traced = tracing;
            tracing = null;
            Show(traced.Result);
        }

        void Show(byte[] cracks)
        {
            texture = new Texture2D(SubsoilPattern.PlanetSize, SubsoilPattern.PlanetSize, TextureFormat.R8, false, true)
            {
                filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "SurfaceCracks"
            };
            texture.SetPixelData(cracks, 0);
            texture.Apply(false, true);
            view.ShowCracks(texture);
        }

        void OnDestroy() => Destroy(texture);
    }
}
