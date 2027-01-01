using UnityEngine;

namespace Citizens
{
	// Happy people hop now and then, more often the happier they are.
	[DisallowMultipleComponent]
	public sealed class CitizenCheer : MonoBehaviour
	{
		internal const int HappyFrom = 25;
		const float HappiestFrom = 60;
		const float HopHeight = 0.05f;
		const float HopSeconds = 0.3f;
		const float LongestWait = 9f;
		const float ShortestWait = 2.5f;

		CitizenBehaviour person;
		Transform graphics;
		float nextHop;
		bool hopping;

		void Start()
		{
			person = GetComponent<CitizenBehaviour>();
			graphics = transform.GetChild(0);
			nextHop = Time.time + Random.Range(0f, LongestWait);
		}

		void LateUpdate()
		{
			if (Time.time < nextHop)
				return;
			if (!hopping && !IsCheerful())
			{
				nextHop = Time.time + LongestWait * 0.5f;
				return;
			}
			hopping = true;
			float progress = (Time.time - nextHop) / HopSeconds;
			if (progress >= 1f || person.isStunned)
				Land();
			else
				SetHeight(Mathf.Sin(progress * Mathf.PI) * HopHeight);
		}

		void OnDisable()
		{
			if (hopping && graphics != null)
				SetHeight(0f);
			hopping = false;
		}

		void Land()
		{
			hopping = false;
			SetHeight(0f);
			float joy = Mathf.InverseLerp(HappyFrom, HappiestFrom, person.mood.Happiness);
			nextHop = Time.time + Mathf.Lerp(LongestWait, ShortestWait, joy) * Random.Range(0.7f, 1.3f);
		}

		bool IsCheerful() => !person.inBuilding && !person.isStunned &&
			person.stats.CurrentStatus == Status.Alive && person.mood.Happiness >= HappyFrom;

		void SetHeight(float height) => graphics.localPosition = new Vector3(0f, height, 0f);
	}
}
