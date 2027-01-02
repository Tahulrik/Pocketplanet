using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Citizens;
using Citizens.Actions;

public class MeteorImpact : MonoBehaviour {
	static readonly List<MeteorImpact> active = new();
	internal static MeteorImpact Incoming => active.Find(one => one != null && !one.dealtDamage);
	void OnEnable() => active.Add(this);
	void OnDisable() => active.Remove(this);

	public float HitRadius;
	public float BaseDamage = 10;

	[HideInInspector]
	public bool isDestroyed = false;

	bool dealtDamage = false;

	// Use this for initialization
	void Start () {
		dealtDamage = false;
		previous = transform.position;
		// Bounds may still reflect the prefab scale until the first physics sync.
		var shape = GetComponent<Collider2D>();
		var scale = transform.lossyScale;
		collisionRadius = shape is CircleCollider2D circle
			? circle.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y))
			: shape.bounds.extents.x;
	}
	
	Vector2 previous;
	float collisionRadius;
	void FixedUpdate()
	{
		Vector2 position = transform.position;
		if (!dealtDamage && PlanetDistricts.Current != null &&
			(PlanetDistricts.Current.Orbit.Intercept(previous, position, collisionRadius) ||
			AirTraffic.Intercept(previous, position, collisionRadius)))
			MeteorHit(position, true);
		previous = position;
	}

	internal float Radius => collisionRadius;

	/// <summary>It bursts in the air and harms nobody, as when two of them collide.</summary>
	internal void ShootDown()
	{
		if (!dealtDamage)
			MeteorHit(transform.position, true);
	}

	void OnCollisionEnter2D(Collision2D col)
	{
		if (col.collider.TryGetComponent<MeteorImpact> (out var other)) {
			ShootDown ();
			other.ShootDown ();
		}
		else if (!dealtDamage)
			MeteorHit (col.contacts [0].point);
	}

	void MeteorHit(Vector2 hitPos, bool intercepted = false)
	{
		dealtDamage = true;

		//Meteor Explosion
		gameObject.GetComponent<Collider2D> ().enabled = false;
		gameObject.GetComponent<Rigidbody2D> ().linearVelocity = Vector2.zero;
		AudioManager.Active?.At(Cue.Impact, hitPos, .46f);
		Transform fire = transform.GetChild (0);
		for (int i = 0; i < fire.childCount; i++) {
			fire.GetChild (i).GetComponent<ParticleSystem> ().Stop ();
		}

		Transform explosion = transform.GetChild (1);

		for (int i = 0; i < explosion.childCount; i++) {
			explosion.GetChild (i).GetComponent<ParticleSystem> ().Play ();
		}


		StartCoroutine (WaitDestroy ());
		if (intercepted)
			return;
		AudioManager.Active?.MeteorLanded(hitPos, HitRadius);
		PlanetDistricts.Current?.Impact(hitPos, HitRadius, BaseDamage * .42f);

		// Before the blow, which sets drivers down in the middle of it.
		var hits = Physics2D.OverlapCircleAll (hitPos, HitRadius);
		AreaHit.DownToTheGround (hitPos, HitRadius, BaseDamage, ignites: true);
		for (int i = 0; i < hits.Length; i++) {
            //print(hits[i].name);
			var damageable = hits [i].transform.root.GetComponent<Damageable> ();

			if (damageable != null && damageable is not Buildings.Building && !GodMode.Protects(damageable)) {
				damageable.TakeDamage(BaseDamage);
				//Dont do this with a string comparison?
				if (damageable.tag == "Person" && damageable.GetComponent<CitizenBehaviour>() is var person && person is not Citizen_Blockman) {

					person.CurrentAction = new StunAction (person, person.gameObject, Random.Range (5f, 10f), hitPos, person.CurrentAction);
				}
			}
		}
	}

	IEnumerator WaitDestroy()
	{
		isDestroyed = true;
		gameObject.GetComponent<SpriteRenderer> ().enabled = false;

		yield return new WaitForSeconds (5);

		Destroy (gameObject);
	}
}
