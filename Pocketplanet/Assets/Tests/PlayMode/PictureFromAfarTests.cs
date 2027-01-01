#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	/// <summary>Trees and mountains share a material. Each of them must still be drawn with its own picture.</summary>
	[Category("NeedsGraphics")]
	public class PictureFromAfarTests : TownTest
	{
		const int Width = 480, Height = 240;
		static readonly float[] Zooms = { 1.5f, 3f, 6f, 10f, 16f };

		Camera eye;
		Texture2D shot;

		[UnityTest]
		public IEnumerator AMountainNeverLooksLikeATree_AlsoAfterPlayingAgain()
		{
			// Unity only mixed the pictures up from the second time the planet was loaded and drawn.
			for (int visit = 0; visit < 2; visit++)
			{
				yield return TestTown.Load();
				yield return new WaitForSeconds(.5f);
				OpenEye();
				yield return LookAtMountains();
				CloseEye();
			}
		}

		IEnumerator LookAtMountains()
		{
			var mountains = Object.FindAnyObjectByType<MountainView>().GetComponentsInChildren<SpriteRenderer>()
				.Where(part => part.sharedMaterial == Foliage.Material).ToArray();
			Assert.IsNotEmpty(mountains);
			foreach (var mountain in mountains)
				foreach (float zoom in Zooms)
				{
					LookAt(mountain, zoom);
					yield return null;
					Assert.Less(GreenShare(mountain, zoom), .4f, $"{mountain.sprite.name} at zoom {zoom}");
				}
		}

		[TearDown]
		public void CloseEye()
		{
			if (eye == null)
				return;
			eye.targetTexture.Release();
			Object.Destroy(eye.gameObject);
			Object.Destroy(shot);
		}

		void OpenEye()
		{
			eye = new GameObject("Eye").AddComponent<Camera>();
			eye.CopyFrom(Camera.main);
			eye.targetTexture = new RenderTexture(Width, Height, 24);
			eye.aspect = (float)Width / Height;
			shot = new Texture2D(Width, Height, TextureFormat.RGB24, false);
		}

		void LookAt(SpriteRenderer mountain, float zoom)
		{
			Vector2 middle = mountain.bounds.center;
			eye.orthographicSize = zoom;
			eye.transform.SetPositionAndRotation((Vector3)middle + Vector3.back * 15f, Quaternion.FromToRotation(Vector3.up, middle));
		}

		float GreenShare(SpriteRenderer mountain, float zoom)
		{
			eye.Render();
			RenderTexture.active = eye.targetTexture;
			shot.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
			RenderTexture.active = null;
			int reach = Mathf.Max(2, Mathf.RoundToInt(.25f / zoom * Height));
			var middle = shot.GetPixels(Width / 2 - reach, Height / 2 - reach, 2 * reach, 2 * reach);
			return middle.Count(IsGreen) / (float)middle.Length;
		}

		static bool IsGreen(Color color) => color.g > color.r + .1f && color.g > color.b + .1f;
	}
}
#endif
