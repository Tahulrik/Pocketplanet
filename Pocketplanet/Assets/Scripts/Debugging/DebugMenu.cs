using System;
using System.Collections.Generic;
using System.Linq;
using Buildings;
using Citizens.Jobs;
using UnityEngine;

public sealed class DebugMenu : MonoBehaviour
{
	const KeyCode Shortcut = KeyCode.F1;
	const int SortingOrder = 150;
	const float Edge = 20;
	const float Gap = 20;
	const float RowWidth = 760;
	static readonly Vector2 TabSize = new(150, 76);
	static readonly int[] HappinessLevels = { 0, 25, 50, 75, 100 };

	readonly List<IDebugRow> rows = new();
	Canvas canvas;
	CityHudLayout hud;
	RectTransform tab;
	RectTransform panel;

	void Start()
	{
		hud = FindAnyObjectByType<CityHudLayout>();
		canvas = OverlayFactory.CreateOverlay(transform, "Debug menu", SortingOrder);
		tab = new DebugButton(canvas.transform, "Debug", TabSize, Toggle).Rect;
		panel = CreatePanel();
		AddRows();
		StackRows();
		Show(false);
	}

	RectTransform CreatePanel()
	{
		var frame = OverlayFactory.CreateImage(canvas.transform, "Panel", null, Vector2.zero, Color.white);
		HudFrame.Apply(frame, HudFrame.Light, 6f);
		return frame.rectTransform;
	}

	void AddRows()
	{
		var game = GetComponent<GameHandler>();
		var wealth = GetComponent<WealthGrowth>();
		rows.Add(new DebugToggle(panel, "God mode", RowWidth, () => GodMode.Enabled, on => GodMode.Enabled = on));
		rows.Add(new DebugToggle(panel, "Unlimited funds", RowWidth, () => game.UnlimitedFunds, game.SetUnlimitedFunds));
		rows.Add(new DebugToggle(panel, "Buildings need staff", RowWidth,
			() => LabourMarket.StaffNeeded, on => LabourMarket.StaffNeeded = on));
		rows.Add(new DebugChoice<int>(panel, "Happiness", RowWidth,
			HappinessLevels.Select(level => (level.ToString(), level)).ToArray(),
			() => game.Mood.Fixed, level => game.Mood.Fixed = level));
		rows.Add(new DebugChoice<WealthLevel>(panel, "Wealth", RowWidth,
			((WealthLevel[])Enum.GetValues(typeof(WealthLevel))).Select(level => (((int)level + 1).ToString(), level)).ToArray(),
			() => wealth.Fixed, level => wealth.Fixed = level));
		rows.Add(new DebugAction(panel, "Show a rainbow", RowWidth, GetComponent<RainbowSky>().ShowInView));
		rows.Add(new DebugAction(panel, "Giant robot appears (god mode)", RowWidth, RobotArrival.Summon));
		rows.Add(new DebugAction(panel, "Thunderstorm here", RowWidth, GetComponent<AirAccidents>().SummonStorm));
		rows.Add(new DebugAction(panel, "Birds hit the next plane", RowWidth, GetComponent<AirAccidents>().SummonBirds));
		rows.Add(new DebugAction(panel, "Send a robber", RowWidth, EventHandler.TriggerRobber));
		rows.Add(new DebugAction(panel, "Send the mafia", RowWidth, EventHandler.TriggerMafia));
	}

	void StackRows()
	{
		float height = Gap;
		foreach (var row in rows)
		{
			row.Rect.anchorMin = row.Rect.anchorMax = row.Rect.pivot = new Vector2(.5f, 1);
			row.Rect.anchoredPosition = Vector2.down * height;
			height += row.Rect.sizeDelta.y + Gap;
		}
		panel.sizeDelta = new Vector2(RowWidth + 2 * Gap, height);
	}

	void Update()
	{
		if (Input.GetKeyDown(Shortcut))
			Toggle();
		else if (panel.gameObject.activeSelf && CancelInput.TryUse())
			Show(false);
	}

	void LateUpdate()
	{
		float notch = (Screen.height - Screen.safeArea.yMax) / canvas.scaleFactor;
		float top = Edge + Mathf.Max(notch, hud != null ? hud.TopLeftInset : 0);
		DockTopLeft(tab, top);
		DockTopLeft(panel, top + TabSize.y + Gap);
	}

	static void DockTopLeft(RectTransform rect, float top)
	{
		rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
		rect.anchoredPosition = new Vector2(Edge, -top);
	}

	void Toggle() => Show(!panel.gameObject.activeSelf);

	void Show(bool visible)
	{
		foreach (var row in rows)
			row.Refresh();
		panel.gameObject.SetActive(visible);
	}
}
