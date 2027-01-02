using UnityEngine;

/// <summary>A target whose picture is mostly empty, so its box says little about where it can be tapped.</summary>
public interface IShapedTarget
{
	bool Covers(Vector2 worldPoint, float margin);
}
