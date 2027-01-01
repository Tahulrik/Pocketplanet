using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Citizens
{
	internal enum FacePart
	{
		Brows, Mouth, Marks
	}

	/// <summary>Pictures that go on top of a face, next to the parts people are put together from.</summary>
	internal static class FaceParts
	{
		static Dictionary<string, Sprite> pictures;

		static Dictionary<string, Sprite> Pictures => pictures ??= Resources.LoadAll<Sprite>("FaceParts").ToDictionary(picture => picture.name);

		public static Sprite Find(string name) => name != null && Pictures.TryGetValue(name, out var picture) ? picture : null;

		/// <summary>The patch of skin that goes under it. Marks need none.</summary>
		public static Sprite Cover(FacePart part) => Find("Cover_" + part);

		public static IEnumerable<Sprite> For(FacePart part) =>
			Pictures.Values.Where(picture => picture.name.StartsWith(part + "_")).OrderBy(picture => picture.name);
	}
}
