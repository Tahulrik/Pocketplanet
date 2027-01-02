using UnityEngine;

internal enum Speech
{
    Pursuit, Arrest, Firefighting, Treatment, Victim, Shopping, Chat, Panic
}

internal sealed class VoiceLines
{
    readonly AudioClip[] clips;
    int remaining;

    internal VoiceLines(Speech action)
    {
        clips = Resources.LoadAll<AudioClip>("Audio/Speech/" + action);
        remaining = clips.Length;
        if (clips.Length < 2)
            Debug.LogError($"Missing voice variations for {action}");
    }

    internal AudioClip First => clips.Length > 0 ? clips[0] : null;

    internal AudioClip Draw(System.Random random)
    {
        if (clips.Length < 2)
            return First;

        // Each draw moves the chosen clip to the end of the unused range.
        // On refill the previous cycle's last clip is at index zero.
        int start = remaining == 0 ? 1 : 0;
        if (remaining == 0)
            remaining = clips.Length;
        int choice = random.Next(start, remaining);
        var selected = clips[choice];
        clips[choice] = clips[--remaining];
        clips[remaining] = selected;
        return selected;
    }
}
