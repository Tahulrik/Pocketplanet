using UnityEngine;

namespace Buildings
{
	/// <summary>Something that only stands on an attraction at one of its levels.</summary>
	internal sealed class LevelPart : MonoBehaviour
	{
		[SerializeField] int level = 1;

		internal int Level => level;
	}
}
