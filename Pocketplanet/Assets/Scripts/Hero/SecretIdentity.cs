using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

internal abstract class SecretIdentity : MonoBehaviour
{
    /// <summary>Somebody has just put on their costume.</summary>
    internal static event System.Action<SecretIdentity> Appeared;

    protected Citizen_Civilian resident;
    float nextCheck;

    internal bool Known { get; private protected set; }
    internal Component Avatar { get; private set; }
    internal abstract string Title { get; }
    internal SpecialActions Actions => resident.Interventions;
    internal abstract bool Called { get; }
    internal virtual bool CanRetire => true;
    internal virtual bool Valid => true;
    protected virtual bool KeepRole() => Valid;
    internal string CivilianName => CharacterNames.Ordinary(gameObject);
    protected abstract Component Appear();

    internal static bool Eligible(Citizen_Civilian person) => person != null && !person.RetiredIdentity && person.Sickness == null
        && person.Wolf == null && person.HomeBuilding != null && !person.TryGetComponent<SecretIdentity>(out _);

    internal bool Claims(Buildings.Building place, CitizenBehaviour person) =>
        resident != null && resident != person && resident.Errand is HeroDuty duty && duty.Hideout == place;

    protected virtual void Update()
    {
        if (Time.time < nextCheck || Saving.CitySaver.IsLoading || CityInterior.IsOpen || resident == null)
            return;
        nextCheck = Time.time + .4f;
        if (resident.Errand is HeroDuty)
            return;
        if (Avatar != null)
            Return();
        if (!KeepRole())
        {
            Destroy(this);
            return;
        }
        if (!Called || resident.Sickness != null || resident.isStunned || resident.IsInvited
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
        Avatar = Appear();
        if (witnessed)
            camera.Follow(Avatar.transform);
        Appeared?.Invoke(this);
    }

    internal void Defeat()
    {
        if (Avatar == null || resident == null || resident.RetiredIdentity || GodMode.ProtectCity)
            return;
        var frame = Reach.Frame;
        float arc = Reach.Land.Ashore(Reach.ArcOf(Avatar));
        var hideout = resident.transform.position;
        resident.RetiredIdentity = true;
        if (resident.CurrentAction is HeroDuty duty)
            duty.StopAction();
        else
            Return();
        resident.transform.SetPositionAndRotation(frame.ToWorld(new PlanetCoord(arc, 0)), frame.UprightRotation(arc));
        if (!Reach.Connected(resident, resident.HomeBuilding))
            resident.transform.SetPositionAndRotation(hideout, frame.UprightRotation(frame.ToCoord(hideout).Arc));
        resident.stats.TakeDamage(resident.stats.MaxHealth);
        Destroy(this);
    }

    internal void Return()
    {
        if (Avatar == null)
            return;
        if (CameraRig.Controller is { } camera && camera.WatchingNow(Avatar.transform))
            camera.StopFollowing();
        Avatar.gameObject.SetActive(false);
        Destroy(Avatar.gameObject);
        Avatar = null;
    }

    protected virtual void OnDestroy()
    {
        if (Avatar != null)
            Destroy(Avatar.gameObject);
    }
}
