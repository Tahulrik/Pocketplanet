using UnityEngine;

namespace Citizens
{
	// How strongly something is still felt. It fades, and only something stronger than what is left starts it again.
	internal sealed partial class FadingMood
	{
		const float Seconds = 180f;
		int gained;
		float start;

		public void Begin(int bonus, float now)
		{
			if (bonus <= 0 || bonus < BonusAt(now))
				return;
			gained = bonus;
			start = now;
		}

		public int BonusAt(float now) => Mathf.CeilToInt(gained * Mathf.Clamp01(1f - (now - start) / Seconds));
	}
}
