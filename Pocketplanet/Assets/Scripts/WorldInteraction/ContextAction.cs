using System;
using System.Collections.Generic;
using UnityEngine;

public interface IContextMenu
{
	void ShowInfo(string text);
	/// <summary>Information about a building, with an explanation of its needs icons.</summary>
	void ShowInfo(string text, Buildings.Building building) => ShowInfo(text);
	void Close();
}

public interface IContextActionProvider
{
	bool Handles(GameObject target);
	IEnumerable<ContextAction> ActionsFor(GameObject target);
}

public sealed class Confirmation
{
	readonly Action<bool> preview;

	public Confirmation(string text, Action<bool> preview)
	{
		Text = text;
		this.preview = preview;
	}

	public string Text { get; }
	public void Open() => preview?.Invoke(true);
	public void Close() => preview?.Invoke(false);
}

public sealed class ContextAction
{
	readonly Action<IContextMenu> execute;
	readonly Func<bool> available;

	public ContextAction(string label, Action<IContextMenu> execute, string detail = null, bool available = true,
		bool closesMenu = true, Sprite icon = null, Func<bool> availableWhen = null)
	{
		Label = label;
		Detail = detail;
		Icon = icon;
		this.available = available ? availableWhen : () => false;
		ClosesMenu = closesMenu;
		this.execute = execute;
	}

	public ContextAction(string label, IReadOnlyList<ContextAction> children, Sprite icon, string detail = null,
		Func<bool> available = null)
	{
		Label = label;
		Children = children;
		Icon = icon;
		Detail = detail;
		this.available = available;
	}

	public string Label { get; }
	public string Detail { get; }
	public Sprite Icon { get; }
	public IReadOnlyList<ContextAction> Children { get; }
	public bool IsAvailable => available == null || available();
	public bool ClosesMenu { get; }
	public Confirmation Confirmation { get; private set; }

	// The preview is told when the question opens and when it closes, whatever the answer.
	public ContextAction AskFirst(string text, Action<bool> preview = null)
	{
		Confirmation = new Confirmation(text, preview);
		return this;
	}

	public void Execute(IContextMenu menu)
	{
		if (IsAvailable)
			execute?.Invoke(menu);
	}
}
