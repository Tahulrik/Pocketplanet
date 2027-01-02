using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;

namespace Buildings
{
    internal sealed class AlienTransport : MonoBehaviour
    {
        const float Duration = 1.1f;
        AlienShip ship;
        CitizenBehaviour rider;
        bool down;
        float age;
        Vector3 landing;
        MiniFigure figure;
        EffectMesh beam;

        internal static void Begin(AlienShip ship, CitizenBehaviour person, bool down)
        {
            var trip = new GameObject("Transport beam").AddComponent<AlienTransport>();
            trip.transform.SetPositionAndRotation(ship.transform.position, ship.transform.rotation);
            trip.ship = ship;
            ship.Flight.BeginBeam();
            trip.rider = person;
            trip.down = down;
            trip.landing = trip.transform.InverseTransformPoint(person.transform.position);
            trip.figure = new MiniFigure(trip.transform, person.gameObject, person.name, 40, null);
            trip.beam = EffectMesh.Create(trip.transform, "Beam", 39);
            if (down)
                person.WaitOnDoorstep(true);
            CityAudio.Current?.At(CityCue.Relay, person.transform.position, .15f, 1f);
            trip.Draw();
        }

        void LateUpdate()
        {
            age += Time.deltaTime;
            if (age >= Duration || ship == null || !ship.Ready || rider == null)
            {
                Destroy(gameObject);
                return;
            }
            Draw();
        }

        void Draw()
        {
            Vector2 start = transform.InverseTransformPoint(ship.Lens);
            Vector2 end = landing;
            float t = Mathf.SmoothStep(0, 1, age / Duration);
            float progress = down ? t : 1 - t;
            figure.Show(true);
            figure.Root.localScale = Vector3.one * Mathf.Sqrt(progress);
            figure.Root.localPosition = Vector2.Lerp(start, end, progress);
            var side = Vector2.right * .1f;
            beam.Quad(start - side * .6f, start + side * .6f, end + side, end - side, new Color32(87, 255, 202, 95));
            for (int i = 0; i < 5; i++)
            {
                float y = Mathf.Repeat(i * .2f + progress, 1f);
                beam.Block(Vector2.Lerp(start, end, y), .12f + .06f * y, .012f, new Color32(179, 255, 230, 230));
            }
            beam.Present();
        }

        void OnDisable()
        {
            if (ship != null)
                ship.Flight.EndBeam();
            if (down && rider != null)
                rider.WaitOnDoorstep(false);
        }
    }
}
