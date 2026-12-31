#if UNITY_EDITOR
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.PlayTests
{
    public class VoiceVariationTests
    {
        [Test]
        public void EveryActivityUsesAllItsLinesWithoutRepeatingAcrossRefills()
        {
            var speech = System.Type.GetType("Speech, Assembly-CSharp", true);
            var bank = System.Type.GetType("VoiceLines, Assembly-CSharp", true);
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var draw = bank.GetMethod("Draw", flags);
            var args = new object[] { new System.Random(47) };
            foreach (var action in System.Enum.GetValues(speech))
            {
                var clips = Resources.LoadAll<AudioClip>("Audio/Speech/" + action);
                Assert.GreaterOrEqual(clips.Length, 3, action.ToString());
                var lines = System.Activator.CreateInstance(bank, flags, null, new[] { action }, null);
                AudioClip previous = null;
                for (int cycle = 0; cycle < 12; cycle++)
                {
                    var unused = new HashSet<AudioClip>(clips);
                    foreach (var _ in clips)
                    {
                        var clip = (AudioClip)draw.Invoke(lines, args);
                        Assert.IsTrue(unused.Remove(clip), action.ToString());
                        Assert.AreNotSame(previous, clip, action.ToString());
                        Assert.Greater(clip.length, .25f);
                        previous = clip;
                    }
                }
            }
        }
    }
}
#endif
