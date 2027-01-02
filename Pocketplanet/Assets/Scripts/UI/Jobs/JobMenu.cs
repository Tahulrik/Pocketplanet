using System;
using System.Collections.Generic;
using Buildings;
using Citizens.Jobs;
using UnityEngine;

/// <summary>The small menu about work. It stands beside a person and shows one card at a time.</summary>
internal sealed class JobMenu
{
	const float Interval = .25f;
	readonly HousePopup popup;
	readonly JobSheet sheet;
	readonly Stack<IJobCard> cards = new();
	readonly Action closed;
	RectTransform beside;
	int version;
	float nextCheck;

	public bool IsOpen => cards.Count > 0;

	public JobMenu(RectTransform stage, Action closed = null)
	{
		this.closed = closed;
		popup = new HousePopup(stage, () => Dismiss(), JobSheet.Width);
		sheet = new JobSheet(popup);
	}

	public void Open(IJobCard card, RectTransform target)
	{
		cards.Clear();
		beside = target;
		popup.Root.gameObject.SetActive(true);
		Show(card);
	}

	public void Show(IJobCard card)
	{
		cards.Push(card);
		Draw();
	}

	/// <summary>Carries out a choice, after a question if the city would lose a service by it.</summary>
	public void Decide(UtilityKind? lost, Action choice, bool leave = false)
	{
		if (lost is { } service)
			Show(new WarningCard(service, Back, () => { cards.Pop(); Carry(choice, leave); }));
		else
			Carry(choice, leave);
	}

	void Carry(Action choice, bool leave)
	{
		choice();
		CityAudio.Current?.Feedback(CityCue.Accept);
		if (leave)
			Back();
		else
			Draw();
	}

	/// <summary>Leaves only the card on top. False if nothing was open.</summary>
	public bool StepBack()
	{
		if (!IsOpen)
			return false;
		Back();
		return true;
	}

	void Back()
	{
		cards.Pop();
		while (IsOpen && !cards.Peek().Exists)
			cards.Pop();
		if (IsOpen)
			Draw();
		else
			Close();
	}

	public bool Dismiss()
	{
		if (!IsOpen)
			return false;
		cards.Clear();
		Close();
		return true;
	}

	void Close()
	{
		popup.Root.gameObject.SetActive(false);
		closed?.Invoke();
	}

	public void Redraw() => Draw();

	void Draw()
	{
		var card = cards.Peek();
		version = card.Version;
		sheet.Begin(cards.Count > 1 ? Back : null);
		card.Draw(sheet);
		sheet.Finish();
		Layout();
	}

	public void Layout()
	{
		if (IsOpen && beside != null)
			popup.Place(beside);
	}

	public void Update()
	{
		if (!IsOpen)
			return;
		if (beside == null)
			Dismiss();
		else if (!cards.Peek().Exists)
			Back();
		else if (Time.unscaledTime >= nextCheck)
		{
			nextCheck = Time.unscaledTime + Interval;
			if (cards.Peek().Version != version)
				Draw();
		}
	}
}
