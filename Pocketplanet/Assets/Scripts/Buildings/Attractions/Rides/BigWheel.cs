using UnityEngine;

namespace Buildings
{
	/// <summary>The cabins of a big wheel. Its pictures turn it by one cabin, so the cabins are followed by counting pictures.</summary>
	[RequireComponent(typeof(PictureLoop))]
	internal sealed class BigWheel : Ride
	{
		const int Cabins = 8;
		const float Radius = .33f;
		const float Floor = -.06f;
		const float Lowest = 270f;

		PictureLoop turning;

		internal override int Seats => Cabins;
		internal override int Order => -2;
		internal override float Seconds => Cabins * turning.Seconds;
		float PictureTurn => 360f / (Cabins * turning.Count);

		void Awake() => turning = GetComponent<PictureLoop>();

		internal override bool CanBoard(int cabin) => Mathf.Abs(Mathf.DeltaAngle(AngleOf(cabin), Lowest)) < PictureTurn / 2f;
		internal override bool IsOver(int cabin, float time) => time >= Seconds;

		internal override RidePose? PoseAt(int cabin, float time)
		{
			float angle = AngleOf(cabin) * Mathf.Deg2Rad;
			return new RidePose(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Radius + Vector2.up * Floor, cabin % 2 == 0);
		}

		// It turns clockwise.
		float AngleOf(int cabin) => (cabin * turning.Count - turning.Shown) % (Cabins * turning.Count) * PictureTurn;
	}
}
