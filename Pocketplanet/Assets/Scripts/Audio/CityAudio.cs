using Citizens.Actions;
using UnityEngine;

internal enum CityCue
{
    Rail, Harbor, Traffic, Shower, Conveyor, Treads, Hose, Tunnel, Shelter, Secure, Diesel, Console, Lounge,
    Dig, Brake, Board, Horn, Moor, Toot, Gust, Drips, Cargo, Rifle, Cannon, Jet, Quack, Chirp, Gull, Penguin,
    Steam, Door, Shatter, Rubble, Bridge, Seal, Evacuate, Ignition, Shutdown, Dock,
    Coins, Unlock, Place, Accept, Reject, Relocate, Celebrate, Missile, Blast,
    Relay, Concierge, Faucet, Hammer, PoliceSiren, AmbulanceSiren, FireTruckSiren, Rotor,
    Elephant, Giraffe, ZooPenguins, Lion, Monkey, Coaster, CoasterLift, CoasterCheers, RideBell, Casino, Cascade, Telescope, Crocodile, PolarBear
}

internal enum CityLayer { Surface, Underground, Orbit, Park }

internal sealed class CityAudio
{
    readonly CityLoops loops;
    readonly CityAccents accents;
    readonly ResponseSirens sirens;
    readonly DistrictAudio districts = new();
    readonly OutdoorAudio outdoors = new();
    readonly Camera camera;
    float surface;
    float effects;
    float background;

    internal static CityAudio Current => AudioManager.Active?.City;
    internal bool SurfaceAudible => surface > .05f && background > 0;

    internal CityAudio(GameObject owner, Camera view)
    {
        camera = view;
        var cues = (CityCue[])System.Enum.GetValues(typeof(CityCue));
        var clips = new AudioClip[cues.Length];
        foreach (var cue in cues)
        {
            string path = cue switch
            {
                CityCue.Dig => "Audio/Construction",
                CityCue.Blast => "Audio/Impact",
                CityCue.Missile => "Audio/Launch",
                _ => "Audio/City/" + cue
            };
            clips[(int)cue] = Resources.Load<AudioClip>(path);
            if (!clips[(int)cue])
                Debug.LogError($"Missing city audio {cue}", owner);
        }
        loops = new CityLoops(owner, clips);
        accents = new CityAccents(owner, clips);
        sirens = new ResponseSirens(owner, clips);
    }

    internal void Mix(float zoom, float ambience, float volume, float quiet)
    {
        bool audible = camera && !CityInterior.IsOpen && !Saving.CitySaver.IsLoading && Time.timeScale > 0;
        effects = volume;
        background = audible ? quiet : 0;
        float depth = PlanetDistricts.DepthProgress;
        surface = zoom * (1 - depth);
        accents.Fade(this);
        sirens.Mix(surface * effects * Mathf.Sqrt(background));
        if (audible && PlanetDistricts.Current is { } city)
        {
            districts.Listen(this, camera, city, depth);
            if (SurfaceAudible)
                outdoors.Listen(this, camera, city);
        }
        else
            districts.Reset();
        outdoors.EndFrame(SurfaceAudible);
        loops.Mix(background * ambience);
    }

    internal void Respond(PublicServantAction action, Vector3 position)
    {
        if (SurfaceAudible && camera)
            sirens.Track(action, camera, position);
    }

    internal void Track(CityCue cue, Vector3 position, float gain, float pitch = 1) =>
        Loop(cue, position, gain * surface, pitch);

    internal void Loop(CityCue cue, Vector3 position, float gain, float pitch = 1, bool priority = false)
    {
        if (gain <= 0 || !camera || background <= 0 || loops.Covers(cue, gain))
            return;
        float near = LocalAmbience.Proximity(camera, position, out float pan);
        loops.Offer(cue, gain * near, pan, pitch, priority);
    }

    internal void InPark(CityCue cue, float pan) => accents.Play(cue, .18f * Level(CityLayer.Park), pan, 10, CityLayer.Park);

    internal float Level(CityLayer layer) => layer == CityLayer.Park
        ? (HouseInterior.InPark && Time.timeScale > 0 && !Saving.CitySaver.IsLoading ? effects : 0)
        : background * effects * (layer switch
    {
        CityLayer.Underground => PlanetDistricts.DepthProgress,
        CityLayer.Orbit => PlanetDistricts.OrbitProgress,
        _ => surface
    });

    internal void At(CityCue cue, Vector3 position, float gain, float interval, CityLayer layer = CityLayer.Surface)
    {
        float level = Level(layer);
        if (level <= 0 || !camera || Saving.CitySaver.IsLoading || CityInterior.IsOpen)
            return;
        float near = LocalAmbience.Proximity(camera, position, out float pan);
        if (near > .12f)
            accents.Play(cue, level * near * gain, pan, interval, layer);
    }

    internal void Rain(Vector3 point, float intensity)
    {
        if (camera && SurfaceAudible)
            outdoors.Rain(point, intensity, camera);
    }

    internal void Inspect(GameObject target)
    {
        if (target && effects > 0 && !CityInterior.IsOpen && !Saving.CitySaver.IsLoading && SelectionSound.For(target) is { } cue)
            accents.Inspect(cue, effects);
    }

    internal void Feedback(CityCue cue)
    {
        if (effects > 0 && !Saving.CitySaver.IsLoading)
            accents.Feedback(cue, effects);
    }

    internal void Stop()
    {
        background = surface = effects = 0;
        loops.Stop();
        accents.Stop();
        sirens.Stop();
        districts.Reset();
    }

    internal static AudioSource Source(GameObject owner, AudioClip initial)
    {
        var source = owner.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.volume = 0;
        source.clip = initial;
        return source;
    }
}
