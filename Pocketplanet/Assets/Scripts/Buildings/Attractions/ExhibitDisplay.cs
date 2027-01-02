using UnityEngine;

namespace Buildings
{
	internal sealed class ExhibitDisplay : MonoBehaviour
	{
		ParkBuilding park;
		Exhibit exhibit;
		SpriteRenderer part;
		Sprite[] frames;
		int shown;

		internal void Set(ParkBuilding owner, Exhibit choice)
		{
			park = owner;
			exhibit = choice;
			part = GetComponent<SpriteRenderer>();
			frames = ExhibitArt.Load(choice);
			shown = ExhibitArt.Frame(choice);
			part.sprite = frames[shown];
		}

		void Update()
		{
			int frame = ExhibitArt.Frame(exhibit);
			if (frame == shown)
				return;
			part.sprite = frames[shown = frame];
			ParkAudio.Frame(park, exhibit, frame, transform.position);
		}
	}
}
