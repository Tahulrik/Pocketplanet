using UnityEngine;

internal interface IDebugRow
{
	RectTransform Rect { get; }
	void Refresh();
}
