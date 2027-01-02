using UnityEngine;
using Citizens;
using Citizens.Actions;

public class Blockzilla_AnimationCaller : MonoBehaviour {

	public float StompAttackDamage = 10;
	public float StompAttackRange = 1f;

	const float SlamReach = 1.7f;

	[SerializeField] Transform mouth;

	float Facing => Mathf.Sign(Vector3.Dot(mouth.position - transform.root.position, transform.root.right));

	public void WalkImpact()
	{
		var hits = Physics2D.OverlapCircleAll(transform.position, StompAttackRange);
		foreach (Collider2D hit in hits)
		{
			var damageable = hit.transform.root.GetComponent<Damageable>();

			if (damageable == null || damageable is Buildings.Building)
			{
				continue;
			}
			if (damageable.GetType() == typeof(BlockZillaBehaviour) || GodMode.Protects(damageable)) {
				continue;
			}

			if (damageable.GetComponent<CitizenStats>())
			{
				var citizen = damageable.GetComponent<CitizenBehaviour>();
				if (citizen.GetType() == typeof(Citizen_Blockman)) {
					continue;
				}
				var action = citizen.CurrentAction;

				citizen.CurrentAction = new StunAction(citizen, citizen.gameObject, Random.Range(4f, 8f), transform.root.position, action);
			}

			damageable.TakeDamage(StompAttackDamage);
		}
		AreaHit.Around(transform.position, StompAttackRange, BlockzillaRules.StepOnBuilding);

		GroundImpact.Play(transform.root, StompAttackRange);
		AudioManager.Active?.At(Cue.Stomp, transform.position, .29f);
		PlanetDistricts.Current?.Impact(transform.position, StompAttackRange, BlockzillaRules.StepOnBuilding);
	}

	public void ChargeBreath()
	{
		BlockzillaBreath.Charge(mouth);
		AudioManager.Active?.At(Cue.Charge, mouth.position, .22f);
	}

	public void AttackParticle ()
	{
		BlockzillaBreath.Fire(mouth);
		StrikeAhead(BlockzillaBreath.Reach);
		AudioManager.Active?.At(Cue.Plasma, mouth.position, .4f, pitch: .88f);
	}

	void StrikeAhead(float reach)
	{
		var body = transform.root;
		var middle = body.position + body.right * (Facing * reach * .5f);
		KnockDown.Within(middle, reach * .5f, body.position);
		AreaHit.Around(middle, reach * .5f, BlockzillaRules.Lightning, ignites: true);
	}

	public void SlamImpact()
	{
		GroundImpact.Play(transform.root, SlamReach);
		KnockDown.Around(transform.root.position, SlamReach);
		AreaHit.Around(transform.root.position, SlamReach, BlockzillaRules.Slam);
		AudioManager.Active?.At(Cue.Stomp, transform.position, .5f, pitch: .8f);
	}

	public void SweepTail()
	{
		TailSweep.Play(transform.parent);
		KnockDown.Around(transform.root.position, TailSweep.Reach);
		AreaHit.Around(transform.root.position, TailSweep.Reach, BlockzillaRules.TailSweep);
		AudioManager.Active?.At(Cue.Swipe, transform.position, .37f);
	}

	public void SpitFireball(float distance)
	{
		Fireball.Spit(mouth.position, transform.root, Facing * distance);
		AudioManager.Active?.At(Cue.Fireball, mouth.position, .32f);
	}
}
