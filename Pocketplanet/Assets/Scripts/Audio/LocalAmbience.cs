using Citizens;
using UnityEngine;

internal sealed class LocalAmbience
{
    float nextSample;
    float voices;
    float fire;
    float firePan;

    internal void Mix(PlanetSound[] sounds, Camera camera, float surface, float gain, bool quietCrowd)
    {
        if (Time.unscaledTime >= nextSample)
        {
            nextSample = Time.unscaledTime + .2f;
            voices = fire = 0;
            if (surface > .05f && camera && !CityInterior.IsOpen)
            {
                voices = Crowd(camera);
                FindFire(camera);
            }
        }

        float outside = CityInterior.IsOpen ? .15f : Mathf.Lerp(1, .15f, PlanetDistricts.DepthProgress);
        float level = surface * gain * outside;
        sounds[(int)Cue.Town].Fade(.095f * level, 6);
        sounds[(int)Cue.Chatter].Fade((quietCrowd ? .025f : .15f) * level * voices, 2);
        sounds[(int)Cue.Fire].Fade(.29f * level * fire, 1, firePan);
    }

    static float Crowd(Camera camera)
    {
        float total = 0;
        foreach (var person in WorldObjects.People)
        {
            if (!CitizenVoices.CanSpeak(person) || person.inBuilding)
                continue;
            float nearby = Proximity(camera, person.transform.position, out _);
            total += nearby * (person.CurrentState == ActionState.Talking ? .75f : .38f);
            if (total >= 1)
                return 1;
        }
        return total;
    }

    void FindFire(Camera camera)
    {
        foreach (var building in WorldObjects.BuildingsOnFire)
        {
            if (!building || !building.activeInHierarchy)
                continue;
            float nearby = Proximity(camera, building.transform.position, out float pan);
            if (nearby > fire)
            {
                fire = nearby;
                firePan = pan;
            }
        }
    }

    internal static float Proximity(Camera camera, Vector3 position, out float pan)
    {
        Vector3 point = camera.WorldToViewportPoint(position);
        pan = Mathf.Clamp(point.x - .5f, -.65f, .65f);
        float edge = Mathf.Max(Mathf.Abs(point.x - .5f), Mathf.Abs(point.y - .5f));
        return point.z <= 0 ? 0 : Mathf.InverseLerp(.72f, .25f, edge);
    }
}
