using UnityEngine;
using Citizens;
using Citizens.Actions;

public class Blockzilla_AnimationCaller : MonoBehaviour {

	public float StompAttackDamage = 10;
	public float StompAttackRange = 1f;

	const float SlamReach = 1.7f;

	[SerializeField] Transform mouth;

	public void WalkImpact()
	{
		var hits = Physics2D.OverlapCircleAll(transform.position, StompAttackRange);
		foreach (Collider2D hit in hits)
		{
			var damageable = hit.transform.root.GetComponent<Damageable>();

			if (damageable == null)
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

				citizen.CurrentAction = new StunAction(citizen, citizen.gameObject, Random.Range(4f, 8f), gameObject.transform.position, action);
			}

			damageable.TakeDamage(StompAttackDamage);
		}

		GroundImpact.Play(transform.root, StompAttackRange);
		AudioManager.Active?.At(Cue.Stomp, transform.position, .29f);
		PlanetDistricts.Current?.Impact(transform.position, StompAttackRange, StompAttackDamage);
	}

	public void ChargeBreath() => BlockzillaBreath.Charge(mouth);

	public void AttackParticle ()
	{
		BlockzillaBreath.Fire(mouth);
		AudioManager.Active?.At(Cue.Swipe, transform.position, .5f, pitch: .7f);
	}

	public void SlamImpact()
	{
		GroundImpact.Play(transform.root, SlamReach);
		AudioManager.Active?.At(Cue.Stomp, transform.position, .5f, pitch: .8f);
	}

	public void SweepTail()
	{
		TailSweep.Play(transform.parent);
		AudioManager.Active?.At(Cue.Swipe, transform.position, .37f);
	}

	public void SpitFireball(float distance)
	{
		var body = transform.root;
		float facing = Mathf.Sign(Vector3.Dot(mouth.position - body.position, body.right));
		Fireball.Spit(mouth.position, body, facing * distance);
		AudioManager.Active?.At(Cue.Swipe, mouth.position, .3f, pitch: 1.3f);
	}
}
