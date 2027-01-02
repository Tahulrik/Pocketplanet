using UnityEngine;

namespace Buildings
{
	/// <summary>Something at an attraction that visitors are seen on. Places are measured from the ride itself.</summary>
	internal abstract class Ride : MonoBehaviour
	{
		internal abstract int Seats { get; }
		/// <summary>The longest that one turn takes.</summary>
		internal abstract float Seconds { get; }
		internal abstract int Order { get; }
		internal abstract bool CanBoard(int seat);
		internal abstract bool IsOver(int seat, float time);
		/// <summary>Null while something hides whoever sits there.</summary>
		internal abstract RidePose? PoseAt(int seat, float time);
	}

	internal readonly struct RidePose
	{
		internal Vector2 Feet { get; }
		internal bool FacesLeft { get; }

		internal RidePose(Vector2 feet, bool facesLeft)
		{
			Feet = feet;
			FacesLeft = facesLeft;
		}
	}
}
