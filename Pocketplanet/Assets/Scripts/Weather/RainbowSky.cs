using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Now and then lets a rainbow follow a rain cloud, where it is day. One at a time.</summary>
internal sealed class RainbowSky : MonoBehaviour
{
	const float ShareBehindTheCloud = .4f;

	[SerializeField, Tooltip("Seconds between two tries. CloudLook has the chance that a try gives a rainbow.")]
	float tryEvery = 5;
	[SerializeField] Vector2 lifetime = new(25, 40);
	[SerializeField, Tooltip("From the middle of the arch to its outer edge, in world units.")]
	Vector2 radius = new(3f, 4.2f);
	[SerializeField, Range(0, 1), Tooltip("How hard a cloud has to rain. Snow does not count as rain.")]
	float leastRain = .9f;

	CloudSky clouds;
	Daylight daylight;
	PlanetFrame frame;
	Rainbow rainbow;
	float nextTry;

	void Start()
	{
		clouds = FindAnyObjectByType<CloudSky>();
		if (PlanetHost.Active == null || clouds == null)
		{
			enabled = false;
			return;
		}
		frame = PlanetHost.Active.Planet.Frame;
		daylight = Daylight.For(PlanetHost.Active);
	}

	void Update()
	{
		if (Time.time < nextTry)
			return;
		nextTry = Time.time + tryEvery;
		if (rainbow == null && Random.value < clouds.RainbowChance && SunlitRainCloud() is { } cloud)
			Follow(cloud);
	}

	CloudFormation SunlitRainCloud()
	{
		CloudFormation chosen = null;
		int found = 0;
		foreach (var cloud in clouds.Formations)
			if (cloud.Rain >= leastRain && LightAt(cloud.transform.position) >= 1f && Random.Range(0, ++found) == 0)
				chosen = cloud;
		return chosen;
	}

	void Follow(CloudFormation cloud)
	{
		float behind = Mathf.Sign(cloud.Speed) * cloud.Width * ShareBehindTheCloud;
		Show(new RainbowPath(cloud.Arc - behind, cloud.Speed, Within(radius), Within(lifetime)), LightAt);
	}

	/// <summary>For the events menu: a rainbow where the camera looks, whatever the weather and the hour.</summary>
	internal void ShowInView()
	{
		if (!enabled)
			return;
		if (rainbow != null)
			Destroy(rainbow.gameObject);
		float arc = frame.ToCoord(frame.Center + (Vector2)Camera.main.transform.up).Arc;
		Show(new RainbowPath(arc, 0, Within(radius), Within(lifetime)), _ => 1f);
	}

	void Show(RainbowPath path, System.Func<Vector2, float> light)
	{
		rainbow = Rainbow.Show(clouds.transform, frame, path, light);
		EventJingles.Play(Jingle.Rainbow);
	}

	float LightAt(Vector2 place) => Rainbow.LightAtHour(daylight.HourAt(place));

	static float Within(Vector2 range) => Random.Range(range.x, range.y);
}
