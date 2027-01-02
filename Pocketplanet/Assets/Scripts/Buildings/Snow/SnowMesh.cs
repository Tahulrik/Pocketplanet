using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Buildings
{
    // One sheet over the whole facade, on which the shader finds the roof in the facade's own picture, and a strip on every sill.
    internal sealed class SnowMesh : MonoBehaviour
    {
        const float Block = 0.01f;
        const float AboveRoof = 4 * Block;
        const float SillHeight = 3 * Block;
        // Of two things in the same order the further one is drawn first, so signs stay in front of the snow.
        const float BehindSigns = 0.01f;
        const float OnRoof = 0f;
        const float OnSill = 1f;

        static readonly int Picture = Shader.PropertyToID("_MainTex");
        static readonly int PictureArea = Shader.PropertyToID("_PictureArea");
        static readonly int FacadeSize = Shader.PropertyToID("_FacadeSize");

        readonly List<Vector3> corners = new();
        readonly List<Vector3> places = new();
        readonly List<Color> colors = new();
        readonly List<int> triangles = new();
        MeshRenderer skin;
        Mesh mesh;

        public static SnowMesh Create(SpriteRenderer facade)
        {
            var snow = new GameObject("Snow") { layer = facade.gameObject.layer }.AddComponent<SnowMesh>();
            snow.transform.SetParent(facade.transform, false);
            snow.transform.localPosition = Vector3.forward * BehindSigns;
            snow.mesh = new Mesh { name = "Snow" };
            snow.gameObject.AddComponent<MeshFilter>().sharedMesh = snow.mesh;
            snow.skin = snow.gameObject.AddComponent<MeshRenderer>();
            snow.skin.sharedMaterial = Resources.Load<Material>("SnowCover");
            snow.skin.sortingLayerID = facade.sortingLayerID;
            snow.skin.sortingOrder = facade.sortingOrder + 1;
            snow.skin.shadowCastingMode = ShadowCastingMode.Off;
            snow.skin.receiveShadows = false;
            return snow;
        }

        public void Cover(Sprite art, IReadOnlyList<Rect> windows, Color tint)
        {
            corners.Clear();
            places.Clear();
            colors.Clear();
            triangles.Clear();
            var size = art.bounds.size;
            Add(art, new Rect(0, 0, size.x, size.y + AboveRoof), OnRoof, tint);
            if (windows != null)
                foreach (var window in windows)
                    Add(art, new Rect(window.x - Block, window.y - Block, window.width + 2 * Block, SillHeight), OnSill, tint);
            mesh.Clear();
            mesh.SetVertices(corners);
            mesh.SetUVs(0, places);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            Show(art, size);
        }

        void Show(Sprite art, Vector2 size)
        {
            var block = new MaterialPropertyBlock();
            var sheet = new Vector2(art.texture.width, art.texture.height);
            block.SetTexture(Picture, art.texture);
            block.SetVector(PictureArea, new Vector4(art.rect.x / sheet.x, art.rect.y / sheet.y,
                art.rect.width / sheet.x, art.rect.height / sheet.y));
            block.SetVector(FacadeSize, size);
            skin.SetPropertyBlock(block);
        }

        void Add(Sprite art, Rect area, float kind, Color tint)
        {
            int first = corners.Count;
            Corner(art, area.xMin, area.yMin, 0, kind, tint);
            Corner(art, area.xMin, area.yMax, area.height, kind, tint);
            Corner(art, area.xMax, area.yMax, area.height, kind, tint);
            Corner(art, area.xMax, area.yMin, 0, kind, tint);
            triangles.Add(first);
            triangles.Add(first + 1);
            triangles.Add(first + 2);
            triangles.Add(first);
            triangles.Add(first + 2);
            triangles.Add(first + 3);
        }

        void Corner(Sprite art, float x, float y, float aboveSill, float kind, Color tint)
        {
            corners.Add((Vector2)art.bounds.min + new Vector2(x, y));
            places.Add(new Vector3(x, kind == OnSill ? aboveSill : y, kind));
            colors.Add(tint);
        }

        void OnDestroy() => Destroy(mesh);
    }
}
