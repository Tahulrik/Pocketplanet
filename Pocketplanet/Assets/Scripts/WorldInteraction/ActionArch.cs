using System;
using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

sealed class ActionArch
{
	readonly RectTransform root;
	readonly Action<ContextAction> execute;
	readonly Action<string> showInfo;
	readonly Action hideInfo;
	readonly List<ArchButton> primary = new List<ArchButton>();
	readonly List<ArchButton> secondary = new List<ArchButton>();
	ArchButton expanded;
	Confirmation question;
	public bool HasSubmenu { get; private set; }
	public bool SubmenuOpen => expanded != null;

	public ActionArch(RectTransform root, Action<ContextAction> execute, Action<string> showInfo, Action hideInfo)
	{
		this.root = root;
		this.execute = execute;
		this.showInfo = showInfo;
		this.hideInfo = hideInfo;
	}

	public void Show(IReadOnlyList<ContextAction> actions, ArchSector span)
	{
		HasSubmenu = false;
		for (int i = 0; i < actions.Count; i++)
		{
			HasSubmenu |= actions[i].Children != null || actions[i].Confirmation != null;
			primary.Add(new ArchButton(root, actions[i], span.Slice(i, actions.Count), false, Press));
		}
	}

	void Press(ArchButton button)
	{
		if (!button.Action.IsAvailable || (expanded != null && !expanded.Action.IsAvailable))
			return;
		var open = expanded;
		Collapse();
		if (open == button)
			return;
		if (button.Action.Confirmation != null)
			Ask(button.Action, primary.Contains(button) ? button : open);
		else if (button.Action.Children != null)
			Expand(button, button.Action.Children);
		else
			execute(button.Action);
	}

	void Expand(ArchButton from, IReadOnlyList<ContextAction> choices)
	{
		hideInfo();
		expanded = from;
		var span = from.Sector.Submenu(choices.Count);
		for (int i = 0; i < choices.Count; i++)
			secondary.Add(new ArchButton(root, choices[i], span.Slice(i, choices.Count), true, Press));
	}

	void Ask(ContextAction action, ArchButton from)
	{
		Expand(from, new[]
		{
			new ContextAction("Cancel", _ => ReturnTo(from, action), closesMenu: false),
			new ContextAction("Confirm", action.Execute, closesMenu: action.ClosesMenu, availableWhen: () => action.IsAvailable)
		});
		question = action.Confirmation;
		showInfo(question.Text);
		question.Open();
	}

	void ReturnTo(ArchButton from, ContextAction asked)
	{
		Collapse();
		if (from.Action != asked)
			Expand(from, from.Action.Children);
	}

	public void Place(float planetRadius, ActionArchFit fit)
	{
		if (expanded != null && !expanded.Action.IsAvailable)
			Collapse();
		root.localScale = Vector3.one * fit.Scale;
		foreach (var button in primary)
			button.Place(planetRadius / fit.Scale, fit.Opening, fit.PrimaryEdge, button == expanded);
		foreach (var button in secondary)
			button.Place(planetRadius / fit.Scale, fit.SecondaryStart, fit.OuterEdge, false);
	}

	public void Collapse()
	{
		EndQuestion();
		expanded = null;
		Remove(secondary);
	}

	void EndQuestion()
	{
		if (question == null)
			return;
		var ended = question;
		question = null;
		hideInfo();
		ended.Close();
	}

	public void Clear()
	{
		Collapse();
		Remove(primary);
	}

	static void Remove(List<ArchButton> buttons)
	{
		foreach (var button in buttons)
			button.Remove();
		buttons.Clear();
	}
}
