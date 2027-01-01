using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Buildings
{
    // Draws pieces of a facade's picture in another shape than they were painted in.
    internal sealed class PictureMesh : MonoBehaviour
    {
        static readonly int Picture = Shader.PropertyToID("_MainTex");

        readonly List<Vector3> corners = new();
        readonly List<Vector2> places = new();
        readonly List<Color> colors = new();
        readonly List<int> triangles = new();
        MeshRenderer skin;
        Mesh mesh;
        Sprite art;

        public static PictureMesh Create(SpriteRenderer facade, string label, Material material, int order)
        {
            var piece = new GameObject(label) { layer = facade.gameObject.layer }.AddComponent<PictureMesh>();
            piece.transform.SetParent(facade.transform, false);
            piece.mesh = new Mesh { name = label };
            piece.mesh.MarkDynamic();
            piece.gameObject.AddComponent<MeshFilter>().sharedMesh = piece.mesh;
            piece.skin = piece.gameObject.AddComponent<MeshRenderer>();
            piece.skin.sharedMaterial = material;
            piece.skin.sortingLayerID = facade.sortingLayerID;
            piece.skin.sortingOrder = order;
            piece.skin.shadowCastingMode = ShadowCastingMode.Off;
            piece.skin.receiveShadows = false;
            return piece;
        }

        public void Use(Sprite picture)
        {
            if (art == picture)
                return;
            art = picture;
            var block = new MaterialPropertyBlock();
            block.SetTexture(Picture, art.texture);
            skin.SetPropertyBlock(block);
        }

        /// <summary>Source and shape are measured from the bottom left of the facade.</summary>
        public void Add(Rect source, LeafShape shape, Color tint)
        {
            int first = corners.Count;
            Corner(source.xMin, source.yMin, shape, tint);
            Corner(source.xMin, source.yMax, shape, tint);
            Corner(source.xMax, source.yMax, shape, tint);
            Corner(source.xMax, source.yMin, shape, tint);
            foreach (int corner in new[] { 0, 1, 2, 0, 2, 3 })
                triangles.Add(first + corner);
        }

        void Corner(float x, float y, LeafShape shape, Color tint)
        {
            var bounds = art.bounds;
            corners.Add((Vector2)bounds.min + shape.Place(new Vector2(x, y)));
            var pixel = art.rect.position + Vector2.Scale(art.rect.size, new Vector2(x / bounds.size.x, y / bounds.size.y));
            places.Add(new Vector2(pixel.x / art.texture.width, pixel.y / art.texture.height));
            colors.Add(tint);
        }

        public void Present()
        {
            mesh.Clear();
            mesh.SetVertices(corners);
            mesh.SetUVs(0, places);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            corners.Clear();
            places.Clear();
            colors.Clear();
            triangles.Clear();
        }

        void OnDestroy() => Destroy(mesh);
    }
}
