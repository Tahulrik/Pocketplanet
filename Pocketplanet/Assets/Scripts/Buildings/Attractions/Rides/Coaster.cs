using UnityEngine;

namespace Buildings
{
	/// <summary>The cars of a rollercoaster. They wait for riders, then ride to the end of the track and back, faster the lower they are.</summary>
	internal sealed class Coaster : Ride
	{
		const int CarGap = 12;
		const float SlowestPoints = 22f;
		const float FastestPoints = 130f;
		const float Pixel = .01f;
		const float Floor = .01f;
		const float BoardingSeconds = 2.5f;

		[Tooltip("Points at equal distances along the track.")]
		[SerializeField] Vector2[] track;
		[Tooltip("For each point, whether something stands in front of it.")]
		[SerializeField] bool[] covered;
		[SerializeField] SpriteRenderer[] cars;

		AttractionBuilding park;
		float top;
		float place;
		float boarding = BoardingSeconds;
		float longest;
		int heading = 1;

		internal override int Seats => cars.Length;
		internal override int Order => -2;
		internal override float Seconds => longest;
		int Last => track.Length - 1;
		int Length => CarGap * (cars.Length - 1);
		bool IsBoarding => boarding > 0f;

		void Awake()
		{
			park = GetComponentInParent<AttractionBuilding>();
			foreach (var point in track)
				top = Mathf.Max(top, point.y);
			place = Length;
			longest = BoardingSeconds;
			for (int point = Length; point < Last; point++)
				longest += 2f / SpeedAt(point);
		}

		internal override bool CanBoard(int car) => IsBoarding;
		internal override bool IsOver(int car, float time) => time > BoardingSeconds && IsBoarding;

		internal override RidePose? PoseAt(int car, float time) =>
			cars[car].enabled ? new RidePose((Vector2)cars[car].transform.localPosition + Vector2.up * Floor, heading < 0) : null;

		void Update()
		{
			if (IsBoarding)
			{
				boarding -= Time.deltaTime;
				if (!IsBoarding)
					ParkAudio.Outside(park, CityCue.CoasterLift, transform.position, 6);
			}
			else
				Move();
			for (int i = 0; i < cars.Length; i++)
				Put(cars[i], (int)place - i * CarGap);
		}

		void Move()
		{
			float previous = SpeedAt((int)place);
			place = Mathf.Clamp(place + heading * SpeedAt((int)place) * Time.deltaTime, Length, Last);
			if (previous < 60 && SpeedAt((int)place) >= 60)
			{
				bool occupied = park && park.TryGetComponent<AttractionCrowd>(out var crowd) && crowd.HasRider(this);
				var cue = heading < 0 && occupied ? CityCue.CoasterCheers : CityCue.Coaster;
				ParkAudio.Outside(park, cue, cars[cars.Length / 2].transform.position, 5);
			}
			if (place >= Last)
				heading = -1;
			else if (heading < 0 && place <= Length)
			{
				heading = 1;
				boarding = BoardingSeconds;
			}
		}

		// The middle of the train decides.
		float SpeedAt(int front) =>
			Mathf.Lerp(FastestPoints, SlowestPoints, track[Mathf.Clamp(front - Length / 2, 0, Last)].y / top);

		void Put(SpriteRenderer car, int point)
		{
			car.enabled = !covered[point];
			car.transform.localPosition = new Vector2(Snap(track[point].x), Snap(track[point].y));
		}

		static float Snap(float value) => Mathf.Round(value / Pixel) * Pixel;
	}
}
