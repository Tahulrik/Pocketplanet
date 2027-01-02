using Citizens.Actions;
using UnityEngine;

namespace Citizens
{
	// Small signs of life on top of the body animation: people blink, glance around, look where they walk
	// and move at slightly different tempos. Eyes stay shut while someone has fainted.
	[DisallowMultipleComponent]
	public sealed class CitizenLife : MonoBehaviour
	{
		const string EyesPath = "GraphicsParent/Graphics/Close/Bodypart/Eyes";
		const float EyeHeight = 0.021f;
		const float ClosedScale = 0.15f;
		const float BlinkSeconds = 0.13f;
		const float GlanceDistance = 0.006f;
		const float RaisedEyes = 0.005f;
		const float WalkingThreshold = 0.0002f;

		CitizenBehaviour person;
		Transform graphics;
		Transform eyes;
		SpriteRenderer eyeSprite;
		Vector3 lastPosition;
		float nextBlink;
		float nextGlance;
		float gaze;

		void Start()
		{
			person = GetComponent<CitizenBehaviour>();
			graphics = transform.GetChild(0);
			eyes = transform.Find(EyesPath);
			if (eyes != null)
				eyeSprite = eyes.GetComponent<SpriteRenderer>();
			if (person.anim != null)
				person.anim.speed = Random.Range(0.88f, 1.12f);
			lastPosition = transform.position;
			nextBlink = Time.time + Random.Range(0f, 4f);
			enabled = eyeSprite != null;
		}

		void LateUpdate()
		{
			var travelled = graphics.InverseTransformVector(transform.position - lastPosition).x;
			lastPosition = transform.position;
			if (!eyeSprite.isVisible)
				return;
			UpdateGaze(travelled);
			var openness = AreClosed() ? ClosedScale : 1f;
			eyes.localScale = new Vector3(1f, openness, 1f);
			eyes.localPosition = new Vector3(gaze * GlanceDistance, EyeHeight * (1f - openness) + (LooksUp ? RaisedEyes : 0f), 0f);
		}

		bool LooksUp => person.CurrentAction is Sightseeing { LooksUp: true };

		void UpdateGaze(float travelled)
		{
			if (person.CurrentAction is Sightseeing { IsLooking: true })
				gaze = 1f;
			else if (Mathf.Abs(travelled) > WalkingThreshold)
			{
				gaze = Mathf.Sign(travelled);
				nextGlance = Time.time + 1f;
			}
			else if (Time.time >= nextGlance)
			{
				gaze = Random.Range(-1, 2);
				nextGlance = Time.time + Random.Range(1.2f, 4f);
			}
		}

		bool AreClosed()
		{
			var status = person.stats.CurrentStatus;
			if (status == Status.Incapacitated || status == Status.Dead)
				return true;
			if (Time.time > nextBlink + BlinkSeconds)
				nextBlink = Time.time + Random.Range(2f, 6f);
			return Time.time >= nextBlink;
		}
	}
}
