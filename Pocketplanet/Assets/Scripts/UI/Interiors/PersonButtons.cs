using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static HouseWidgets;

/// <summary>Everything the player can do with a person, as one row of buttons.</summary>
internal sealed class PersonButtons
{
	const float Width = 594;
	const float Height = 104;
	const float Gap = 8;
	const float Widest = 190;
	const float IconSize = 44;
	readonly RectTransform root;
	RectTransform row;

	public PersonButtons(Transform parent, float y)
	{
		root = OverlayFactory.CreateRect(parent, "Person actions");
		root.anchoredPosition = Vector2.up * y;
	}

	public void Show(IEnumerable<ContextAction> actions, IContextMenu menu)
	{
		Hide();
		row = OverlayFactory.CreateRect(root, "Row");
		var all = actions.ToList();
		float width = Mathf.Min(Widest, (Width - Gap * (all.Count - 1)) / all.Count);
		for (int i = 0; i < all.Count; i++)
			Add(all[i], (i - (all.Count - 1) / 2f) * (width + Gap), width, menu);
	}

	public void Hide()
	{
		if (row != null)
			Object.Destroy(row.gameObject);
		row = null;
	}

	void Add(ContextAction action, float x, float width, IContextMenu menu)
	{
		var frame = Frame(row, action.Label, x, 0, width, Height, HudFrame.Selected, 5);
		Panel(frame.transform, "Icon", 0, 18, IconSize, IconSize, Color.white, action.Icon);
		Label(frame.transform, action.Label, 24, Ink, -22);
		Enable(Click(frame, () => action.Execute(menu)), action.IsAvailable);
	}
}
