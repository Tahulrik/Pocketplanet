using UnityEngine;

/// <summary>Somebody big enough to hold up a monster. It turns to the nearest one that stands, and fights it.</summary>
internal interface IMonsterRival
{
	bool IsStanding { get; }
	Vector3 Place { get; }
	void TakeHit(float amount);
}
