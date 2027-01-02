using UnityEngine;

namespace Buildings
{
	/// <summary>How wealthy a building looks. People and workplaces have levels from 0 to 3, this is only for pictures and for the city's reading.</summary>
	internal enum WealthLevel { Abysmal, Poor, Modest, Comfortable, Wealthy }

	/// <summary>How wealthy a building is, on the CityScale. It follows the level it stands for, and events push it up or down for a while.</summary>
	internal sealed partial class BuildingWealth
	{
		internal const int PointsPerLevel = (CityScale.Highest - CityScale.Lowest) / 5;
		const float ChangeSeconds = 30;
		const float WearOffSeconds = 360;
		const int OrdinaryLook = (int)WealthLevel.Modest;
		float standing = CityScale.Start;
		float push;
		float? real;

		public float Value { get; private set; } = CityScale.Start;
		public WealthLevel Level => LevelAt(Value);
		/// <summary>For pictures: 0 for the poorest, 2 for the way it was drawn and 4 for the richest.</summary>
		public float Look => LookAt(Value);
		internal static float LookAt(float points) => OrdinaryLook * (1 + CityScale.Look(points, CityScale.Highest));
		public bool IsRising => Goal > Value;
		public bool IsFalling => Goal < Value;
		public bool CanRise => Goal < CityScale.Highest;
		public bool CanFall => Goal > CityScale.Lowest;
		float Goal => standing + push;

		static WealthLevel LevelAt(float points) =>
			(WealthLevel)Mathf.Min(Mathf.FloorToInt((points - CityScale.Lowest) / PointsPerLevel), (int)WealthLevel.Wealthy);

		public void Raise() => Push(PointsPerLevel);
		public void Lower() => Push(-PointsPerLevel);

		void Push(float points) => push = Mathf.Clamp(Goal + points, CityScale.Lowest, CityScale.Highest) - standing;

		public void Set(float points) => Value = Mathf.Clamp(points, CityScale.Lowest, CityScale.Highest);

		/// <summary>Shows this much for testing and remembers what it really is.</summary>
		public void Pretend(float points)
		{
			real ??= Value;
			Set(points);
		}

		public void StopPretending()
		{
			Value = real ?? Value;
			real = null;
		}

		/// <summary>Moves towards the points of the level it stands for. What an event took only comes back when it recovers.</summary>
		public void Follow(float points, float seconds, bool recovers)
		{
			standing = points;
			if (push > 0f || recovers)
				push = Mathf.MoveTowards(push, 0f, seconds * PointsPerLevel / WearOffSeconds);
			push = Mathf.Clamp(Goal, CityScale.Lowest, CityScale.Highest) - standing;
			Value = Mathf.MoveTowards(Value, Goal, seconds * PointsPerLevel / ChangeSeconds);
		}
	}
}
