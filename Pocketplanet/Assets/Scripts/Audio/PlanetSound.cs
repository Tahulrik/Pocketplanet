using UnityEngine;

internal enum Cue
{
    Orbit, Planet, Blockzilla, Town, Chatter, Fire, Flight, Engine,
    Hero, Alarm, Roar, Launch, Strike, Swipe, Stomp, Impact, Flyby, Build,
    Beach, Country, Ski, Construction, Airliner, Separation,
    Charge, Plasma, Fireball, Grunt, Defeat, FireBell, MeteorSiren
}

internal sealed class PlanetSound
{
    readonly AudioSource source;
    readonly bool resume;
    bool paused;
    float nextPlay;
    float volume;
    int variation;

    internal PlanetSound(GameObject owner, Cue cue) : this(owner)
    {
        resume = cue is Cue.Orbit or Cue.Planet or Cue.Town or Cue.Chatter;
        Load("Audio/" + cue);
    }

    internal PlanetSound(GameObject owner)
    {
        source = owner.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.volume = 0;
    }

    internal void Load(string path)
    {
        Stop();
        source.clip = Resources.Load<AudioClip>(path);
        if (!source.clip)
            Debug.LogError($"Missing audio clip at {path}", source);
    }

    internal bool Play(float gain, float pan, float cooldown, float pitch = 1, bool vary = true, float skip = 0)
    {
        if (Time.unscaledTime < nextPlay || !source.clip)
            return false;

        nextPlay = Time.unscaledTime + cooldown;
        source.volume = gain;
        source.panStereo = pan;
        source.pitch = vary ? pitch + .024f * (variation++ % 5 - 2) : pitch;
        source.Play();
        source.time = skip;
        return true;
    }

    internal void Fade(float target, float seconds, float pan = 0, float pitch = 1)
    {
        if (volume == 0 && target == 0)
            return;

        float step = Time.unscaledDeltaTime / seconds;
        volume = Mathf.MoveTowards(volume, target, step);
        source.volume = volume;
        source.panStereo = Mathf.MoveTowards(source.panStereo, pan, Time.unscaledDeltaTime * 4);
        source.pitch = pitch;
        if (volume == 0)
        {
            paused = resume;
            if (paused)
                source.Pause();
            else
                source.Stop();
        }
        else if (paused)
        {
            source.UnPause();
            paused = false;
        }
        else if (!source.isPlaying && source.clip)
        {
            source.loop = true;
            source.Play();
        }
    }

    internal void Stop()
    {
        source.Stop();
        paused = false;
        volume = nextPlay = 0;
    }
}
