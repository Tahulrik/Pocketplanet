using UnityEngine;

namespace PocketPlanet.Planet
{
    public class CloudFormation : MonoBehaviour
    {
        public const string CloudTag = "Cloud";
        public const string RainTag = "Rain";

        PlanetFrame frame;
        RainShower rain;
        CloudProfile profile;
        CloudFlight flight;
        float arc;
        float age;
        float shower;

        public float Arc => arc;
        public float Speed => flight.Speed;
        public float Width { get; private set; }
        public float Height => flight.Height;
        public float Bottom => profile.Bottom;

        /// <summary>How hard it rains, from 0 to 1. Snow does not count.</summary>
        public float Rain => rain != null ? shower * rain.Wetness : 0f;

        public void Begin(PlanetFrame planetFrame, CloudShape shape, CloudFlight path, Color tint, int sortingOrder)
        {
            frame = planetFrame;
            flight = path;
            Width = shape.Width;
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
            shower = Mathf.InverseLerp(.6f, 1f, growth);
            if (rain != null)
                rain.SetIntensity(shower);
        }
    }
}
