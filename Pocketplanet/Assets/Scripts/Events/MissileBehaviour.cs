using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PocketPlanet.Planet;

public class MissileBehaviour : MonoBehaviour {

	const float SearchInterval = .25f;
	const float SelfDestructAfter = 10f;
	const int ShaftOrder = -4;
	const int FlightOrder = 1;

	static readonly List<MissileBehaviour> Active = new List<MissileBehaviour>();

	Building_PublicService_MissileSilo home;
	MeteorImpact target;
	int slot;

	private ParticleSystem[] trailParticles;
	private ParticleSystem[] explosionParticles;

	/// <summary>Null until the countdown is over.</summary>
	MissileCourse course;
	bool spent = false;
	float nextSearch;
	float radius;
	Vector2 gap;

	SpriteRenderer rend;
	CircleCollider2D body;

	internal float Speed => course?.Speed ?? 0f;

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
		trailParticles = transform.GetChild(0).GetComponentsInChildren<ParticleSystem>();
		explosionParticles = transform.GetChild(1).GetComponentsInChildren<ParticleSystem>();

		// It starts inside the planet and the silo, so it finds its meteor by distance. The collider is only there to be tapped.
		body = GetComponent<CircleCollider2D> ();
		body.excludeLayers = ~0;
		radius = body.radius * Mathf.Abs(transform.lossyScale.x);
		body.enabled = false;
		SetLayerSortingOrder (LaunchSortingOrder());
		StartCoroutine (Launch ());
	}

	int LaunchSortingOrder() => home != null && home.TryGetComponent(out RowDepthStyle row)
		? RowDepth.SortingOrder(row.Row, RowDepthKind.Building) - 1
		: ShaftOrder;

	void Update()
	{
		if (course != null && rend.enabled)
			AudioManager.Active?.Fly(transform.position, course.Speed / MissileCourse.TopSpeed, rocket: true);
	}

	void FixedUpdate ()
	{
		if (course == null || spent)
			return;

		if (!IsFalling(target))
			FindTarget();
		if (IsFalling(target))
			Chase();
		else
			course.Coast(Time.deltaTime);
		transform.SetPositionAndRotation(course.Position, Quaternion.LookRotation(Vector3.forward, course.Heading));
	}

	void Chase()
	{
		course.Chase(target.transform.position, MissileDefence.VelocityOf(target), Time.deltaTime);
		var before = gap;
		gap = (Vector2)target.transform.position - course.Position;
		if (new MeteorPath(before, gap, radius).Meets(Vector2.zero, target.Radius))
			Explode();
	}

	void Aim(MeteorImpact meteor)
	{
		target = meteor;
		if (meteor != null && course != null)
			gap = (Vector2)meteor.transform.position - course.Position;
	}

	static bool IsFalling(MeteorImpact meteor) => meteor != null && !meteor.isDestroyed;

	void FindTarget()
	{
		if (Time.time < nextSearch)
			return;
		nextSearch = Time.time + SearchInterval;
		MeteorImpact chased = null;
		foreach (var meteor in FindObjectsByType<MeteorImpact>())
		{
			if (!IsFalling(meteor))
				continue;
			if (!IsChased(meteor))
			{
				Aim(meteor);
				return;
			}
			chased = meteor;
		}
		Aim(chased);
	}

	void Explode()
	{
		spent = true;
		target.ShootDown();
		rend.enabled = false;
		body.enabled = false;
		foreach (ParticleSystem p in trailParticles)
			p.Stop();
		foreach (ParticleSystem p in explosionParticles)
			p.Play();
		Destroy(gameObject, 1);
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
		for (float launchTime = Time.time + MissileCourse.Countdown; Time.time < launchTime;)
		{
			if (home != null)
				transform.position = home.ShaftPoint(slot);
			SetLayerSortingOrder(LaunchSortingOrder());
			yield return null;
		}
		Destroy(gameObject, SelfDestructAfter);
		course = new MissileCourse(PlanetHost.Active.Planet.Frame, transform.position, transform.up);
		Aim(target);
		body.enabled = true;
		AudioManager.Active?.At(Cue.Launch, transform.position, .49f);
		EventJingles.Play(Jingle.Missile);

		while (!course.IsHoming)
		{
			SetLayerSortingOrder(LaunchSortingOrder());
			yield return null;
		}
		SetLayerSortingOrder(FlightOrder);
	}
}
