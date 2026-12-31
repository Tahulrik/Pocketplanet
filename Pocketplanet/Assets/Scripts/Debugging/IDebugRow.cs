#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;

internal interface IDebugRow
{
	RectTransform Rect { get; }
	void Refresh();
}
#endif
