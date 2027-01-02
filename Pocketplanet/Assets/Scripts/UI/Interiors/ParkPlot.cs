using System;
using Buildings;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

internal sealed class ParkPlot
{
	readonly Image picture;
	readonly Text label;
	readonly Image sign;
	readonly Image star;
	readonly Text add;
	readonly float pan;
	Sprite[] frames;
	Exhibit exhibit;
	int shown;

	internal ParkPlot(Transform map, int slot, Action<int> select)
	{
		float x = slot % 2 == 0 ? -240 : 240;
		pan = x / 780;
		float y = 380 - slot / 2 * 380;
		var plot = Panel(map, "Plot " + (slot + 1), x, y, 416, 351, Color.clear);
		Click(plot, () => select(slot));
		picture = Panel(plot.transform, "Attraction", 0, 31, 336, 280, Color.white);
		picture.preserveAspect = true;
		add = Label(plot.transform, "+", 99, Ink, 30);
		sign = Frame(plot.transform, "Name", 0, -113, 388, 66, HudFrame.Dark, 4);
		label = Label(sign.transform, "", 25, Cream);
		star = Panel(plot.transform, "Shown in city", -161, 111, 63, 59, Color.white, BuildingIcons.Load("Attraction"));
		star.preserveAspect = true;
	}

	internal void Draw(ParkPlan plan, int index)
	{
		exhibit = plan[index];
		bool built = exhibit != Exhibit.Empty;
		bool locked = index >= plan.Count;
		add.enabled = !built && !locked;
		picture.enabled = built || locked;
		star.enabled = built && index < plan.Featured;
		sign.sprite = built ? HudFrame.Dark : locked ? HudFrame.Disabled : HudFrame.Selected;
		label.text = built ? $"{ExhibitArt.Title(exhibit)}  •  Rank {plan.Rank(index)}"
			: locked ? $"Level {index / 2 + 1}" : "+  Add attraction";
		label.color = built ? Cream : Ink;
		frames = built ? ExhibitArt.Load(exhibit) : null;
		picture.sprite = built ? frames[0] : locked ? Resources.Load<Sprite>("Parks/Locked") : null;
		picture.rectTransform.sizeDelta = built ? new Vector2(336, 280) : new Vector2(110, 110);
		picture.color = built ? Color.white : new Color(1, 1, 1, .85f);
		shown = -1;
	}

	internal void Animate(ParkBuilding park)
	{
		if (frames == null)
			return;
		int frame = ExhibitArt.Frame(exhibit);
		if (frame == shown)
			return;
		picture.sprite = frames[frame];
		if (shown >= 0)
			ParkAudio.Inside(park, exhibit, frame, pan);
		shown = frame;
	}
}
