#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	[Category("NeedsGraphics")]
	public class WindowOrderTests : TownTest
	{
		const int Side = 40;

		[UnityTest]
		public IEnumerator ALitWindow_StaysInTheLayerOfItsBuilding()
		{
			var sun = GameObject.Find("Sun").transform;
			sun.parent.RotateAround(Vector3.zero, Vector3.forward, Vector2.SignedAngle(sun.position, Home.transform.position) + 180);
			Time.timeScale = 1;
			yield return new WaitForSeconds(.4f);
			HideTheRestOfTheTown();
			var place = LitWindow();
			int layer = Home.GetComponent<SortingGroup>().sortingOrder;

			Assert.Greater(Share(place, c => c.r > c.b * 1.3f), .3f, "The light shows in front of the wall");
			foreach (bool grouped in new[] { false, true })
			{
				Assert.AreEqual(0f, Covered(place, layer - 1, grouped), .01f, $"Behind the building, grouped {grouped}");
				foreach (int order in new[] { layer + 1, 0, 3, 5 })
					Assert.AreEqual(1f, Covered(place, order, grouped), .01f, $"Passing in front at {order}, grouped {grouped}");
				Assert.That(Covered(place, layer, grouped), Is.EqualTo(0f).Within(.01f).Or.EqualTo(1f).Within(.01f),
					$"In the same layer the window goes with its wall, grouped {grouped}");
			}
		}

		// A mountain or another building may stand in front of the home.
		void HideTheRestOfTheTown()
		{
			foreach (var other in Object.FindObjectsByType<Renderer>())
				if (!other.transform.IsChildOf(Home.transform))
					other.enabled = false;
		}

		Vector3 LitWindow()
		{
			var lights = Home.GetComponent(GameType("Buildings.WindowLights"));
			int pane = Array.LastIndexOf(Get<bool[]>(lights, "lit"), true);
			Assert.GreaterOrEqual(pane, 0, "No window is lit");
			var glass = Get<Component>(lights, "glass");
			var corners = glass.GetComponent<MeshFilter>().sharedMesh.vertices;
			return glass.transform.TransformPoint((corners[pane * 4] + corners[pane * 4 + 2]) / 2);
		}

		static float Covered(Vector3 place, int order, bool grouped)
		{
			var block = new GameObject("Passer-by").AddComponent<SpriteRenderer>();
			block.sprite = SolidSprite.White;
			block.color = Color.magenta;
			block.transform.position = new Vector3(place.x, place.y);
			block.transform.localScale = Vector3.one * (.3f / block.sprite.bounds.size.x);
			if (grouped)
				block.gameObject.AddComponent<SortingGroup>().sortingOrder = order;
			else
				block.sortingOrder = order;
			SortingGroup.UpdateAllSortingGroups();
			float share = Share(place, c => c.g < .3f && c.r > .5f && c.b > .5f);
			Object.DestroyImmediate(block.gameObject);
			return share;
		}

		static float Share(Vector3 place, Func<Color, bool> match)
		{
			var camera = new GameObject("Close-up").AddComponent<Camera>();
			camera.CopyFrom(Camera.main);
			camera.transform.SetPositionAndRotation(new Vector3(place.x, place.y, -15), Quaternion.identity);
			camera.orthographicSize = .03f;
			var picture = new RenderTexture(Side, Side, 24);
			camera.targetTexture = picture;
			camera.Render();
			RenderTexture.active = picture;
			var pixels = new Texture2D(Side, Side, TextureFormat.RGB24, false);
			pixels.ReadPixels(new Rect(0, 0, Side, Side), 0, 0);
			RenderTexture.active = null;
			float share = pixels.GetPixels().Count(match) / (float)(Side * Side);
			Object.DestroyImmediate(camera.gameObject);
			Object.DestroyImmediate(picture);
			Object.DestroyImmediate(pixels);
			return share;
		}
	}
}
#endif
