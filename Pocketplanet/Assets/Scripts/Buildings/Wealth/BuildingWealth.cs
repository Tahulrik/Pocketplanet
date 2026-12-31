using UnityEngine;

namespace Buildings
{
	internal enum WealthLevel { Abysmal, Poor, Modest, Comfortable, Wealthy }

	internal sealed class BuildingWealth
	{
		const float GrowthSeconds = 120;
		const float EventSeconds = 30;
		const int Top = (int)WealthLevel.Wealthy;
		float? goal;

		// The whole part is the level, the rest the way to the next one.
		public float Value { get; private set; } = (int)WealthLevel.Modest;
		public WealthLevel Level => (WealthLevel)Mathf.FloorToInt(Value);
		public bool IsSettling => goal.HasValue;
		public bool CanRise => Aim < Top;
		public bool CanFall => Aim >= 1;
		float Aim => goal ?? Value;

		public void Raise() => goal = Mathf.Min(Aim + 1, Top);
		public void Lower() => goal = Mathf.Max(Aim - 1, 0);

		public void Set(WealthLevel level)
		{
			Value = (int)level;
			goal = null;
		}

		public void Grow(float seconds) => Value = Mathf.Min(Value + seconds / GrowthSeconds, Top);

		public void Settle(float seconds)
		{
			if (!goal.HasValue)
				return;
			Value = Mathf.MoveTowards(Value, goal.Value, seconds / EventSeconds);
			if (Value == goal.Value)
				goal = null;
		}
	}
}
