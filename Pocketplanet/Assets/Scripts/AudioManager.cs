using System.Collections.Generic;
using UnityEngine;

public sealed class AudioManager : MonoBehaviour
{
    [SerializeField, Range(0, 1)] float musicVolume = .34f;
    [SerializeField, Range(0, 1)] float effectsVolume = 1;
    [SerializeField, Range(0, 1)] float ambienceVolume = 1;

    readonly LocalAmbience ambience = new();
    readonly InteriorAmbience interiors = new();
    readonly CivilianPanic panic = new();
    readonly AirborneSound rockets = new();
    readonly AirborneSound heroes = new();
    readonly List<GameObject> monsters = new();
    PlanetSound[] sounds;
    CitizenVoices voices;
    CameraController zoom;
    Camera view;
    float legacySurface;
    float duckUntil;
    float nextFireWarning;
    float surface;
    float attack;
    float duck = 1;

    internal static AudioManager Active { get; private set; }

    void Awake()
    {
        var cues = (Cue[])System.Enum.GetValues(typeof(Cue));
        sounds = new PlanetSound[cues.Length];
        foreach (var cue in cues)
            sounds[(int)cue] = new PlanetSound(gameObject, cue);
        voices = new CitizenVoices(gameObject);
        zoom = FindAnyObjectByType<CameraController>();
        view = Camera.main;
    }

    void OnEnable()
    {
        Active = this;
        Buildings.Building.FireStarted += FireStarted;
        BlockZillaBehaviour.BlockZillaSpawned += Arrival;
        BlockZillaBehaviour.BlockZillaDeath += Departure;
        BlockZillaBehaviour.BlockZillaDespawn += Departure;
        foreach (var monster in FindObjectsByType<BlockZillaBehaviour>())
            if (monster.IsThreat)
                monsters.Add(monster.gameObject);
    }

    void OnDisable()
    {
        if (Active == this)
            Active = null;
        Buildings.Building.FireStarted -= FireStarted;
        BlockZillaBehaviour.BlockZillaSpawned -= Arrival;
        BlockZillaBehaviour.BlockZillaDeath -= Departure;
        BlockZillaBehaviour.BlockZillaDespawn -= Departure;
        monsters.Clear();
        panic.Reset();
        voices.Stop();
        interiors.Stop();
        foreach (var sound in sounds)
            sound.Stop();
        attack = duckUntil = nextFireWarning = 0;
    }

    public void SetZoomLevelWeights(float[] weights) => legacySurface = Mathf.Clamp01(weights[0]);

    void LateUpdate()
    {
        monsters.RemoveAll(static monster => !monster);
        float target = zoom ? Mathf.InverseLerp(.1f, zoom.ZoomLevelSnapThreshold, zoom.CurrentZoomAmount) : legacySurface;
        target *= 1 - PlanetDistricts.OrbitProgress;
        float dt = Time.unscaledDeltaTime;
        surface = Mathf.MoveTowards(surface, Mathf.SmoothStep(0, 1, target), dt);
        attack = Mathf.MoveTowards(attack, monsters.Count > 0 ? 1 : 0, dt * 1.4f);
        duck = Mathf.MoveTowards(duck, Time.unscaledTime < duckUntil ? .25f : 1, dt * 3);
        float score = musicVolume * duck;
        Sound(Cue.Orbit).Fade(score * (1 - attack) * (1 - surface), .6f);
        Sound(Cue.Planet).Fade(score * (1 - attack) * surface, .6f);
        Sound(Cue.Blockzilla).Fade(score * attack, .6f);

        var caller = panic.FindCaller(view, monsters);
        if (caller)
            Speak(Speech.Panic, caller);
        bool quietCrowd = voices.Mix() || panic.Nearby;
        ambience.Mix(sounds, view, surface, ambienceVolume * (1 - .55f * attack), quietCrowd);
        interiors.Mix(gameObject, ambienceVolume * duck * (1 - .55f * attack));
        rockets.Mix(Sound(Cue.Engine), .23f * effectsVolume);
        float flightGain = Mathf.Lerp(.13f, .19f, surface) * effectsVolume;
        heroes.Mix(Sound(Cue.Flight), flightGain, Sound(Cue.Flyby));
    }

    PlanetSound Sound(Cue cue) => sounds[(int)cue];

    void Arrival(GameObject monster)
    {
        if (!monsters.Contains(monster))
            monsters.Add(monster);
        Warn();
        At(Cue.Roar, monster.transform.position, .25f, 3);
    }

    void Departure(GameObject monster)
    {
        if (monsters.Remove(monster))
            At(Cue.Roar, monster.transform.position, .32f, 1, .72f);
    }

    void FireStarted(GameObject building)
    {
        if (Time.time >= nextFireWarning && monsters.Count == 0)
            Warn();
    }

    internal void Warn()
    {
        nextFireWarning = Time.time + 22;
        Announce(Cue.Alarm, .12f, 2.7f);
    }

    internal void HeroArrived() => Announce(Cue.Hero, .36f, 3);

    internal void MeteorLanded(Vector2 point, float radius) => panic.Impact(point, radius);

    internal void Speak(Speech action, Citizens.CitizenBehaviour speaker, Buildings.Building room = null)
    {
        if (action == Speech.Chat && panic.Nearby)
            return;
        bool casual = action is Speech.Chat or Speech.Shopping;
        float gain = casual ? .22f * ambienceVolume : .38f * effectsVolume;
        if (!room)
            gain *= casual ? surface : Mathf.Lerp(.55f, 1, surface);
        voices.Speak(action, speaker, room, view, gain);
    }

    void Announce(Cue cue, float gain, float seconds)
    {
        if (Sound(cue).Play(gain * effectsVolume, 0, seconds, vary: false) && effectsVolume > 0)
            duckUntil = Mathf.Max(duckUntil, Time.unscaledTime + seconds - .3f);
    }

    internal void At(Cue cue, Vector3 position, float gain, float cooldown = .22f, float pitch = 1, float skip = 0)
    {
        if (!view)
            return;
        float nearby = LocalAmbience.Proximity(view, position, out float pan);
        float distance = Mathf.Lerp(.25f, 1, nearby);
        Sound(cue).Play(gain * effectsVolume * distance, pan, cooldown, pitch, skip: skip);
    }

    internal void Fly(Vector3 position, float speed, bool rocket)
    {
        if (!view)
            return;
        float nearby = LocalAmbience.Proximity(view, position, out float pan);
        if (rocket)
            rockets.Track(Mathf.Lerp(.12f, 1, nearby), pan, speed);
        else
            heroes.Track(nearby, pan, speed);
    }
}
