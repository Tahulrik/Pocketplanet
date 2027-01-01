using System.Collections.Generic;
using Buildings;
using UnityEngine;
using UnityEngine.UI;

public sealed class BankDialog : MonoBehaviour
{
	static BankDialog current;
	Building_Normal_Service_Bank bank;
	BankView view;
	CityHudVisibility hud;
	List<AccountMonth> months;
	int selected;
	bool showingAccount;
	BankEventHandler handler;
	float sampled;
	Rect safeArea;

	public static bool IsOpen => current != null;

	internal static bool Open(Building_Normal_Service_Bank target)
	{
		if (CityInterior.IsOpen || !Available(target) || GameHandler.Instance == null)
			return false;
		var canvas = OverlayFactory.CreateOverlay(null, "Bank", 200);
		canvas.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
		current = canvas.gameObject.AddComponent<BankDialog>();
		current.Build(target);
		return true;
	}

	static bool Available(Building_Normal_Service_Bank target) =>
		target != null && target.IsEstablished && !target.IsOnFire;

	void Build(Building_Normal_Service_Bank target)
	{
		bank = target;
		GameHandler.Instance.CameraController?.CancelMotion();
		hud = new CityHudVisibility(GetComponent<Canvas>());
		hud.Fade(1);
		var facade = bank.transform.Find("Graphics/Building")?.GetComponent<SpriteRenderer>()
			?? bank.GetComponentInChildren<SpriteRenderer>();
		handler = GameHandler.Instance.CPRData?.GetComponent<BankEventHandler>();
		if (handler != null)
			handler.DayChanged += RefreshAccount;
		view = new BankView(transform, facade?.sprite, handler,
			Close, ShowCity, ShowAccount, () => Browse(-1), () => Browse(1));
		safeArea = Screen.safeArea;
		ShowCity();
	}

	void ShowCity()
	{
		showingAccount = false;
		var game = GameHandler.Instance;
		var city = game.Finances;
		city.Sample(Time.time, game.CityWealth);
		sampled = city.LastSample;
		view.ShowCity(city, game.gamePoints);
		view.Layout(safeArea);
	}

	void RefreshAccount()
	{
		months = null;
		if (showingAccount)
			ShowAccount();
	}

	void ShowAccount()
	{
		showingAccount = true;
		if (months == null)
		{
			months = handler?.Current?.Statements() ?? new List<AccountMonth>();
			selected = months.Count - 1;
		}
		if (months.Count == 0)
			view.ShowEmpty();
		else
			Browse(0);
		view.Layout(safeArea);
	}

	void Browse(int offset)
	{
		selected = Mathf.Clamp(selected + offset, 0, months.Count - 1);
		view.ShowMonth(months[selected], selected, months.Count, handler);
	}

	void Update()
	{
		if (!Available(bank) || GameHandler.Instance == null || CancelInput.TryUse())
		{
			Close();
			return;
		}
		if (Screen.safeArea != safeArea)
			view.Layout(safeArea = Screen.safeArea);
		if (!showingAccount && sampled != GameHandler.Instance.Finances.LastSample)
			ShowCity();
	}

	void Close() => Destroy(gameObject);

	void OnDestroy()
	{
		if (handler != null)
			handler.DayChanged -= RefreshAccount;
		hud?.Restore();
		if (current == this)
			current = null;
	}
}
