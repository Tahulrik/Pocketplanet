using System.Collections;
using UnityEngine;
using Buildings;

public class BlockZillaBehaviour : Damageable {
    public delegate void BlockZilla(GameObject BlockZilla);

	public static event BlockZilla BlockZillaSpawned;
    public static event BlockZilla BlockZillaDeath;
	public static event BlockZilla BlockZillaDespawn;

	const float WalkingSpeed = 2.5f;

	public float AttackCooldown = 2f;

    bool isDead = false;

	[HideInInspector]
	public bool isSpawning = true;
	[HideInInspector]
	public bool isDespawning = false;
	internal bool IsThreat => !isDespawning && (Health > 0 || isSpawning);

	[HideInInspector]
	public GameObject SpawnPoint;

	Animator anim;
	BlockzillaAttacks attacks;
	BlockzillaHunt hunt;
	readonly MonsterRivals rivals = new();
	float nextStrike;
	float strikeEnds;

	internal bool IsIntercepted => rivals.Nearest(transform.position) != null;

	// Use this for initialization
	protected void Start()
	{
		Planet.PlaceObjectOnSurface(gameObject);
		Planet.RotateObjectToSurface(gameObject);

		base.Start();

		Spawn ();

		anim = GetComponentInChildren<Animator> ();
		attacks = new BlockzillaAttacks(anim);
		hunt = new BlockzillaHunt(transform);
		var ZillaSprites = Resources.LoadAll<Sprite>("Graphics/BlockZilla");
		var ZillaSprite = GetComponentInChildren<SpriteRenderer>();

		ZillaSprite.sprite = ZillaSprites[Random.Range(0, ZillaSprites.Length)];
	}

    // Update is called once per frame
    void Update () {

		if (isSpawning || isDespawning) {
			return;
		}

		if (Health <= 0)
		{
			if (!isDead) {
				Die();
			}	
		}

        if (isDead || Time.time < strikeEnds)
			return;

		if (rivals.Nearest(transform.position) is { } rival)
			FightOff(rival);
		else if (hunt.Target is { } house)
			Hunt(house);
		else
			ReturnToSea();
	}

	void Spawn()
	{
		StartCoroutine (ChangeSortingOrder());
		if (BlockZillaSpawned != null) {
			BlockZillaSpawned (gameObject);
		}

	}

	IEnumerator ChangeSortingOrder()
	{
		isSpawning = true;
		var rend = GetComponentInChildren<SpriteRenderer> ();
		rend.sortingOrder = PocketPlanet.Planet.RowDepth.BehindPlanet;

		yield return new WaitForSeconds (3f);

		isSpawning = false;

		rend.sortingOrder = 1;
	}

    void Die()
    {
        isDead = true;

        if (BlockZillaDeath != null)
        {
            BlockZillaDeath(gameObject);
        }

        anim.SetBool("Dead", isDead);
        Destroy(gameObject, 5f);
    }

	public void Despawn()
	{
		isDespawning = true;
		GetComponentInChildren<SpriteRenderer> ().sortingOrder = PocketPlanet.Planet.RowDepth.BehindPlanet;

		if (BlockZillaDespawn != null) {
			BlockZillaDespawn (gameObject);
		}

		anim.SetTrigger ("Despawn");

		Destroy (gameObject, 5f);
	}

    public override void TakeDamage(float amount)
    {
        Health -= amount / 5;
        if (amount > 0 && Health > 0 && !isDespawning && !isDead)
            AudioManager.Active?.At(Cue.Grunt, transform.position, .23f, 1.8f);
    }

	/// <summary>He stops, faces it and fights it until it leaves or is knocked out.</summary>
	internal void Intercept(IMonsterRival rival) => rivals.Add(rival);

	internal void Release(IMonsterRival rival) => rivals.Remove(rival);

	void FightOff(IMonsterRival rival)
	{
		StandStill();
		Face(hunt.WayTo(rival.Place));
		if (TryStrike(AttackCooldown))
			StartCoroutine(Hit(rival));
	}

	IEnumerator Hit(IMonsterRival rival)
	{
		yield return new WaitForSeconds(BlockzillaRules.SecondsUntilHit);
		if (!isDead && rivals.Includes(rival))
			rival.TakeHit(Random.Range(BlockzillaRules.WeakestHit, BlockzillaRules.HardestHit));
	}

	void Hunt(Building house)
	{
		float way = hunt.WayTo(house.transform.position);
		if (Mathf.Abs(way) > BlockzillaRules.StandOff)
		{
			Walk(way);
			return;
		}
		StandStill();
		Face(way);
		if (TryStrike(BlockzillaRules.HouseAttackSeconds))
			hunt.CountAttack();
	}

	void ReturnToSea()
	{
		float way = SpawnPoint != null ? hunt.WayTo(SpawnPoint.transform.position) : 0f;
		if (Mathf.Abs(way) > BlockzillaRules.StandOff)
			Walk(way);
		else
			Despawn();
	}

	bool TryStrike(float pause)
	{
		if (Time.time < nextStrike)
			return false;
		nextStrike = Time.time + pause;
		strikeEnds = Time.time + BlockzillaRules.StrikeSeconds;
		attacks.Strike();
		return true;
	}

	void StandStill() => anim.SetInteger("Movement", 0);

	void Walk(float way)
	{
		Face(way);
		anim.SetInteger("Movement", 1);
		transform.RotateAround(Planet.PlanetObject.transform.position, Vector3.forward, Mathf.Sign(way) * Time.deltaTime * WalkingSpeed);
		Planet.RotateObjectToSurface(gameObject);
	}

	void Face(float way)
	{
		if (way != 0f)
			transform.GetChild(0).localRotation = Quaternion.Euler(0f, way > 0f ? 0f : 180f, 0f);
	}
}
