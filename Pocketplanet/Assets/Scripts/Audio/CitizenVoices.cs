using Buildings;
using Citizens;
using UnityEngine;

internal sealed class CitizenVoices
{
    readonly System.Random random = new();
    readonly VoiceLines[] lines;
    readonly AudioSource police;
    readonly AudioSource people;
    float nextPolice;
    float nextEmergency;
    float nextPanic;
    float nextConversation;
    float peopleGain;
    Building shop;
    CitizenBehaviour frightened;

    internal CitizenVoices(GameObject owner)
    {
        var actions = (Speech[])System.Enum.GetValues(typeof(Speech));
        lines = new VoiceLines[actions.Length];
        foreach (var action in actions)
            lines[(int)action] = new VoiceLines(action);
        police = CreateSource(owner, Speech.Pursuit);
        people = CreateSource(owner, Speech.Chat);
    }

    AudioSource CreateSource(GameObject owner, Speech initial)
    {
        var source = owner.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.volume = 0;
        source.clip = lines[(int)initial].First;
        return source;
    }

    internal static bool CanSpeak(CitizenBehaviour person) =>
        person && person is not Citizen_Blockman && person.isActiveAndEnabled && !person.isStunned &&
        person.stats && person.stats.CurrentStatus is Status.Alive or Status.Injured;

    internal void Speak(Speech action, CitizenBehaviour speaker, Building room, Camera view, float gain)
    {
        if (gain <= 0 || !CanSpeak(speaker))
            return;

        float now = Time.unscaledTime;
        bool officer = action is Speech.Pursuit or Speech.Arrest;
        bool casual = action is Speech.Chat or Speech.Shopping;
        if (action == Speech.Panic && now < nextPanic)
            return;
        if (now < (officer ? nextPolice : casual ? nextConversation : nextEmergency))
            return;

        float pan = 0;
        if (action == Speech.Shopping)
        {
            if (!room || room != HouseInterior.Observed || !speaker.inBuilding)
                return;
        }
        else
        {
            if (speaker.inBuilding || StreetIsMuted || !view)
                return;
            float nearby = LocalAmbience.Proximity(view, speaker.transform.position, out pan);
            if (nearby <= .1f)
                return;
            gain *= nearby;
        }

        var clip = lines[(int)action].Draw(random);
        if (!clip)
            return;
        var source = officer ? police : people;
        source.clip = clip;
        source.panStereo = pan;
        source.volume = gain;
        source.Play();
        if (officer)
            nextPolice = now + 3;
        else
        {
            shop = room;
            peopleGain = gain;
            frightened = action == Speech.Panic ? speaker : null;
        }
        if (action == Speech.Panic)
            nextPanic = now + 2.2f + (float)random.NextDouble() * 2;
        else if (!casual)
            nextEmergency = now + 2;
        nextConversation = now + (casual ? 4.5f : 2.5f);
    }

    static bool StreetIsMuted => CityInterior.IsOpen || PlanetDistricts.IsUnderground;

    internal bool Mix()
    {
        if (StreetIsMuted && police.isPlaying)
            police.Stop();
        if (!people.isPlaying)
            return police.isPlaying;
        if (!CanStillHear())
        {
            if (frightened is not null && people.time < .35f)
                nextPanic = 0;
            people.Stop();
            return police.isPlaying;
        }

        float target = police.isPlaying ? .28f * peopleGain : peopleGain;
        people.volume = Mathf.MoveTowards(people.volume, target, 4 * Time.unscaledDeltaTime);
        return true;
    }

    bool CanStillHear()
    {
        if (shop is not null)
            return shop && shop == HouseInterior.Observed;
        if (StreetIsMuted)
            return false;
        return frightened is null || CanSpeak(frightened) && !frightened.inBuilding;
    }

    internal void Stop()
    {
        police.Stop();
        people.Stop();
        nextPolice = nextEmergency = nextConversation = nextPanic = 0;
        shop = null;
        frightened = null;
    }
}
