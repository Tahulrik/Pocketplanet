using Citizens.Actions;
using UnityEngine;

internal sealed class ResponseSirens
{
    readonly AudioClip[] clips;
    readonly AudioSource voice;
    AudioClip candidate;
    float strength;
    float pan;
    float next;
    bool sounding;

    internal ResponseSirens(GameObject owner, AudioClip[] clips)
    {
        this.clips = clips;
        voice = CityAudio.Source(owner, clips[(int)CityCue.PoliceSiren]);
    }

    internal void Track(PublicServantAction action, Camera camera, Vector3 position)
    {
        if (Time.unscaledTime < next || strength >= 1)
            return;

        var clip = action switch
        {
            CatchCriminal { Pursuing: true } => clips[(int)CityCue.PoliceSiren],
            HealPerson { Responding: true } => clips[(int)CityCue.AmbulanceSiren],
            FireFightAction { HeadingToFire: true } => clips[(int)CityCue.FireTruckSiren],
            _ => null
        };
        if (!clip || sounding && clip != voice.clip)
            return;

        float near = LocalAmbience.Proximity(camera, position, out float stereo);
        if (near <= strength || near < .25f)
            return;
        strength = near;
        candidate = clip;
        pan = stereo;
    }

    internal void Mix(float gain)
    {
        float target = .09f * strength * gain;
        if (sounding)
            Follow(target);
        else if (target > .006f && candidate)
        {
            voice.clip = candidate;
            voice.panStereo = pan;
            voice.volume = target;
            voice.Play();
            sounding = true;
        }
        candidate = null;
        strength = 0;
    }

    void Follow(float target)
    {
        voice.volume = Mathf.MoveTowards(voice.volume, target, Time.unscaledDeltaTime);
        voice.panStereo = Mathf.MoveTowards(voice.panStereo, pan, Time.unscaledDeltaTime * 3);
        if (voice.isPlaying && voice.volume > 0)
            return;

        voice.Stop();
        voice.volume = 0;
        sounding = false;
        next = Time.unscaledTime + 1.5f;
    }

    internal void Stop()
    {
        voice.Stop();
        voice.volume = 0;
        candidate = null;
        strength = next = 0;
        sounding = false;
    }
}
