using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Play Mode: stages a fight and lists when Blockman crosses Blockzilla next to when the punch sound starts.
public static class PunchCheck
{
    public static async Task<string> Run()
    {
        if (!Application.isPlaying)
            return "Play Mode required";
        EventHandler.TriggerBlockZilla(EventCategory.Blockzilla, Vector2.up, Resources.Load<GameObject>("Events/Blockzilla"), true);
        await Awaitable.WaitForSecondsAsync(3.5f);
        var monster = Object.FindAnyObjectByType<BlockZillaBehaviour>();
        monster.Health = 36;
        EventHandler.TriggerBlockman(EventCategory.BlockMan, monster.transform.position, Resources.Load<GameObject>("Events/Blockman"), true);
        await Awaitable.NextFrameAsync();
        var hero = Object.FindAnyObjectByType<Citizen_Blockman>();
        var body = hero.GetComponentInChildren<Animator>().transform;
        var punch = Object.FindAnyObjectByType<AudioManager>().GetComponents<AudioSource>().Single(s => s.clip && s.clip.name == "Strike");

        var crossings = new List<string>();
        var punches = new List<string>();
        var offsets = new List<float>();
        float side = 0, start = 0, longestFrame = 0;
        int heard = 0;
        bool wasPlaying = false;
        for (float end = Time.time + 25; Time.time < end && hero && monster && (start == 0 || Time.time < start + 8);)
        {
            await Awaitable.EndOfFrameAsync();
            if (!hero || !monster)
                break;
            if (start == 0 && monster.blockmanTarget)
                start = Time.time;
            if (start == 0)
                continue;
            longestFrame = Mathf.Max(longestFrame, Time.deltaTime);
            float now = Vector3.Dot(body.position - monster.transform.position, monster.transform.right);
            if (side * now < 0)
                crossings.Add($"{Time.time - start:0.00}");
            side = now;
            if (punch.isPlaying && (!wasPlaying || punch.timeSamples < heard))
            {
                punches.Add($"{Time.time - start:0.00}");
                offsets.Add(punch.time);
            }
            wasPlaying = punch.isPlaying;
            heard = punch.timeSamples;
        }
        return $"crossings {string.Join(" ", crossings)} | punches {string.Join(" ", punches)} | {crossings.Count} vs {punches.Count}, played from {string.Join(" ", offsets.Select(o => o.ToString("0.000")))} | health left {(monster ? monster.Health : 0)} | longest frame {longestFrame:0.000} | {Clip(punch.clip)}";
    }

    static string Clip(AudioClip clip)
    {
        var data = new float[clip.samples * clip.channels];
        clip.GetData(data, 0);
        float peak = data.Max(Mathf.Abs);
        int onset = System.Array.FindIndex(data, s => Mathf.Abs(s) > peak * .9f) / clip.channels;
        return $"clip {clip.length:0.00}s, loudest from {(float)onset / clip.frequency:0.000}s";
    }
}
