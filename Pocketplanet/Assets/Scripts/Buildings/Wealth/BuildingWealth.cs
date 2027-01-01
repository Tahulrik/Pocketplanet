using Saving;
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
		(float Value, float? Goal)? real;

		// The whole part is the level, the rest the way to the next one.
		public float Value { get; private set; } = (int)WealthLevel.Modest;
		public WealthLevel Level => (WealthLevel)Mathf.FloorToInt(Value);
		public bool IsSettling => goal.HasValue;
		public bool CanRise => Aim < Top;
		public bool CanFall => Aim >= 1;
		public bool HasAny => Aim > 0;
		float Aim => goal ?? Value;

		public void Raise() => goal = Mathf.Min(Aim + 1, Top);
		public void Lower() => goal = Mathf.Max(Aim - 1, 0);

		public void Set(WealthLevel level)
		{
			Value = (int)level;
			goal = null;
		}

		/// <summary>Shows this level for testing and remembers what it really is.</summary>
		public void Pretend(WealthLevel level)
		{
			real ??= (Value, goal);
			Set(level);
		}

		public void StopPretending()
		{
			if (real is { } own)
				(Value, goal) = own;
			real = null;
		}

		public void Save(SavedValues to)
		{
			var (value, aim) = real ?? (Value, goal);
			to.Set("wealth", value);
			if (aim.HasValue)
				to.Set("wealthGoal", aim.Value);
		}

		public void Load(SavedValues from)
		{
			Value = Mathf.Clamp(from.Number("wealth", Value), 0, Top);
			goal = from.Has("wealthGoal") ? Mathf.Clamp(from.Number("wealthGoal"), 0, Top) : null;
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
