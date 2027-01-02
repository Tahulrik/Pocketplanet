using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace Buildings
{
	// A sheet over the walls of a facade, which the shader turns into dirt or gilding, with the details drawn on top of it.
	internal sealed class WealthSheet : MonoBehaviour
	{
		const float Block = .01f;
		// Of two things in the same order the further one is drawn first: this, then snow, then glass and signs.
		const float BehindSnow = .015f;
		const float Wall = 0;
		const float Detail = 1;
		const float Opening = 2;

		static readonly int Picture = Shader.PropertyToID("_MainTex");
		static readonly int PictureArea = Shader.PropertyToID("_PictureArea");
		static readonly int FacadeSize = Shader.PropertyToID("_FacadeSize");
		static readonly int Wealth = Shader.PropertyToID("_Wealth");
		static readonly int PlasterTop = Shader.PropertyToID("_PlasterTop");
		static readonly int Seed = Shader.PropertyToID("_Seed");

		readonly List<Vector3> corners = new();
		readonly List<Vector3> places = new();
		readonly List<Color> colors = new();
		readonly List<int> triangles = new();
		MeshRenderer skin;
		Mesh mesh;

		public static WealthSheet Create(SpriteRenderer facade)
		{
			var sheet = new GameObject("Wealth") { layer = facade.gameObject.layer }.AddComponent<WealthSheet>();
			sheet.transform.SetParent(facade.transform, false);
			sheet.transform.localPosition = Vector3.forward * BehindSnow;
			sheet.mesh = new Mesh { name = "Wealth" };
			sheet.gameObject.AddComponent<MeshFilter>().sharedMesh = sheet.mesh;
			sheet.skin = sheet.gameObject.AddComponent<MeshRenderer>();
			sheet.skin.sharedMaterial = Resources.Load<Material>("WealthFacade");
			sheet.skin.sortingLayerID = facade.sortingLayerID;
			sheet.skin.sortingOrder = facade.sortingOrder + 1;
			sheet.skin.shadowCastingMode = ShadowCastingMode.Off;
			sheet.skin.receiveShadows = false;
			return sheet;
		}

		public void Paint(Sprite art, FacadeDetails details, float wealth, float seed, Color tint)
		{
			corners.Clear();
			places.Clear();
			colors.Clear();
			triangles.Clear();
			Vector2 origin = art.bounds.min;
			Vector2 size = art.bounds.size;
			foreach (var piece in details.Walls)
				Add(origin, piece, Wall, tint);
			foreach (var opening in details.Openings)
				Add(origin, opening, Opening, tint);
			foreach (var detail in details.All)
				if (detail.IsShownAt(wealth))
					Add(origin, new Rect((Vector2)detail.Area.min * Block, (Vector2)detail.Area.size * Block), Detail, (Color)detail.Color * tint);
			mesh.Clear();
			mesh.SetVertices(corners);
			mesh.SetUVs(0, places);
			mesh.SetColors(colors);
			mesh.SetTriangles(triangles, 0);
			Describe(art, size, details.Openings.Max(opening => opening.yMax), wealth, seed);
		}

		void Describe(Sprite art, Vector2 size, float plasterTop, float wealth, float seed)
		{
			var block = new MaterialPropertyBlock();
			var picture = new Vector2(art.texture.width, art.texture.height);
			block.SetTexture(Picture, art.texture);
			block.SetVector(PictureArea, new Vector4(art.rect.x / picture.x, art.rect.y / picture.y,
				art.rect.width / picture.x, art.rect.height / picture.y));
			block.SetVector(FacadeSize, size);
			block.SetFloat(PlasterTop, plasterTop);
			block.SetFloat(Wealth, wealth);
			block.SetFloat(Seed, seed);
			skin.SetPropertyBlock(block);
		}

		void Add(Vector2 origin, Rect area, float kind, Color color)
		{
			int first = corners.Count;
			foreach (var corner in new[] { area.min, new Vector2(area.xMin, area.yMax), area.max, new Vector2(area.xMax, area.yMin) })
			{
				corners.Add(origin + corner);
				places.Add(new Vector3(corner.x, corner.y, kind));
				colors.Add(color);
			}
			foreach (int corner in new[] { 0, 1, 2, 0, 2, 3 })
				triangles.Add(first + corner);
		}

		void OnDestroy() => Destroy(mesh);
	}
}
