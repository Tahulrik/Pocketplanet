using System;
using System.Collections;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Drops Blockman to the ground, where he lies until he has all his strength back.</summary>
internal sealed class BlockmanKnockout : MonoBehaviour
{
	const float RestSeconds = 20f;
	const float GetUpSeconds = 1.5f;
	const float FallSpeed = 4f;
	static readonly int Falling = Animator.StringToHash("Citizen_Stunned");

	public bool IsOut { get; private set; }
	public event Action Recovered;

	public void Begin(CitizenStats stats, Animator body)
	{
		if (IsOut)
			return;
		IsOut = true;
		StartCoroutine(LieDown(stats, body));
	}

	IEnumerator LieDown(CitizenStats stats, Animator body)
	{
		body.ResetTrigger("Revived");
		body.SetBool("Stunned", true);
		body.CrossFadeInFixedTime(Falling, .1f, 0, 0f);
		for (float rest = RestSeconds; rest > 0f; rest -= Time.deltaTime)
		{
			Drop();
			yield return null;
		}
		stats.Recover(stats.MaxHealth);
		body.SetTrigger("Revived");
		yield return new WaitForSeconds(GetUpSeconds);
		IsOut = false;
		Recovered?.Invoke();
	}

	void Drop()
	{
		var frame = PlanetHost.Active.Planet.Frame;
		float arc = frame.ToCoord(transform.position).Arc;
		transform.position = Vector3.MoveTowards(transform.position, frame.ToWorld(new PlanetCoord(arc, 0f)), FallSpeed * Time.deltaTime);
		transform.rotation = frame.UprightRotation(arc);
	}
}
