using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Buildings
{
    // Redraws the glass of a facade from the facade's own picture. The shader swaps the painted colours for lit or dark ones.
    internal sealed class GlassMesh : MonoBehaviour
    {
        static readonly int Picture = Shader.PropertyToID("_MainTex");

        readonly List<Vector3> corners = new();
        readonly List<Vector2> places = new();
        readonly List<int> triangles = new();
        readonly List<Color> colors = new();
        MeshRenderer skin;
        Mesh mesh;

        public static GlassMesh Create(SpriteRenderer facade)
        {
            var glass = new GameObject("Window lights") { layer = facade.gameObject.layer }.AddComponent<GlassMesh>();
            glass.transform.SetParent(facade.transform, false);
            glass.mesh = new Mesh { name = "Window lights" };
            glass.gameObject.AddComponent<MeshFilter>().sharedMesh = glass.mesh;
            glass.skin = glass.gameObject.AddComponent<MeshRenderer>();
            glass.skin.sharedMaterial = Resources.Load<Material>("WindowGlass");
            glass.skin.sortingLayerID = facade.sortingLayerID;
            glass.skin.sortingOrder = facade.sortingOrder + 1;
            glass.skin.shadowCastingMode = ShadowCastingMode.Off;
            glass.skin.receiveShadows = false;
            return glass;
        }

        public void Cut(Sprite art, IReadOnlyList<Rect> panes)
        {
            corners.Clear();
            places.Clear();
            triangles.Clear();
            foreach (var pane in panes)
                Add(art, pane);
            mesh.Clear();
            mesh.SetVertices(corners);
            mesh.SetUVs(0, places);
            mesh.SetTriangles(triangles, 0);

            var picture = new MaterialPropertyBlock();
            picture.SetTexture(Picture, art.texture);
            skin.SetPropertyBlock(picture);
        }

        void Add(Sprite art, Rect pane)
        {
            int first = corners.Count;
            Corner(art, pane.xMin, pane.yMin);
            Corner(art, pane.xMin, pane.yMax);
            Corner(art, pane.xMax, pane.yMax);
            Corner(art, pane.xMax, pane.yMin);
            triangles.Add(first);
            triangles.Add(first + 1);
            triangles.Add(first + 2);
            triangles.Add(first);
            triangles.Add(first + 2);
            triangles.Add(first + 3);
        }

        void Corner(Sprite art, float x, float y)
        {
            var bounds = art.bounds;
            corners.Add(bounds.min + new Vector3(x, y));
            var pixel = art.rect.position + Vector2.Scale(art.rect.size, new Vector2(x / bounds.size.x, y / bounds.size.y));
            places.Add(new Vector2(pixel.x / art.texture.width, pixel.y / art.texture.height));
        }

        /// <summary>The alpha of a corner tells the shader whether its window is lit.</summary>
        public void Paint(IReadOnlyList<bool> lit, Color tint)
        {
            colors.Clear();
            for (int i = 0; i < lit.Count; i++)
            {
                tint.a = lit[i] ? 1f : 0f;
                for (int corner = 0; corner < 4; corner++)
                    colors.Add(tint);
            }
            mesh.SetColors(colors);
        }

        void OnDestroy() => Destroy(mesh);
    }
}
