using System;
using System.Collections.Generic;
using Buildings;
using Citizens;
using Citizens.Jobs;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Where the player decides who works where. It opens over the city or over the inside of a building.</summary>
internal sealed class JobWindow : MonoBehaviour
{
	const int AboveInteriors = 210;
	const float Interval = .25f;
	static JobWindow current;
	readonly Stack<IJobPage> pages = new();
	JobSheet sheet;
	CityHudVisibility hud;
	Rect safeArea;
	int version;
	float nextCheck;

	public static bool IsOpen => current != null;

	public static bool Open(Building place)
	{
		if (IsOpen || !Workplaces.HasSlots(place))
			return false;
		var window = Create();
		window.Open(new SlotPage(place, window));
		return true;
	}

	public static bool Open(Citizen_Civilian person)
	{
		if (IsOpen || person == null || !LabourMarket.StaffNeeded)
			return false;
		var window = Create();
		window.Open(new WorkplacePage(person, window));
		return true;
	}

	static JobWindow Create()
	{
		bool overCity = !CityInterior.IsOpen;
		var canvas = OverlayFactory.CreateOverlay(null, "Work", AboveInteriors);
		canvas.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
		current = canvas.gameObject.AddComponent<JobWindow>();
		current.Build(canvas, overCity);
		return current;
	}

	void Build(Canvas canvas, bool overCity)
	{
		if (overCity)
		{
			GameHandler.Instance.CameraController?.CancelMotion();
			hud = new CityHudVisibility(canvas);
			hud.Fade(1);
		}
		sheet = new JobSheet(transform, Back, Close);
		sheet.Layout(safeArea = Screen.safeArea);
	}

	public void Open(IJobPage page)
	{
		pages.Push(page);
		Show(toTop: true);
	}

	/// <summary>Carries out a choice, after a question if the city would lose a service by it.</summary>
	public void Decide(UtilityKind? lost, Action choice, bool leave = false)
	{
		if (lost is { } service)
			sheet.Ask($"Then nobody would be left to run the {(service == UtilityKind.Power ? "power" : "water")} plant, and the city would soon have no {service.ToString().ToLowerInvariant()}.",
				() => Carry(choice, leave));
		else
			Carry(choice, leave);
	}

	void Carry(Action choice, bool leave)
	{
		choice();
		if (leave)
			Back();
		else
			Show(toTop: false);
	}

	void Show(bool toTop)
	{
		var page = pages.Peek();
		version = page.Version;
		sheet.Show(page.Title, pages.Count > 1);
		sheet.List.Clear();
		page.Fill(sheet.List);
		sheet.List.Finish(toTop);
	}

	void Back()
	{
		pages.Pop();
		while (pages.Count > 0 && !pages.Peek().Exists)
			pages.Pop();
		if (pages.Count == 0)
			Close();
		else
			Show(toTop: true);
	}

	void Update()
	{
		if (pages.Count == 0 || GameHandler.Instance == null)
		{
			Close();
			return;
		}
		if (CancelInput.TryUse())
		{
			if (sheet.IsAsking)
				sheet.Dismiss();
			else
				Back();
			return;
		}
		if (!pages.Peek().Exists)
		{
			Back();
			return;
		}
		if (Screen.safeArea != safeArea)
		{
			sheet.Layout(safeArea = Screen.safeArea);
			Show(toTop: false);
		}
		if (Time.unscaledTime >= nextCheck)
			Check();
		sheet.List.DrawVisible();
	}

	void Check()
	{
		nextCheck = Time.unscaledTime + Interval;
		if (!sheet.IsAsking && pages.Peek().Version != version)
			Show(toTop: false);
		else
			sheet.List.RefreshTexts();
	}

	void Close() => Destroy(gameObject);

	void OnDestroy()
	{
		hud?.Restore();
		if (current == this)
			current = null;
	}
}
