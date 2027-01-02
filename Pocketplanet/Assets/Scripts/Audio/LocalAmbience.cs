using Buildings;
using Citizens;
using UnityEngine;

internal sealed class LocalAmbience
{
    float nextSample;
    float voices;
    Nearby fire;
    Nearby beach;
    Nearby country;
    Nearby ski;
    Nearby construction;

    struct Nearby
    {
        float strength;
        float pan;

        internal float Strength => strength;

        internal void Include(Camera camera, Vector3 position)
        {
            float nearby = Proximity(camera, position, out float stereo);
            if (nearby <= strength)
                return;
            strength = nearby;
            pan = stereo;
        }

        internal void Mix(PlanetSound sound, float gain, float fade = 1.6f) => sound.Fade(gain * strength, fade, pan);
    }

    internal void Construction(Camera camera, Vector3 position) => construction.Include(camera, position);

    internal void Mix(PlanetSound[] sounds, Camera camera, float surface, float gain, bool quietCrowd)
    {
        if (Time.unscaledTime >= nextSample)
        {
            nextSample = Time.unscaledTime + .2f;
            voices = 0;
            fire = beach = country = ski = default;
            if (surface > .05f && camera && !CityInterior.IsOpen)
            {
                voices = Crowd(camera);
                FindFire(camera);
                FindResorts(camera);
            }
        }

        float outside = CityInterior.IsOpen ? .15f : Mathf.Lerp(1, .15f, PlanetDistricts.DepthProgress);
        const float tools = .30f;
        float activity = .29f * fire.Strength + tools * construction.Strength +
            .21f * beach.Strength + .18f * country.Strength + .24f * ski.Strength;
        float level = surface * gain * outside * (.42f / Mathf.Max(.42f, activity));
        sounds[(int)Cue.Town].Fade(.095f * level, 6);
        sounds[(int)Cue.Chatter].Fade((quietCrowd ? .025f : .11f) * level * voices, 2);
        fire.Mix(sounds[(int)Cue.Fire], .29f * level, 1);
        construction.Mix(sounds[(int)Cue.Construction], tools * level, .55f);
        construction = default;
        MixResorts(sounds, level, gain);
    }

    void MixResorts(PlanetSound[] sounds, float level, float gain)
    {
        if (HouseInterior.Observed is Resort resort && resort && resort.Open)
        {
            var kind = resort.Kind;
            float indoors = .09f * gain * HouseInterior.Openness;
            sounds[(int)Cue.Beach].Fade(kind == ResortKind.Beach ? indoors : 0, 1.6f);
            sounds[(int)Cue.Country].Fade(kind is ResortKind.Country or ResortKind.Desert ? indoors : 0, 1.6f);
            sounds[(int)Cue.Ski].Fade(kind == ResortKind.Ski ? indoors : 0, 1.6f);
            return;
        }
        beach.Mix(sounds[(int)Cue.Beach], .21f * level);
        country.Mix(sounds[(int)Cue.Country], .18f * level);
        ski.Mix(sounds[(int)Cue.Ski], .24f * level);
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
            fire.Include(camera, building.transform.position);
        }
    }

    void FindResorts(Camera camera)
    {
        var resorts = Resort.ActiveResorts;
        for (int i = 0; i < resorts.Count; i++)
        {
            var resort = resorts[i];
            if (!resort || !resort.Open)
                continue;
            var position = resort.transform.position;
            switch (resort.Kind)
            {
                case ResortKind.Beach: beach.Include(camera, position); break;
                case ResortKind.Country or ResortKind.Desert: country.Include(camera, position); break;
                case ResortKind.Ski: ski.Include(camera, position); break;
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
