using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace PocketPlanet.Planet
{
    public sealed class EffectMesh : MonoBehaviour
    {
        readonly List<Vector3> vertices = new();
        readonly List<Color32> colors = new();
        readonly List<int> indices = new();
        Mesh mesh;

        public static EffectMesh Create(Transform parent, string label, int order)
        {
            var node = new GameObject(label);
            node.transform.SetParent(parent, false);
            var effect = node.AddComponent<EffectMesh>();
            effect.mesh = new Mesh { name = label };
            effect.mesh.MarkDynamic();
            node.AddComponent<MeshFilter>().sharedMesh = effect.mesh;
            var renderer = node.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = Resources.Load<Material>("BlockEffects");
            renderer.sortingOrder = order;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return effect;
        }

        public void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color32 color)
        {
            int start = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            vertices.Add(d);
            for (int i = 0; i < 4; i++)
                colors.Add(color);
            indices.Add(start);
            indices.Add(start + 1);
            indices.Add(start + 2);
            indices.Add(start);
            indices.Add(start + 2);
            indices.Add(start + 3);
        }

        public void Block(Vector2 center, float width, float height, Color32 color)
        {
            var x = Vector2.right * (width * .5f);
            var y = Vector2.up * (height * .5f);
            Quad(center - x - y, center + x - y, center + x + y, center - x + y, color);
        }

        /// <summary>A round light that fades out towards its edge.</summary>
        public void Glow(Vector2 center, float radius, Color32 color)
        {
            const int Corners = 24;
            int middle = vertices.Count;
            vertices.Add(center);
            colors.Add(color);
            color.a = 0;
            for (int i = 0; i < Corners; i++)
            {
                float angle = i * 2f * Mathf.PI / Corners;
                vertices.Add(center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
                colors.Add(color);
                indices.Add(middle);
                indices.Add(middle + 1 + i);
                indices.Add(middle + 1 + (i + 1) % Corners);
            }
        }

        public void Present()
        {
            mesh.Clear();
            if (vertices.Count == 0)
                return;
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(indices, 0);
            vertices.Clear();
            colors.Clear();
            indices.Clear();
        }

        void OnDestroy()
        {
            if (Application.isPlaying)
                Destroy(mesh);
            else
                DestroyImmediate(mesh);
        }
    }
}
