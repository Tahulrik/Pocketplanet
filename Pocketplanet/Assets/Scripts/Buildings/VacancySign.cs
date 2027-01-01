using UnityEngine;

namespace Buildings
{
	/// <summary>Hangs a sign on the door of a building that has nobody to work there.</summary>
	internal static class VacancySign
	{
		static readonly Color Board = new(.98f, .95f, .86f);
		static readonly Color Ink = new(.2f, .2f, .25f);
		static readonly Color Warning = new(.86f, .22f, .2f);
		static readonly DoorSign sign = new("Vacancy sign", Paint);

		public static void Show(Building building, bool visible) => sign.Show(building, visible);

		// A white board with a crossed out person.
		static Color Paint(Vector2 point)
		{
			float edge = Mathf.Max(Mathf.Abs(point.x), Mathf.Abs(point.y));
			if (edge > .97f)
				return Color.clear;
			if (edge > .8f || Mathf.Abs(point.x - point.y) < .16f)
				return Warning;
			bool head = (point - new Vector2(0f, .32f)).magnitude < .24f;
			bool shoulders = point.y > -.6f && new Vector2(point.x / .46f, (point.y + .6f) / .6f).magnitude < 1f;
			return head || shoulders ? Ink : Board;
		}
	}
}
