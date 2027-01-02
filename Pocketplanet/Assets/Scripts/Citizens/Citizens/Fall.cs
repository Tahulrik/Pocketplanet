using Citizens.Actions;
using UnityEngine;

namespace Citizens
{
	/// <summary>Turns people so that they land on their back, away from whatever knocked them over.</summary>
	internal static class Fall
	{
		const float RightOnTop = .03f;
		const float Upright = .5f;

		internal static void AwayFrom(CitizenBehaviour person, Vector2 blow)
		{
			if (IsDown(person))
				return;
			float side = Vector2.Dot(blow - (Vector2)person.transform.position, person.transform.right);
			if (Mathf.Abs(side) < RightOnTop)
				side = Random.value - .5f;
			CitizenAction.Turn(person, side < 0f ? WalkDirection.Left : WalkDirection.Right);
		}

		// Turning someone who is already down would throw them over to their other side.
		static bool IsDown(CitizenBehaviour person) =>
			person.anim != null && Vector3.Dot(person.anim.transform.up, person.transform.up) < Upright;
	}
}
