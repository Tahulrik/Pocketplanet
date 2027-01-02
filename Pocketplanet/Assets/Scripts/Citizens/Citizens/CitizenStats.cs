using UnityEngine;

namespace Citizens
{
	public enum Status
	{
		Alive = 4,
		Arrested = 3,
		Injured = 1,
		Incapacitated = 0,
		Dead = 2
	}

	public class CitizenStats : Damageable {

		public delegate void CallParamedic(GameObject GO);

		public static event CallParamedic Injured;
		public static event CallParamedic Incapacitated;

		const float InjuredShare = .3f;
		const float WakingShare = .4f;
		const float FaintDuration = 120f;

		public Status CurrentStatus = Status.Alive;

		float fainted;
		internal float FaintedSeconds => fainted;

		internal void ResumeFaint(float elapsed)
		{
			Sedate();
			fainted = Mathf.Clamp(elapsed, 0, FaintDuration);
		}

		void Update()
		{
#if UNITY_EDITOR || DEVELOPMENT_BUILD
			if (!CityInterior.IsOpen && Input.GetKeyDown (KeyCode.Space))
				TakeDamage (10);
#endif
			if (CurrentStatus != Status.Incapacitated)
				return;
			fainted += Time.deltaTime;
			if (fainted >= FaintDuration)
				Recover(MaxHealth * WakingShare);
		}

		public override void TakeDamage(float amount)
		{
			if (CurrentStatus is Status.Arrested or Status.Incapacitated || GodMode.Protects(this))
				return;
			Health = Mathf.Clamp (Health - amount, 0, MaxHealth);
			CheckHealthStatus();
			if (CurrentStatus == Status.Incapacitated && TryGetComponent<Citizen_Civilian>(out _))
				GetComponent<PersonMood>().LoseBuffs();
			if (CurrentStatus != Status.Alive)
				CallForHelp();
		}

		/// <summary>Whoever faints from it falls away from where it came from.</summary>
		internal void TakeDamageFrom(Vector2 origin, float amount)
		{
			bool wasFainted = CurrentStatus == Status.Incapacitated;
			TakeDamage(amount);
			if (!wasFainted && CurrentStatus == Status.Incapacitated)
				Fall.AwayFrom(GetComponent<CitizenBehaviour>(), origin);
		}

		public void CheckHealthStatus()
		{
			if (CurrentStatus == Status.Arrested)
				return;
			bool wasFainted = CurrentStatus == Status.Incapacitated;
			CurrentStatus = Health <= 0 ? Status.Incapacitated
				: Health <= MaxHealth * InjuredShare ? Status.Injured : Status.Alive;
			if (!wasFainted)
				fainted = 0;
		}

		internal void CallForHelp()
		{
			if (CurrentStatus == Status.Incapacitated)
				Incapacitated?.Invoke(gameObject);
			else if (CurrentStatus == Status.Injured)
				Injured?.Invoke(gameObject);
		}

		internal void StayAsleep() => fainted = 0;

		/// <summary>Stops an injured person for the medic. Without one they wake up like anyone who fainted.</summary>
		internal void FallAsleep()
		{
			if (CurrentStatus == Status.Injured)
				Sedate();
		}

		internal void Sedate()
		{
			CurrentStatus = Status.Incapacitated;
			fainted = 0;
		}

		internal void EndArrest()
		{
			if (CurrentStatus != Status.Arrested)
				return;
			CurrentStatus = Status.Alive;
			CheckHealthStatus();
		}

		internal void Recover(float amount)
		{
			Health = Mathf.Min(Mathf.Max(Health, 0) + amount, MaxHealth);
			CheckHealthStatus();
			var body = GetComponent<CitizenBehaviour>().anim;
			if (body.isInitialized)
				body.SetBool("Stunned", false);
		}
	}
}
