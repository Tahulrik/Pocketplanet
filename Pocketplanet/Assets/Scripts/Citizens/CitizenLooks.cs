using UnityEngine;

namespace Citizens
{
	/// <summary>Gives one citizen the face, body and clothes of another.</summary>
	internal static class CitizenLooks
	{
		static readonly string[] Parts = { "Bodypart", "Clothes", "Accessories" };

		public static void Copy(CitizenBehaviour from, CitizenBehaviour to)
		{
			to.name = from.name;
			if (to.TryGetComponent<Citizen>(out var body) && from.TryGetComponent<Citizen>(out var original))
				body.gender = original.gender;
			foreach (string part in Parts)
				CopyPart(from.transform.Find($"{WorkUniform.LooksPath}/{part}"), to.transform.Find($"{WorkUniform.LooksPath}/{part}"));
			CitizenStyle.Of(to).CopyFrom(CitizenStyle.Of(from), from);
		}

		static void CopyPart(Transform from, Transform to)
		{
			to.gameObject.SetActive(from.gameObject.activeSelf);
			to.SetLocalPositionAndRotation(from.localPosition, from.localRotation);
			to.localScale = from.localScale;
			if (from.TryGetComponent<SpriteRenderer>(out var original) && to.TryGetComponent<SpriteRenderer>(out var copy))
			{
				copy.sprite = original.sprite;
				copy.color = original.color;
				copy.flipX = original.flipX;
			}
			for (int i = 0; i < from.childCount && i < to.childCount; i++)
				CopyPart(from.GetChild(i), to.GetChild(i));
		}
	}
}
