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
    readonly AirborneSound planes = new();
    readonly AirborneSound heroes = new();
    readonly List<GameObject> monsters = new();
    readonly List<MeteorImpact> incoming = new();
    PlanetSound[] sounds;
    CitizenVoices voices;
    EventJingles jingles;
    CameraController zoom;
    Camera view;
    float legacySurface;
    float duckUntil;
    float nextFireWarning;
    float surface;
    float street;
    float attack;
    float duck = 1;

    internal static AudioManager Active { get; private set; }
    internal CityAudio City { get; private set; }

    void Awake()
    {
        var cues = (Cue[])System.Enum.GetValues(typeof(Cue));
        sounds = new PlanetSound[cues.Length];
        foreach (var cue in cues)
            sounds[(int)cue] = new PlanetSound(gameObject, cue);
        voices = new CitizenVoices(gameObject);
        zoom = FindAnyObjectByType<CameraController>();
        view = Camera.main;
        City = new CityAudio(gameObject, view);
        jingles = new EventJingles(gameObject);
    }

    void OnEnable()
    {
        Active = this;
        PocketPlanet.Planet.RainShower.Falling += City.Rain;
        Buildings.Building.FireStarted += FireStarted;
        MeteorHandler.MeteorFired += MeteorIncoming;
        incoming.AddRange(FindObjectsByType<MeteorImpact>());
        BlockZillaBehaviour.BlockZillaSpawned += Arrival;
        BlockZillaBehaviour.BlockZillaDeath += Defeat;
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
        MeteorHandler.MeteorFired -= MeteorIncoming;
        incoming.Clear();
        BlockZillaBehaviour.BlockZillaSpawned -= Arrival;
        BlockZillaBehaviour.BlockZillaDeath -= Defeat;
        BlockZillaBehaviour.BlockZillaDespawn -= Departure;
        PocketPlanet.Planet.RainShower.Falling -= City.Rain;
        City.Stop();
        monsters.Clear();
        panic.Reset();
        voices.Stop();
        jingles.Stop();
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
        float depth = PlanetDistricts.DepthProgress;
        street = Mathf.Max(surface, .42f * (1 - PlanetDistricts.OrbitProgress));

        var caller = panic.FindCaller(view, monsters);
        if (caller)
            Speak(Speech.Panic, caller);
        bool speaking = voices.Mix();
        bool quietCrowd = speaking || panic.Nearby;
        MixMeteorSiren(depth);
        MixMusic(depth, speaking, dt);
        float quiet = Mathf.Min(duck, quietCrowd ? .45f : 1 - .55f * attack);
        City.Mix(street, ambienceVolume, effectsVolume, Mathf.Lerp(quiet, 1, depth));
        ambience.Mix(sounds, view, street, ambienceVolume * Mathf.Min(duck, 1 - .55f * attack), quietCrowd);
        interiors.Mix(gameObject, ambienceVolume * duck * (1 - .55f * attack));
        float airborne = effectsVolume * Mathf.Lerp(1, .12f, depth);
        rockets.Mix(Sound(Cue.Engine), .23f * airborne);
        float planeGain = Mathf.Lerp(.065f, .18f, surface) * (1 - PlanetDistricts.OrbitProgress);
        if (planeGain > 0 && view && !PlanetDistricts.IsUnderground && !CityInterior.IsOpen)
            planes.TrackPlanes(view, PlanetDistricts.Current?.Transit.Flights);
        planes.Mix(Sound(Cue.Airliner), planeGain * effectsVolume);
        float flightGain = Mathf.Lerp(.13f, .19f, surface) * airborne;
        if (Time.unscaledTime < duckUntil)
            flightGain *= .26f;
        heroes.Mix(Sound(Cue.Flight), flightGain, Sound(Cue.Flyby));
    }

    void MixMusic(float depth, bool speaking, float dt)
    {
        bool notifying = jingles.Mix(effectsVolume);
        float target = Time.unscaledTime < duckUntil ? .25f : notifying ? .4f : speaking ? .68f : 1;
        duck = Mathf.MoveTowards(duck, target, dt * (target < duck ? 3 : 1.4f));
        float score = musicVolume * duck * Mathf.Lerp(CityInterior.IsOpen ? .58f : .85f, .4f, depth);
        Sound(Cue.Orbit).Fade(score * (1 - attack) * (1 - surface), .6f);
        Sound(Cue.Planet).Fade(score * (1 - attack) * surface, .6f);
        Sound(Cue.Blockzilla).Fade(score * attack * .82f, .6f);
    }

    PlanetSound Sound(Cue cue) => sounds[(int)cue];

    internal void Notify(Jingle cue) => jingles.Enqueue(cue, effectsVolume);

    internal void ConstructionAt(Vector3 position)
    {
        if (view && street > .05f && Time.deltaTime > 0 && !CityInterior.IsOpen)
            ambience.Construction(view, position);
    }

    void Arrival(GameObject monster)
    {
        if (!monsters.Contains(monster))
            monsters.Add(monster);
        Warn();
        Notify(Jingle.Monster);
        At(Cue.Roar, monster.transform.position, .25f, 3);
    }

    void Departure(GameObject monster)
    {
        if (monsters.Remove(monster))
            At(Cue.Roar, monster.transform.position, .32f, 1, .72f);
    }

    void Defeat(GameObject monster)
    {
        if (monsters.Remove(monster))
            At(Cue.Defeat, monster.transform.position, .34f, 1);
    }

    void FireStarted(GameObject building)
    {
        if (Time.time < nextFireWarning || monsters.Count > 0 || Time.unscaledTime < duckUntil)
            return;
        nextFireWarning = Time.time + 22;
        Announce(Cue.FireBell, Mathf.Lerp(.18f, .075f, PlanetDistricts.DepthProgress), 1.65f, 1.35f);
    }

    void MeteorIncoming(GameObject meteor)
    {
        if (!meteor.TryGetComponent<MeteorImpact>(out var impact))
            return;
        incoming.Add(impact);
        QuietFireBell();
    }

    void MixMeteorSiren(float depth)
    {
        incoming.RemoveAll(static meteor => !meteor || meteor.isDestroyed || !meteor.isActiveAndEnabled);
        float gain = incoming.Count > 0 && Time.deltaTime > 0
            ? effectsVolume * Mathf.Lerp(.25f, .15f, depth) : 0;
        Sound(Cue.MeteorSiren).Fade(gain, gain > 0 ? .25f : .85f);
        if (gain > 0)
            duckUntil = Mathf.Max(duckUntil, Time.unscaledTime + .12f);
    }

    void QuietFireBell()
    {
        nextFireWarning = Time.time + 22;
        Sound(Cue.FireBell).Stop();
    }

    internal void Warn()
    {
        QuietFireBell();
        Announce(Cue.Alarm, Mathf.Lerp(.19f, .095f, PlanetDistricts.DepthProgress), 4.3f, 2.4f);
    }

    internal void HeroArrived() => Announce(Cue.Hero, .36f, 3.2f, 2.7f);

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

    void Announce(Cue cue, float gain, float cooldown, float duckSeconds)
    {
        if (Sound(cue).Play(gain * effectsVolume, 0, cooldown, vary: false) && effectsVolume > 0)
            duckUntil = Mathf.Max(duckUntil, Time.unscaledTime + duckSeconds);
    }

    internal void At(Cue cue, Vector3 position, float gain, float cooldown = .22f, float pitch = 1, float skip = 0)
    {
        if (!view)
            return;
        float nearby = LocalAmbience.Proximity(view, position, out float pan);
        float distance = Mathf.Lerp(.25f, 1, nearby);
        if (cue != Cue.Build)
            distance *= Mathf.Lerp(1, .18f, PlanetDistricts.DepthProgress);
        if (cue == Cue.Stomp)
            gain *= .76f;
        if (cue == Cue.Launch)
        {
            gain *= .62f;
            cooldown = Mathf.Max(cooldown, 1.2f);
        }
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
