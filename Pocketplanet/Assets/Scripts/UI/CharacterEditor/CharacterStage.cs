using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

/// <summary>The sky and the little hill the person stands on.</summary>
internal sealed class CharacterStage
{
	static readonly Color Sky = new Color32(128, 196, 228, 255);
	static readonly Color Cloud = new Color32(240, 250, 255, 255);
	static readonly Color Grass = new Color32(126, 200, 98, 255);
	static readonly Color GrassShade = new Color32(92, 166, 82, 255);
	static readonly Color Earth = new Color32(150, 104, 70, 255);
	static readonly string[] CloudRows = { "....####......", "..########.##.", "##############", ".############." };
	static Sprite hill;
	static Sprite cloud;

	const float EarthDepth = 2000;

	readonly RectTransform ground;
	readonly RectTransform earth;
	readonly RectTransform[] clouds = new RectTransform[3];

	public CharacterStage(Transform canvas, Transform stage)
	{
		var sky = Panel(canvas, "Sky", 0, 0, 0, 0, Sky);
		sky.rectTransform.anchorMin = Vector2.zero;
		sky.rectTransform.anchorMax = Vector2.one;
		sky.raycastTarget = true;
		sky.transform.SetAsFirstSibling();
		if (cloud == null)
			cloud = HudFrame.Draw(14, 4, (x, y) => CloudRows[3 - y][x] == '#' ? Cloud : Color.clear);
		if (hill == null)
			hill = HudFrame.Draw(96, 24, Hill);
		for (int i = 0; i < clouds.Length; i++)
			clouds[i] = Panel(stage, "Cloud", 0, 0, 14 * (14 - 3 * i), 4 * (14 - 3 * i), Color.white, cloud).rectTransform;
		ground = Panel(stage, "Hill", 0, 0, 0, 0, Color.white, hill).rectTransform;
		earth = Panel(stage, "Earth", 0, 0, 0, 0, Earth).rectTransform;
	}

	static Color Hill(int x, int y)
	{
		float across = (x - 47.5f) / 48;
		int top = Mathf.RoundToInt(23 - 11 * across * across);
		return y > top ? Color.clear : y > top - 3 ? Grass : y > top - 5 ? GrassShade : Earth;
	}

	/// <summary>Puts the top of the hill under the feet.</summary>
	public void Place(Vector2 feet, float width)
	{
		float height = width / 4;
		ground.sizeDelta = new Vector2(width, height);
		ground.anchoredPosition = feet + Vector2.down * (height / 2 - 12);
		earth.sizeDelta = new Vector2(width * 3, EarthDepth);
		earth.anchoredPosition = feet + Vector2.down * (height - 13 + EarthDepth / 2);
		clouds[0].anchoredPosition = feet + new Vector2(-width * .3f, width * .5f);
		clouds[1].anchoredPosition = feet + new Vector2(width * .33f, width * .42f);
		clouds[2].anchoredPosition = feet + new Vector2(width * .28f, width * .18f);
	}
}
