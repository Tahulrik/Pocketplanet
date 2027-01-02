using UnityEngine;

namespace Citizens
{
	// Steps follow the ground a person really covers: nobody glides along standing still or marches on the spot.
	[DisallowMultipleComponent]
	public sealed class CitizenGait : MonoBehaviour
	{
		static readonly int Movement = Animator.StringToHash("Movement");
		static readonly int Pace = Animator.StringToHash("Pace");

		const float CycleSeconds = 0.8f;
		const float GroundPerCycle = 0.3f;
		const float SlowestPace = 0.6f;
		const float FastestPace = 3f;
		const float StandingSpeed = 0.03f;
		const float HaltSeconds = 0.1f;
		const float LongestStep = 0.5f;

		Animator body;
		Vector3 lastPosition;
		float movedAt = float.NegativeInfinity;

		void Start()
		{
			body = GetComponent<CitizenBehaviour>().anim;
			lastPosition = transform.position;
		}

		void LateUpdate()
		{
			float covered = Vector3.Distance(transform.position, lastPosition);
			lastPosition = transform.position;
			if (Time.deltaTime <= 0f || covered > LongestStep || !body.isInitialized)
				return;
			float speed = covered / Time.deltaTime;
			if (speed > StandingSpeed)
			{
				movedAt = Time.time;
				body.SetFloat(Pace, Mathf.Clamp(speed * CycleSeconds / GroundPerCycle, SlowestPace, FastestPace));
			}
			body.SetInteger(Movement, Time.time - movedAt < HaltSeconds ? 1 : 0);
		}
	}
}
