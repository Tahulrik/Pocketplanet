using System;
using System.Collections.Generic;
using UnityEngine;

internal enum Jingle
{
    Grant, Fee, WealthGain, WealthLoss, ShopUpgrade, NeededShop, Home, CleanPlant, CleanFactory,
    Demotion, Abandonment, Robber, CriminalDen, Extortion, FamilyHideout, HideoutCleared, Foiled,
    Meteor, Shower, Storm, Birds, Debris, Flare, Rainbow, Festival, BadFireworks, Attraction, Circus,
    Zombie, Outbreak, Werewolf, Visitors, Raid, Traveler, Guest, Trouble, Robot, Hero, Villain, Monster,
    Fire, Missile
}

internal sealed class EventJingles
{
    readonly AudioClip[] clips;
    readonly Queue<Jingle> pending = new();
    readonly AudioSource source;
    float started;
    float until;

    internal EventJingles(GameObject owner)
    {
        var cues = (Jingle[])Enum.GetValues(typeof(Jingle));
        clips = new AudioClip[cues.Length];
        foreach (var cue in cues)
        {
            var clip = Resources.Load<AudioClip>("Audio/Events/Jingle" + cue);
            if (!clip)
                Debug.LogError($"Missing event jingle {cue}", owner);
            clips[(int)cue] = clip;
        }
        source = CityAudio.Source(owner, clips[0]);
        source.spatialBlend = 0;
        source.priority = 16;
    }

    internal static void Play(Jingle cue) => AudioManager.Active?.Notify(cue);

    internal static string OnSuccess(Jingle cue, string result)
    {
        if (result != null)
            Play(cue);
        return result;
    }

    internal void Enqueue(Jingle cue, float volume)
    {
        var clip = clips[(int)cue];
        if (!clip || volume <= 0 || Saving.CitySaver.IsLoading)
            return;
        // A volley, spreading fires or repeated taps should sound like one incident.
        if (source.clip == clip && Time.unscaledTime < until || pending.Contains(cue))
            return;
        pending.Enqueue(cue);
        Mix(volume);
    }

    internal bool Mix(float volume)
    {
        float now = Time.unscaledTime;
        if (volume <= 0 || Saving.CitySaver.IsLoading)
        {
            if (until > 0)
                Stop();
            return false;
        }
        // During a burst let the tails overlap while keeping the attacks distinct.
        if (pending.Count > 0 && (now >= until || pending.Count > 1 && now - started >= .5f))
        {
            source.clip = clips[(int)pending.Dequeue()];
            source.volume = .44f * volume;
            source.PlayOneShot(source.clip);
            started = now;
            until = Mathf.Max(until, now + source.clip.length);
        }
        if (now >= until)
            return false;
        source.volume = .44f * volume;
        return true;
    }

    internal void Stop()
    {
        pending.Clear();
        until = 0;
        source.Stop();
        source.volume = 0;
    }
}
