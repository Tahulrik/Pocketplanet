using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PocketPlanet.Planet;
using Citizens.Actions;
using Citizens;
using Buildings;

public class Citizen_Blockman : CitizenBehaviour, IMonsterRival {

	const float RestBetweenBlows = 0.5f;
	const float HealingPerSecond = 4f;

	bool moveIdle = false;
	bool fighting = false;
	bool endingfight = false;
	bool distracted;
	internal bool CanDuel => isActiveAndEnabled && knockout != null && !knockout.IsOut && stats.Health > 0 && Interventions.Ready;

	public float currentOrbitDistance = 0;
	public float AttackCooldown = 2;
	bool impactPending;
	float takeoff;

	public BlockZillaBehaviour currentTarget;
	internal HeroIdentity Identity { get; set; }
	SpecialActions independent;
	internal SpecialActions Interventions => Identity != null ? Identity.Actions : independent ??= new SpecialActions(3);
	internal bool CanRetire => !VillainFlight.Engages(this) && !fighting && !endingfight && knockout != null && !knockout.IsOut;
	BlockmanPunches punches;
	BlockmanDepth depth;
	BlockmanAttacks attacks;
	BlockmanKnockout knockout;
	readonly HeroIntercept intercept = new();

	bool IMonsterRival.IsStanding => !knockout.IsOut && stats.Health > 0;
	Vector3 IMonsterRival.Place => transform.position;
	void IMonsterRival.TakeHit(float amount) => stats.TakeDamage(amount);

	WalkDirection walkDirection = WalkDirection.Stationary;

	void OnEnable()
	{

		EventHandler.BlockzillaSpawned += BlockzillaSpawned;
		BlockZillaBehaviour.BlockZillaDeath += CheckForNewBlockzilla;
		BlockZillaBehaviour.BlockZillaDespawn += CheckForNewBlockzilla;


	}

	void OnDisable()
	{
		EventHandler.BlockzillaSpawned -= BlockzillaSpawned;
		BlockZillaBehaviour.BlockZillaDeath -= CheckForNewBlockzilla;
		BlockZillaBehaviour.BlockZillaDespawn -= CheckForNewBlockzilla;


	}

	// Use this for initialization
	protected override void Start () {
		base.Start ();

		Planet.PlaceObjectOnSurface (gameObject);
		Planet.RotateObjectToSurface (gameObject);
		RegisterAsAirborne ();
		var start = transform.position + transform.up * 2;
		currentOrbitDistance = Vector3.Distance(start, Planet.PlanetObject.transform.position);
		if (Identity == null)
			transform.position = start;
		else
			takeoff = 2;

		depth = gameObject.AddComponent<BlockmanDepth>();
		depth.Follow(transform.GetChild(0), anim.transform);
		attacks = new BlockmanAttacks(anim, depth);
		gameObject.AddComponent<BlockmanTrail>().Follow(anim.transform, depth);
		punches = gameObject.AddComponent<BlockmanPunches>();
		punches.Follow(anim.transform);
		punches.Landed += OnPunchLanded;
		knockout = gameObject.AddComponent<BlockmanKnockout>();
		knockout.Recovered += LookForNextFight;
		AudioManager.Active?.HeroArrived();

		CheckForBlockzilla ();

	}
	
	void RegisterAsAirborne()
	{
		var airborne = GetComponent<AirborneAgent> ();
		if (airborne == null)
			airborne = gameObject.AddComponent<AirborneAgent> ();
		airborne.SetTags ("Blockman");
	}

	// Update is called once per frame
	protected override void Update () {
		if (knockout.IsOut)
			return;
		if (stats.Health <= 0)
		{
			LoseDuel();
			return;
		}

		if (!Interventions.Ready)
			return;
		if (VillainFlight.Engages(this))
		{
			if (!distracted)
				BreakAway();
			return;
		}
		if (distracted)
		{
			distracted = false;
			CheckForBlockzilla();
		}
		if (fighting) {
			return;
		}
		if (endingfight) {
			return;
		}


		Vector3 previous = transform.position;
		if (takeoff > 0) {
			float rise = Mathf.Min(takeoff, RunningSpeed * Time.deltaTime);
			transform.position += transform.up * rise;
			takeoff -= rise;
		} else if (moveIdle) {
			if (!intercept.Pursue(this))
				MoveIdle (CurrentMoveSpeed);
			if (stats.Health < stats.MaxHealth)
				stats.Recover (HealingPerSecond * Time.deltaTime);

		} else if(!moveIdle && currentTarget != null) {
			MoveToBlockzilla (CurrentMoveSpeed);
		}
		if (transform.position != previous)
			AudioManager.Active?.Fly(transform.position, Mathf.InverseLerp(0, RunningSpeed, CurrentMoveSpeed), rocket: false);
	}

	void MoveToBlockzilla(float speedModifier)
	{
		var blockzillaDestination = currentTarget.transform.position + currentTarget.transform.right;
		var dist = Vector2.Distance(gameObject.transform.position, blockzillaDestination);

		if (dist >= 3) {
			MoveIdle (CurrentMoveSpeed);
		} else {
			gameObject.transform.position = Vector3.MoveTowards(gameObject.transform.position, blockzillaDestination,  Time.deltaTime);
			Planet.RotateObjectToSurface(gameObject);

			//Find threshold such that it fits with the target
			if (dist < 0.1f && currentTarget.IsThreat)
			{
				walkDirection = WalkDirection.Stationary;
				StartFight ();
			}
		}



	}

	protected void MoveIdle(float speedModifier)
	{
		currentOrbitDistance = Mathf.Clamp (currentOrbitDistance, 0.1f, Mathf.Infinity);
		var desiredPosition = gameObject.transform.position.normalized * currentOrbitDistance;

		gameObject.transform.position = Vector3.MoveTowards(gameObject.transform.position, desiredPosition,  Time.deltaTime);
		gameObject.transform.RotateAround(Planet.PlanetObject.transform.position, Vector3.forward, (int)walkDirection * Time.deltaTime * speedModifier);
		Planet.RotateObjectToSurface(gameObject);
	}

	void CheckForNewBlockzilla(GameObject blockzilla)
	{
		CheckForBlockzilla ();
	}

	void BlockzillaSpawned()
	{
		CheckForBlockzilla ();
	}
	public BlockZillaBehaviour FindClosestBlockzilla(BlockZillaBehaviour[] targets, BlockZillaBehaviour currentTarget)
	{
		Vector3 currentPos = gameObject.transform.position;

		BlockZillaBehaviour tMin = null;
		float minDist = Mathf.Infinity;
		 
		foreach (var target in targets) {
			if (currentTarget == target || !target.IsThreat) {
				continue;
			}

			float dist = Vector3.Distance (target.transform.position, currentPos);
			if (dist < minDist) {
				tMin = target;
 				minDist = dist;
			}
		}
		return tMin;
	}




	void CheckForBlockzilla()
	{
		if (distracted || fighting || (currentTarget != null && currentTarget.IsThreat))
			return;

		currentTarget = FindClosestBlockzilla(FindObjectsByType<BlockZillaBehaviour>(), currentTarget);
		if (currentTarget != null) {
			moveIdle = false;
			FindDirectionToTarget (currentTarget.transform.localPosition);
			CurrentMoveSpeed = RunningSpeed;

		} else {
			moveIdle = true;
			GetNewDirection ();
			currentTarget = null;
			CurrentMoveSpeed = WalkingSpeed;
		}


	}

	IEnumerator Fight()
	{
		anim.SetBool ("ExecutingAction", true);
		while (fighting && !endingfight) {
			impactPending = true;
			attacks.Strike();
			yield return new WaitForSeconds(AttackCooldown);
			ResolvePunch();
			yield return new WaitForSeconds(RestBetweenBlows);
		}
	}

	void ResolvePunch()
	{
		if (impactPending && currentTarget != null && !currentTarget.isSpawning)
		{
			impactPending = false;
			Clash.AgainstMonster(currentTarget, this, monsterAttacks: false);
		}
		if (!endingfight && (!currentTarget || !currentTarget.IsThreat))
			StartCoroutine(StopFighting());
	}

	IEnumerator StopFighting()
	{
		endingfight = true;
		if (currentTarget)
			currentTarget.Release (this);
		anim.SetBool ("ExecutingAction", false);
		yield return new WaitForSeconds (3f);
		anim.SetInteger("Movement", 0);
		LeaveFight ();
		CheckForBlockzilla ();
	}

	void LeaveFight()
	{
		endingfight = false;
		fighting = false;
		impactPending = false;
		punches.End();
		depth.End();
	}

	void BreakAway()
	{
		distracted = true;
		if (currentTarget != null)
			currentTarget.Release(this);
		currentTarget = null;
		StopAllCoroutines();
		LeaveFight();
		anim.SetBool("ExecutingAction", false);
		anim.SetInteger("Movement", 0);
	}

	internal void LoseDuel()
	{
		if (Identity != null && !GodMode.ProtectCity)
		{
			BreakAway();
			Identity.Defeat();
			return;
		}
		GoDown();
	}

	void GoDown()
	{
		StopAllCoroutines ();
		LeaveFight ();
		anim.SetBool ("ExecutingAction", false);
		anim.SetInteger ("Movement", 0);
		knockout.Begin (stats, anim);
	}

	void LookForNextFight()
	{
		currentTarget = null;
		CheckForBlockzilla ();
	}

	void OnPunchLanded(Vector3 place)
	{
		depth.Strike();
		if (impactPending)
			ResolvePunch();
	}

	void StartFight()
	{
		if (!fighting) {
			fighting = true;
			punches.Begin(currentTarget.transform);
			depth.Begin(currentTarget.transform);
			StartCoroutine (Fight());
			currentTarget.Intercept (this);
			FindDirectionToTarget (currentTarget.transform.position);
		}
	}

	internal void FindDirectionToTarget(Vector2 targetPosition)
	{
		//print ("finding direction to blockzilla");
		Vector2 heading = targetPosition - (Vector2)transform.localPosition;
		var dirNum = AngleDir(transform.forward, heading, transform.up);

		var rotation = gameObject.transform.GetChild(0).localRotation;
		//print (dirNum);
		if (dirNum > 0)
		{
			//print ("going right");
			rotation.eulerAngles = new Vector2(0, 0);
			walkDirection = WalkDirection.Right;
		}
		else if(dirNum < 0)
		{
//			print ("going left");
			rotation.eulerAngles = new Vector2(0, 180);
			walkDirection = WalkDirection.Left;

		}

		//no need to get child every frame?
		gameObject.transform.GetChild(0).localRotation = rotation;
	}

	protected void GetNewDirection()
	{
		print ("finding random direction");
		var rand = Random.value;
		var rotation = gameObject.transform.GetChild(0).localRotation;

		if (rand >= 0.5)
		{
			rotation.eulerAngles = new Vector2(0, 180);

			walkDirection = WalkDirection.Left;
		}
		else
		{
			rotation.eulerAngles = new Vector2(0, 0);

			walkDirection = WalkDirection.Right;
		}
		gameObject.transform.GetChild(0).localRotation = rotation;

		int movement = (int)walkDirection;
		anim.SetInteger("Movement", movement);
	}

	float AngleDir(Vector3 fwd, Vector3 targetDir, Vector3 up) {
		Vector3 perp = Vector3.Cross(fwd, targetDir);
		float dir = Vector3.Dot(perp, up);

		if (dir > 0f) {
			return 1f;
		} else if (dir < 0f) {
			return -1f;
		} else {
			return 0f;
		}
	}

}
