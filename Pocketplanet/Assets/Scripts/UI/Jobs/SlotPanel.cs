using System;
using System.Collections.Generic;
using Buildings;
using Citizens.Jobs;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

/// <summary>The work slots in the pop-up of a room: who works now, who comes next, and how important each slot is.</summary>
internal sealed class SlotPanel
{
	const float Width = 616;
	const float HoleHeight = 112;
	const float WidestHole = 100;
	const float Gap = 4;
	const float Space = 14;
	const float OptionWidth = 170;
	const float OptionHeight = 74;
	const int MostBesideOptions = 5;
	const float Interval = .2f;
	static readonly (SlotRule rule, string label)[] Options = { (SlotRule.First, "First"), (SlotRule.Last, "Last"), (SlotRule.Closed, "Closed") };
	readonly RectTransform root;
	readonly float top;
	readonly Building house;
	readonly Action changed;
	readonly List<(SlotView now, SlotView next)> slots = new();
	readonly List<Image> options = new();
	int chosen;
	float nextCheck;

	public SlotPanel(Transform parent, Building house, float top, Action changed)
	{
		this.house = house;
		this.changed = changed;
		this.top = top;
		root = OverlayFactory.CreateRect(parent, "Work slots");
		root.gameObject.SetActive(false);
	}

	/// <summary>The service the city would lose by closing the chosen slot, while the player is asked about it.</summary>
	public UtilityKind? Risk { get; private set; }
	public float Height { get; private set; }
	bool IsShown => root.gameObject.activeSelf;
	JobPost Chosen => house.Staff.Posts[chosen];
	int Count => Workplaces.HasSlots(house) ? house.Staff.Posts.Count : 0;

	/// <param name="lower">How far below its usual place, when something else is above it.</param>
	public void Show(bool shown, float lower = 0)
	{
		if (!shown || !IsShown)
			Risk = null;
		root.gameObject.SetActive(shown && Count > 0);
		root.anchoredPosition = Vector2.up * (top - lower);
		if (!IsShown)
		{
			Height = 0;
			return;
		}
		if (slots.Count != Count)
			Build();
		Refresh();
	}

	public void Update()
	{
		if (!IsShown || Time.unscaledTime < nextCheck)
			return;
		nextCheck = Time.unscaledTime + Interval;
		if (slots.Count != Count)
			changed();
		else
			Refresh();
	}

	void Refresh()
	{
		for (int i = 0; i < slots.Count; i++)
		{
			slots[i].now.Refresh();
			slots[i].next.Refresh();
			slots[i].now.Choose(i == chosen);
			slots[i].next.Choose(i == chosen);
		}
		for (int i = 0; i < Options.Length; i++)
			options[i].sprite = Chosen.Rule == Options[i].rule ? HudFrame.Selected : HudFrame.Light;
	}

	void Build()
	{
		foreach (Transform child in root)
			UnityEngine.Object.Destroy(child.gameObject);
		slots.Clear();
		options.Clear();
		chosen = Mathf.Min(chosen, Count - 1);
		bool beside = Count <= MostBesideOptions;
		float free = Width - (beside ? OptionWidth + Space : 0);
		float hole = Mathf.Min(WidestHole, free / Count - Gap);
		float holes = Count * (hole + Gap) - Gap;
		float left = -(holes + (beside ? Space + OptionWidth : 0)) / 2;
		for (int i = 0; i < Count; i++)
			AddSlot(i, left + i * (hole + Gap), hole);
		float rows = 2 * HoleHeight + Gap;
		for (int i = 0; i < Options.Length; i++)
			AddOption(Options[i].rule, Options[i].label, beside
				? new Vector2(left + holes + Space + OptionWidth / 2, -OptionHeight / 2 - i * (rows - OptionHeight) / (Options.Length - 1))
				: new Vector2((i - 1) * (OptionWidth + Space), -rows - Space - OptionHeight / 2));
		Height = rows + 2 * Space + (beside ? 0 : OptionHeight + Space);
	}

	void AddSlot(int index, float left, float width)
	{
		var post = house.Staff.Posts[index];
		SlotView View(Shift shift, float bottom) =>
			new(root, new SlotPlace(post, shift), new Rect(left, bottom, width, HoleHeight), () => Choose(index));
		slots.Add((View(Shift.Now, -HoleHeight), View(Shift.Next, -2 * HoleHeight - Gap)));
	}

	void AddOption(SlotRule rule, string label, Vector2 at)
	{
		var button = Frame(root, label, at.x, at.y, OptionWidth, OptionHeight, HudFrame.Light, 5);
		Panel(button.transform, "Mark", 32 - OptionWidth / 2, 4, 36, 36, Color.white, SlotMarks.Of(rule)).preserveAspect = true;
		Label(button.transform, label, 28, Ink, 4).rectTransform.offsetMin += Vector2.right * 42;
		Click(button, () => Press(rule));
		options.Add(button);
	}

	void Choose(int index)
	{
		if (index >= Count)
			return;
		chosen = index;
		Risk = null;
		changed();
	}

	public void CloseAnyway() => Press(SlotRule.Closed);

	/// <summary>Takes back the question about closing a slot. False if there is none.</summary>
	public bool Cancel()
	{
		if (Risk == null)
			return false;
		Risk = null;
		changed();
		return true;
	}

	// Pressing the option that is on turns it off again.
	void Press(SlotRule rule)
	{
		if (chosen >= Count)
			return;
		var next = Chosen.Rule == rule ? SlotRule.Automatic : rule;
		var risk = next == SlotRule.Closed && Risk == null ? SupplyRisk.OfClosing(Chosen) : null;
		if (risk == null)
		{
			Chosen.SetRule(next);
			CityAudio.Current?.Feedback(CityCue.Accept);
		}
		Risk = risk;
		changed();
	}
}
