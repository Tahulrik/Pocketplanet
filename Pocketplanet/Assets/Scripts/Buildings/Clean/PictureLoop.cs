using UnityEngine;

namespace Buildings
{
	/// <summary>A moving part of a building that steps through its pictures, so that it stays on the pixel grid.</summary>
	[RequireComponent(typeof(SpriteRenderer))]
	internal sealed class PictureLoop : MonoBehaviour
	{
		[SerializeField] Sprite[] pictures;
		[SerializeField] float picturesPerSecond = 8f;
		[SerializeField] int first;
		[Tooltip("How long it waits after the last picture.")]
		[SerializeField] float restSeconds;
		[Tooltip("Otherwise nothing is shown while it waits.")]
		[SerializeField] bool showsFirstAtRest;

		SpriteRenderer part;

		internal int Count => pictures.Length;
		/// <summary>For one round through its pictures.</summary>
		internal float Seconds => pictures.Length / picturesPerSecond;
		/// <summary>How many pictures it has shown since the start, when it never rests.</summary>
		internal int Shown => Mathf.FloorToInt(Time.time * picturesPerSecond);

		AttractionBuilding owner;
		CityCue? cue;
		int last;

		void Awake()
		{
			part = GetComponent<SpriteRenderer>();
			cue = name switch
			{
				"BigWheel" => CityCue.RideBell,
				"PyramidWater" => CityCue.Cascade,
				"Telescope" => CityCue.Telescope,
				"CasinoLights" or "TallCasinoLights" or "GrandCasinoLights" => CityCue.Casino,
				_ => null
			};
			if (cue.HasValue)
				owner = GetComponentInParent<AttractionBuilding>();
		}

		void Update()
		{
			float length = pictures.Length / picturesPerSecond + restSeconds;
			int picture = Mathf.FloorToInt(Time.time % length * picturesPerSecond);
			if (cue is { } sound && picture == 0 && last != 0)
				ParkAudio.Outside(owner, sound, transform.position, 15);
			last = picture;
			part.sprite = picture < pictures.Length ? pictures[(picture + first) % pictures.Length]
				: showsFirstAtRest ? pictures[first] : null;
		}
	}
}
