using UnityEngine;

namespace PocketPlanet.Planet
{
    public class CloudFormation : MonoBehaviour
    {
        public const string CloudTag = "Cloud";
        public const string RainTag = "Rain";

        PlanetFrame frame;
        RainShower rain;
        Rainbow rainbow;
        CloudProfile profile;
        CloudFlight flight;
        float arc;
        float age;

        public float Height => flight.Height;
        public float Bottom => profile.Bottom;

        public void Begin(PlanetFrame planetFrame, CloudShape shape, CloudFlight path, Color tint, int sortingOrder)
        {
            frame = planetFrame;
            flight = path;
            arc = flight.Arc;
            age = flight.StartAge;
            var mesh = EffectMesh.Create(transform, "Cloud", sortingOrder);
            profile = new CloudProfile(mesh, shape, frame.Radius + Height, tint);
            gameObject.AddComponent<AirborneAgent>().SetTags(CloudTag);
            Apply();
        }

        public RainShower StartRain()
        {
            rain = gameObject.AddComponent<RainShower>();
            GetComponent<AirborneAgent>().SetTags(CloudTag, RainTag);
            return rain;
        }

        public void AddRainbow(float cloudWidth, int sortingOrder)
        {
            rainbow = gameObject.AddComponent<Rainbow>();
            rainbow.Begin(cloudWidth, sortingOrder);
        }

        void Update()
        {
            age += Time.deltaTime;
            arc = ArcRange.Wrap(arc + flight.Speed * Time.deltaTime, frame.Circumference);
            if (age >= flight.Lifetime)
            {
                Destroy(gameObject);
                return;
            }
            Apply();
        }

        void Apply()
        {
            transform.SetPositionAndRotation(frame.ToWorld(new PlanetCoord(arc, Height)), frame.UprightRotation(arc));
            float growth = profile.Draw(age, flight);
            if (rain != null)
                rain.SetIntensity(Mathf.InverseLerp(.6f, 1f, growth));
            if (rainbow != null)
                rainbow.SetIntensity(Mathf.InverseLerp(.5f, 1f, growth));
        }
    }
}
