using UnityEngine;

internal sealed class CityAccents
{
    readonly AudioClip[] clips;
    readonly AudioSource first;
    readonly AudioSource second;
    readonly AudioSource feedback;
    readonly float[] cooldown;
    CityLayer firstLayer;
    CityLayer secondLayer;
    float next;
    float nextFeedback;
    float nextSelection;
    int variation;

    internal CityAccents(GameObject owner, AudioClip[] clips)
    {
        this.clips = clips;
        cooldown = new float[clips.Length];
        first = CityAudio.Source(owner, clips[(int)CityCue.Door]);
        second = CityAudio.Source(owner, clips[(int)CityCue.Brake]);
        feedback = CityAudio.Source(owner, clips[(int)CityCue.Place]);
    }

    internal void Play(CityCue cue, float gain, float pan, float interval, CityLayer layer)
    {
        float now = Time.unscaledTime;
        if (gain < .012f || now < next || now < cooldown[(int)cue])
            return;
        var voice = !first.isPlaying ? first : !second.isPlaying ? second : null;
        if (!voice || !clips[(int)cue])
            return;
        if (voice == first)
            firstLayer = layer;
        else
            secondLayer = layer;
        next = now + .28f;
        cooldown[(int)cue] = now + interval;
        voice.clip = clips[(int)cue];
        voice.volume = gain;
        voice.panStereo = pan;
        voice.pitch = 1 + .03f * (++variation % 5 - 2);
        voice.Play();
    }

    internal void Fade(CityAudio audio)
    {
        if (first.isPlaying)
            Limit(first, audio.Level(firstLayer));
        if (second.isPlaying)
            Limit(second, audio.Level(secondLayer));
    }

    static void Limit(AudioSource voice, float level)
    {
        float ceiling = .32f * level;
        if (voice.volume <= ceiling)
            return;
        voice.volume = Mathf.MoveTowards(voice.volume, ceiling, Time.unscaledDeltaTime * 2);
        if (voice.volume == 0)
            voice.Stop();
    }

    internal void Inspect(CityCue cue, float gain)
    {
        if (Time.unscaledTime < nextSelection || !clips[(int)cue])
            return;
        nextSelection = Time.unscaledTime + .45f;
        PlayFeedback(cue, gain);
    }

    internal void Feedback(CityCue cue, float gain)
    {
        if (Time.unscaledTime < nextFeedback || !clips[(int)cue])
            return;
        nextFeedback = Time.unscaledTime + .15f;
        nextSelection = Mathf.Max(nextSelection, nextFeedback);
        PlayFeedback(cue, gain);
    }

    void PlayFeedback(CityCue cue, float gain)
    {
        feedback.clip = clips[(int)cue];
        feedback.volume = gain * .21f;
        feedback.Play();
    }

    internal void Stop()
    {
        first.Stop();
        second.Stop();
        feedback.Stop();
        next = nextFeedback = nextSelection = 0;
        System.Array.Clear(cooldown, 0, cooldown.Length);
    }
}
