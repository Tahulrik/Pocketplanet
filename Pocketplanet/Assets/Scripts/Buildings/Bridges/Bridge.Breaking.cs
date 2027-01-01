using UnityEngine;

namespace Buildings
{
	// A bridge without any health left stays where it is, but nobody crosses it until it has been repaired.
	public sealed partial class Bridge
	{
		const float FallSeconds = .9f;
		const float HealthInRuins = 1f;

		float fall;

		internal bool IsBroken { get; private set; }
		internal override bool CanMove => base.CanMove && !IsBroken;

		public override void TakeDamage(float amount)
		{
			if (!IsBroken)
				base.TakeDamage(amount);
		}

		private protected override void GiveWay()
		{
			Health = HealthInRuins;
			Break();
			AudioManager.Active?.At(Cue.Stomp, transform.position, .37f, pitch: .7f);
			ArrivalNotice.Show(this, "A bridge broke", "Nobody can cross until it is repaired. Tap to see it");
			RefreshActions();
			RefreshCondition();
		}

		void Break()
		{
			IsBroken = true;
			Clear(true);
			Repaint();
		}

		// However it got its health back, a bridge in full health can be crossed again.
		void StayBroken()
		{
			if (Health >= MaxHealth)
				Reopen();
			else if (fall < 1f)
				Fall();
		}

		void Fall()
		{
			fall = Mathf.Min(1f, fall + Time.deltaTime / FallSeconds);
			BridgeSurface.Apply(Facade, sea, HasWalkway, fall);
			if (fall >= 1f)
				WaterSplash.Play(Facade, Curve, BridgeSurface.HalfGap(sea.Length) * .45f);
		}

		void Reopen()
		{
			IsBroken = false;
			fall = 0f;
			Repaint();
			RefreshActions();
			RefreshCondition();
		}
	}
}
