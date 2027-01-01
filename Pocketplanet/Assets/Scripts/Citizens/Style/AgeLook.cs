using UnityEngine;

namespace Citizens
{
	/// <summary>What the years do to hair and skin. Age changes nothing else.</summary>
	internal static class AgeLook
	{
		public const int Youngest = 18;
		public const int Oldest = 90;
		const float FirstGray = 45f;
		const float AllWhite = 80f;
		const float YoungCity = 1.5f;
		static readonly int[] LinesFrom = { 45, 60, 75 };
		static readonly Color White = new Color32(232, 234, 238, 255);

		/// <summary>An age for somebody new. Young people are a little more common.</summary>
		public static int Roll() => Mathf.RoundToInt(Mathf.Lerp(Youngest, Oldest, Mathf.Pow(Random.value, YoungCity)));

		public static Color Hair(Color natural, int age) => Color.Lerp(natural, White, Mathf.InverseLerp(FirstGray, AllWhite, age));

		/// <summary>The lines in the face, or nothing for the young.</summary>
		public static Sprite Lines(int age)
		{
			int stage = 0;
			while (stage < LinesFrom.Length && age >= LinesFrom[stage])
				stage++;
			return stage == 0 ? null : FaceParts.Find("Age_" + stage);
		}
	}
}
