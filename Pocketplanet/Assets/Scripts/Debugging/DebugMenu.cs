using System.Collections.Generic;
using System.Linq;
using Buildings;
using Citizens.Jobs;
using UnityEngine;
using UnityEngine.UI;

public sealed class DebugMenu : MonoBehaviour
{
	const KeyCode Shortcut = KeyCode.F1;
	const int SortingOrder = 150;
	const float Edge = 20;
	const float Gap = 20;
	const float RowWidth = 760;
	static readonly Vector2 TabSize = new(150, 76);
	static readonly int[] Levels = { -100, -50, 0, 50, 100 };

	readonly List<IDebugRow> rows = new();
	Canvas canvas;
	CityHudLayout hud;
	RectTransform tab;
	RectTransform panel;
	RectTransform list;

	void Start()
	{
		hud = FindAnyObjectByType<CityHudLayout>();
		canvas = OverlayFactory.CreateOverlay(transform, "Debug menu", SortingOrder);
		tab = new DebugButton(canvas.transform, "Debug", TabSize, Toggle).Rect;
		panel = CreatePanel();
		list = CreateList();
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

	RectTransform CreateList()
	{
		var window = new GameObject("Window", typeof(RectTransform), typeof(RectMask2D)).GetComponent<RectTransform>();
		window.SetParent(panel, false);
		window.anchorMin = Vector2.zero;
		window.anchorMax = Vector2.one;
		window.offsetMin = Vector2.up * Gap;
		window.offsetMax = Vector2.down * Gap;
		var content = new GameObject("Rows", typeof(RectTransform)).GetComponent<RectTransform>();
		content.SetParent(window, false);
		content.anchorMin = content.anchorMax = content.pivot = new Vector2(.5f, 1);
		var scroll = panel.gameObject.AddComponent<ScrollRect>();
		scroll.viewport = window;
		scroll.content = content;
		scroll.horizontal = false;
		scroll.movementType = ScrollRect.MovementType.Clamped;
		scroll.scrollSensitivity = 40;
		return content;
	}

	void AddRows()
	{
		var game = GetComponent<GameHandler>();
		var wealth = GetComponent<WealthGrowth>();
		rows.Add(new DebugToggle(list, "God mode", RowWidth, () => GodMode.Enabled, on => GodMode.Enabled = on));
		rows.Add(new DebugToggle(list, "Protect city", RowWidth, () => GodMode.ProtectCity, on => GodMode.ProtectCity = on));
		rows.Add(new DebugToggle(list, "Unlimited funds", RowWidth, () => game.UnlimitedFunds, game.SetUnlimitedFunds));
		rows.Add(new DebugAction(list, "Next bank day", RowWidth, SkipDay));
		rows.Add(new DebugChoice<float>(list, "Time speed", RowWidth,
			new[] { ("Pause", 0f), ("x2", 2f), ("x5", 5f), ("x10", 10f) }, () => TestTime.Speed, speed => TestTime.Speed = speed, "x1"));
		rows.Add(new DebugChoice<float>(list, "Time of day", RowWidth,
			new[] { ("Dawn", Daylight.Sunrise), ("Noon", Daylight.Noon), ("Dusk", Daylight.Sunset), ("Night", Daylight.Midnight) },
			() => TestTime.Hour, hour => TestTime.Hour = hour));
		rows.Add(new DebugToggle(list, "Buildings need staff", RowWidth,
			() => LabourMarket.StaffNeeded, on => LabourMarket.StaffNeeded = on));
		rows.Add(new DebugToggle(list, "Shops need factories", RowWidth,
			() => GoodsSupply.Required, on => GoodsSupply.Required = on));
		rows.Add(new DebugChoice<int>(list, "Happiness", RowWidth,
			Levels.Select(level => (level.ToString(), level)).ToArray(),
			() => game.Mood.Fixed, level => game.Mood.Fixed = level));
		rows.Add(new DebugChoice<float>(list, "Wealth", RowWidth,
			Levels.Select(level => (level.ToString(), (float)level)).ToArray(),
			() => wealth.Fixed, level => wealth.Fixed = level));
	}

	void SkipDay()
	{
		if (FindAnyObjectByType<BankEventHandler>() is { } bank)
			bank.SkipDay();
	}

	void StackRows()
	{
		float height = 0;
		foreach (var row in rows)
		{
			row.Rect.anchorMin = row.Rect.anchorMax = row.Rect.pivot = new Vector2(.5f, 1);
			row.Rect.anchoredPosition = Vector2.down * height;
			height += row.Rect.sizeDelta.y + Gap;
		}
		list.sizeDelta = new Vector2(RowWidth, height - Gap);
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
		top += TabSize.y + Gap;
		DockTopLeft(panel, top);
		float room = ((RectTransform)canvas.transform).rect.height - top - Edge;
		panel.sizeDelta = new Vector2(RowWidth + 2 * Gap, Mathf.Min(list.sizeDelta.y + 2 * Gap, room));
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
