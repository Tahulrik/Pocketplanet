using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>The sun while it rises or sets where somebody stands.</summary>
	internal sealed class LowSun : Attraction
	{
		const float Sunset = 90f;
		const float Sunrise = 270f;
		const float Before = 15f;
		const float After = 5f;

		readonly Daylight daylight;
		readonly Vector2 place;

		internal LowSun(Daylight daylight, Vector2 place)
		{
			this.daylight = daylight;
			this.place = place;
		}

		internal override bool IsThere
		{
			get
			{
				float hour = daylight.HourAt(place);
				return hour > Sunset - Before && hour < Sunset + After || hour > Sunrise - After && hour < Sunrise + Before;
			}
		}

		internal override float Arc => Reach.Frame.ToCoord(daylight.Sun.position).Arc;
		internal override bool IsFarAway => true;
	}
}
