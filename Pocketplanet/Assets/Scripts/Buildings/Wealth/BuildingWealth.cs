using UnityEngine;

namespace Buildings
{
	internal enum WealthLevel { Abysmal, Poor, Modest, Comfortable, Wealthy }

	/// <summary>How wealthy a building is, on the CityScale. Every 40 points are a level.</summary>
	internal sealed partial class BuildingWealth
	{
		internal const int PointsPerLevel = (CityScale.Highest - CityScale.Lowest) / 5;
		const float GrowthSeconds = 120;
		const float EventSeconds = 30;
		const int OrdinaryLook = (int)WealthLevel.Modest;
		float? goal;
		(float Value, float? Goal)? real;

		public float Value { get; private set; } = CityScale.Start;
		public WealthLevel Level => LevelAt(Value);
		/// <summary>For pictures: 0 for the poorest, 2 for the way it was drawn and 4 for the richest.</summary>
		public float Look => OrdinaryLook * (1 + CityScale.Look(Value, CityScale.Highest));
		public bool IsSettling => goal.HasValue;
		public bool IsFalling => goal < Value;
		public bool CanRise => Aim < CityScale.Highest;
		public bool CanFall => Aim > CityScale.Lowest;
		float Aim => goal ?? Value;

		static WealthLevel LevelAt(float points) =>
			(WealthLevel)Mathf.Min(Mathf.FloorToInt((points - CityScale.Lowest) / PointsPerLevel), (int)WealthLevel.Wealthy);

		public void Raise() => goal = Mathf.Min(Aim + PointsPerLevel, CityScale.Highest);
		public void Lower() => goal = Mathf.Max(Aim - PointsPerLevel, CityScale.Lowest);

		public void Set(float points)
		{
			Value = Mathf.Clamp(points, CityScale.Lowest, CityScale.Highest);
			goal = null;
		}

		/// <summary>Shows this much for testing and remembers what it really is.</summary>
		public void Pretend(float points)
		{
			real ??= (Value, goal);
			Set(points);
		}

		public void StopPretending()
		{
			if (real is { } own)
				(Value, goal) = own;
			real = null;
		}

		public void Grow(float seconds) => Value = Mathf.Min(Value + seconds * PointsPerLevel / GrowthSeconds, CityScale.Highest);

		public void Settle(float seconds)
		{
			if (!goal.HasValue)
				return;
			Value = Mathf.MoveTowards(Value, goal.Value, seconds * PointsPerLevel / EventSeconds);
			if (Value == goal.Value)
				goal = null;
		}
	}
}
