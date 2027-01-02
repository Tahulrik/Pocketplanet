using System.Collections.Generic;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

internal sealed class HeroIdentity : MonoBehaviour
{
    static readonly List<HeroIdentity> all = new();
    Citizen_Civilian resident;
    float nextCheck;
    Citizen.Gender gender;
    internal bool Known { get; private set; }
    internal Citizen_Blockman Avatar { get; private set; }
    internal string Title => gender == Citizen.Gender.female ? "Blockwoman" : "Blockman";
    internal static int Count => all.Count;
    internal static bool CanChoose => Candidate(false) != null;

    internal static HeroIdentity Choose()
    {
        var person = Candidate(true);
        return person == null ? null : Assign(person, false);
    }

    static Citizen_Civilian Candidate(bool random)
    {
        if (all.Count >= 2)
            return null;
        Citizen_Civilian result = null;
        int seen = 0;
        foreach (var actor in WorldObjects.People)
        {
            if (actor is not Citizen_Civilian person || person == null || person.Sickness != null || person.Wolf != null
                || person.HomeBuilding == null || person.TryGetComponent<HeroIdentity>(out _)
                || Occupied(person.GetComponent<Citizen>().gender))
                continue;
            if (!random)
                return person;
            if (Random.Range(0, ++seen) == 0)
                result = person;
        }
        return result;
    }

    static bool Occupied(Citizen.Gender slot)
    {
        foreach (var hero in all)
            if (hero.gender == slot)
                return true;
        return false;
    }

    internal static bool ClaimedByAnother(Buildings.Building place, CitizenBehaviour person)
    {
        foreach (var hero in all)
            if (hero.resident != null && hero.resident != person && hero.resident.Errand is HeroDuty duty && duty.Hideout == place)
                return true;
        return false;
    }

    internal static HeroIdentity Assign(Citizen_Civilian person, bool known)
    {
        var slot = person.GetComponent<Citizen>().gender;
        if (Occupied(slot))
            return null;
        var identity = person.gameObject.AddComponent<HeroIdentity>();
        identity.gender = slot;
        identity.resident = person;
        identity.Known = known;
        all.Add(identity);
        return identity;
    }

    void Update()
    {
        if (Time.time < nextCheck || Saving.CitySaver.IsLoading || CityInterior.IsOpen || resident == null)
            return;
        nextCheck = Time.time + .4f;
        if (resident.Errand is HeroDuty)
            return;
        if (Avatar != null)
            Return();
        var now = resident.GetComponent<Citizen>().gender;
        if (now != gender)
        {
            if (Occupied(now))
            {
                Destroy(this);
                return;
            }
            gender = now;
        }
        if (!Disaster.Active || resident.Sickness != null || resident.isStunned || resident.IsInvited
            || resident.Travel.Riding || resident.Travel.Vehicle != null || resident.stats.CurrentStatus != Status.Alive
            || resident.CurrentAction is { actionPaused: true } || resident.GetComponent<HostileCitizenTarget>().isTargeted)
            return;
        if (resident.Job is { } job && (job.IsCrewInSpace || job.Place != null && !job.Place.CanRelease(resident)))
            return;
        if (resident.CurrentAction is not (HomeVisit or WorkVisit or SeekShelter)
            && (resident.inBuilding || !resident.transform.GetChild(0).gameObject.activeInHierarchy))
            return;
        if (resident.CurrentAction is not (null or FreeTime or WaitAction or BuildingVisit or SeekShelter)
            || resident.CurrentState == ActionState.Talking || HeroHideout.Find(resident) is not { } hideout)
            return;
        if (resident.CurrentAction is SeekShelter shelter)
            shelter.LeaveAt(resident.transform.position);
        else if (resident.CurrentAction is HomeVisit or WorkVisit)
            resident.CurrentAction.StopAction();
        if (resident.inBuilding || !resident.transform.GetChild(0).gameObject.activeInHierarchy)
            return;
        resident.CurrentAction?.StopAction();
        resident.Job?.Quit();
        resident.CurrentAction = new HeroDuty(resident, this, hideout);
    }

    internal void Change()
    {
        var camera = CameraRig.Controller;
        bool witnessed = camera != null && camera.WatchingNow(transform);
        Known |= witnessed;
        Avatar = EventHandler.FlyOut(GameHandler.Instance.Blockman, transform.position, gender);
        Avatar.Identity = this;
        if (witnessed)
            camera.Follow(Avatar.transform);
    }

    internal void Return()
    {
        if (Avatar != null)
        {
            if (CameraRig.Controller is { } camera && camera.WatchingNow(Avatar.transform))
                camera.StopFollowing();
            Destroy(Avatar.gameObject);
        }
        Avatar = null;
    }

    internal string CivilianName => CharacterNames.Ordinary(gameObject);

    void OnDestroy()
    {
        all.Remove(this);
        if (Avatar != null)
            Destroy(Avatar.gameObject);
    }
}
