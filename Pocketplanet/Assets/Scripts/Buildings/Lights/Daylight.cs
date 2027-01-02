using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    // The sun circles the planet, so every place has its own time of day.
    [DisallowMultipleComponent]
    internal sealed class Daylight : MonoBehaviour
    {
        public const float Noon = 0f;
        public const float FullTurn = 360f;
        internal const float Sunset = 90f;
        internal const float Midnight = 180f;
        internal const float Sunrise = 270f;

        Transform sun;
        float turning = 1f;

        public static Daylight For(PlanetHost planet) =>
            planet.TryGetComponent(out Daylight daylight) ? daylight : planet.gameObject.AddComponent<Daylight>();

        /// <summary>None on a planet without a sky.</summary>
        internal Transform Sun => sun;

        /// <summary>The hour the sun was stopped at. Null while it moves by itself.</summary>
        internal float? Held { get; private set; }

        /// <summary>Stops the sun where it gives this place that hour.</summary>
        internal void Hold(float hour, Vector2 place)
        {
            if (sun == null)
                return;
            sun.parent.RotateAround(transform.position, Vector3.forward, Mathf.DeltaAngle(HourAt(place), hour) * turning);
            Held = hour;
            Move(false);
        }

        internal void Release()
        {
            if (sun == null)
                return;
            Held = null;
            Move(true);
        }

        void Move(bool moving) => sun.parent.GetComponent<RotateBackground>().enabled = moving;

        void Awake()
        {
            foreach (var backdrop in FindObjectsByType<RotateBackground>())
            {
                var found = backdrop.transform.Find("Sun");
                if (found == null)
                    continue;
                sun = found;
                turning = Mathf.Sign(backdrop.RotationSpeed);
            }
        }

        public bool IsDay(Vector2 place) => HourAt(place) is < Sunset or > Sunrise;

        /// <summary>Degrees the sun has moved since noon at this place: 90 is sunset, 180 midnight and 270 sunrise.</summary>
        public float HourAt(Vector2 place)
        {
            if (sun == null)
                return Noon;
            Vector2 centre = transform.position;
            float sinceNoon = Vector2.SignedAngle(place - centre, (Vector2)sun.position - centre);
            return Mathf.Repeat(sinceNoon * turning, FullTurn);
        }
    }
}
