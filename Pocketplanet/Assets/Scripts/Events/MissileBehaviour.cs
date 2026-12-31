using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PocketPlanet.Planet;

public class MissileBehaviour : MonoBehaviour {

	internal const float Countdown = 2f;
	const float ClimbBeforeHoming = 1f;
	const float SearchInterval = .25f;
	const int ShaftOrder = -4;
	const int FlightOrder = 1;

	static readonly List<MissileBehaviour> Active = new List<MissileBehaviour>();

	Building_PublicService_MissileSilo home;
	MeteorImpact target;
	int slot;

	private ParticleSystem[] trailParticles;
	private ParticleSystem[] explosionParticles;

	bool launched = false;
	bool homing = false;
	bool spent = false;
	float nextSearch;

	public float rotationSpeed = 2;
	public float speed = 1;
	public float maxSpeed = 10;
	public float speedIncrease = 2;
	public float destroyAfter = 10;

	SpriteRenderer rend;
	Collider2D body;

	internal static bool IsChased(MeteorImpact meteor)
	{
		foreach (var missile in Active)
			if (!missile.spent && missile.target == meteor)
				return true;
		return false;
	}

	internal void Prepare(Building_PublicService_MissileSilo silo, MeteorImpact meteor, int shaft)
	{
		home = silo;
		slot = shaft;
		target = meteor;
	}

	void OnEnable() => Active.Add(this);

	void OnDisable() => Active.Remove(this);

	void Start ()
	{
		rend = GetComponent<SpriteRenderer> ();
		body = GetComponent<Collider2D> ();
		trailParticles = transform.GetChild(0).GetComponentsInChildren<ParticleSystem>();
		explosionParticles = transform.GetChild(1).GetComponentsInChildren<ParticleSystem>();

		// Missiles launch from inside the planet and the silo, so only meteors may touch them.
		body.excludeLayers = ~LayerMask.GetMask("Meteor");
		body.enabled = false;
		SetLayerSortingOrder (LaunchSortingOrder());
		StartCoroutine (Launch ());
	}

	int LaunchSortingOrder() => home != null && home.TryGetComponent(out RowDepthStyle row)
		? RowDepth.SortingOrder(row.Row, RowDepthKind.Building) - 1
		: ShaftOrder;

	void Update()
	{
		if (launched && rend.enabled)
			AudioManager.Active?.Fly(transform.position, Mathf.InverseLerp(0, maxSpeed, speed), rocket: true);
	}

	void FixedUpdate ()
	{
		if (!launched)
			return;

		if (homing && !spent)
		{
			if (!IsFalling(target))
				FindTarget();
			if (IsFalling(target))
				TurnTowards(target.transform.position);
		}

		transform.position = Vector3.MoveTowards(transform.position, transform.up * 100, Time.deltaTime * speed);
		speed = Mathf.Clamp(speed + Time.deltaTime * speedIncrease, 1, maxSpeed);
	}

	void TurnTowards(Vector3 point)
	{
		var dir = point - transform.position;
		var angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90;
		transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.AngleAxis(angle, Vector3.forward), rotationSpeed * Time.deltaTime);
	}

	static bool IsFalling(MeteorImpact meteor) => meteor != null && !meteor.isDestroyed;

	void FindTarget()
	{
		if (Time.time < nextSearch)
			return;
		nextSearch = Time.time + SearchInterval;
		target = null;
		MeteorImpact chased = null;
		foreach (var meteor in FindObjectsByType<MeteorImpact>())
		{
			if (!IsFalling(meteor))
				continue;
			if (!IsChased(meteor))
			{
				target = meteor;
				return;
			}
			chased = meteor;
		}
		target = chased;
	}

	void OnCollisionEnter2D(Collision2D col)
	{
		if (!spent && col.gameObject.layer == LayerMask.NameToLayer("Meteor"))
		{
			spent = true;
			rend.enabled = false;
			body.enabled = false;
			foreach (ParticleSystem p in trailParticles)
			{
				p.Stop();
			}
			foreach (ParticleSystem p in explosionParticles)
			{
				p.Play();
			}

			Destroy(gameObject, 1);
		}
	}

	void OnDestroy()
	{
		if (home != null)
			home.MissileGone();
	}

	void SetLayerSortingOrder(int layerval)
	{
		rend.sortingOrder = layerval;
		trailParticles[0].GetComponent<Renderer> ().sortingOrder = layerval;
		trailParticles[1].GetComponent<Renderer> ().sortingOrder = layerval;
	}

	IEnumerator Launch()
	{
		// The silo moves, shrinks and changes depth when the player switches layer.
		for (float launchTime = Time.time + Countdown; Time.time < launchTime;)
		{
			if (home != null)
				transform.position = home.ShaftPoint(slot);
			SetLayerSortingOrder(LaunchSortingOrder());
			yield return null;
		}
		Destroy(gameObject, destroyAfter);
		launched = true;
		body.enabled = true;
		AudioManager.Active?.At(Cue.Launch, transform.position, .49f);

		for (float homingTime = Time.time + ClimbBeforeHoming; Time.time < homingTime;)
		{
			SetLayerSortingOrder(LaunchSortingOrder());
			yield return null;
		}
		homing = true;
		SetLayerSortingOrder(FlightOrder);
	}
}
