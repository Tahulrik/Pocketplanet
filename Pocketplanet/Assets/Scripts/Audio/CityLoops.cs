using UnityEngine;

internal sealed class CityLoops
{
    struct Request
    {
        internal float Gain;
        internal float Pan;
        internal float Pitch;
        internal bool Priority;
    }

    readonly AudioClip[] clips;
    readonly Request[] requests;
    readonly AudioSource[] voices;

    internal CityLoops(GameObject owner, AudioClip[] clips)
    {
        this.clips = clips;
        requests = new Request[clips.Length];
        voices = new[] { CityAudio.Source(owner, clips[(int)CityCue.Tunnel]), CityAudio.Source(owner, clips[(int)CityCue.Traffic]) };
        foreach (var voice in voices)
            voice.loop = true;
    }

    internal bool Covers(CityCue cue, float gain) => requests[(int)cue].Gain >= gain;

    internal void Offer(CityCue cue, float gain, float pan, float pitch, bool priority)
    {
        int i = (int)cue;
        if (gain > requests[i].Gain)
            requests[i] = new Request { Gain = gain, Pan = pan, Pitch = pitch, Priority = priority };
    }

    internal void Mix(float gain)
    {
        int first = Best(-1);
        int second = Best(first);
        // Keep the surviving loop on its own source when their relative loudness changes.
        if (Matches(voices[1], first) || Matches(voices[0], second))
            (first, second) = (second, first);
        float sum = Level(first) + Level(second);
        float scale = gain * (.22f / Mathf.Max(.22f, sum));
        Fade(voices[0], first, scale);
        Fade(voices[1], second, scale);
        System.Array.Clear(requests, 0, requests.Length);
    }

    int Best(int except)
    {
        int best = -1;
        float high = .008f;
        for (int i = 0; i < requests.Length; i++)
        {
            if (i == except || requests[i].Gain <= 0 || !clips[i])
                continue;
            if (requests[i].Priority)
                return i;
            float score = requests[i].Gain;
            if (Matches(voices[0], i) || Matches(voices[1], i))
                score *= 1.15f;
            if (score <= high)
                continue;
            high = score;
            best = i;
        }
        return best;
    }

    float Level(int i) => i < 0 ? 0 : requests[i].Gain;
    bool Matches(AudioSource source, int i) => i >= 0 && source.clip == clips[i];

    void Fade(AudioSource source, int i, float gain)
    {
        bool same = Matches(source, i);
        float step = Time.unscaledDeltaTime;
        source.volume = Mathf.MoveTowards(source.volume, same ? gain * Level(i) : 0, step * .65f);
        if (source.volume == 0)
        {
            if (source.isPlaying)
                source.Stop();
            if (i >= 0)
                source.clip = clips[i];
            return;
        }
        if (!same)
            return;
        source.panStereo = Mathf.MoveTowards(source.panStereo, requests[i].Pan, step * 3);
        source.pitch = requests[i].Pitch;
        if (!source.isPlaying)
            source.Play();
    }

    internal void Stop()
    {
        foreach (var source in voices)
        {
            source.Stop();
            source.volume = 0;
        }
        System.Array.Clear(requests, 0, requests.Length);
    }
}
