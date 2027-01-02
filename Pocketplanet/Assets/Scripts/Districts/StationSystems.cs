using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>What the wings of one station do. Nothing works without somebody in the core.</summary>
internal sealed class StationSystems
{
    readonly MedicalBay[] bays = new MedicalBay[StationPlan.Places];
    readonly StationLaser[] lasers = new StationLaser[StationPlan.Places];

    internal void Add(int dock, StationPart part, float charge = 0f)
    {
        bays[dock] = part == StationPart.MedicalBay ? new MedicalBay() : null;
        lasers[dock] = part == StationPart.Laser ? new StationLaser(charge) : null;
    }

    /// <summary>Returns the patients who have to leave.</summary>
    internal IReadOnlyList<SpaceTrip> Remove(int dock)
    {
        var patients = bays[dock]?.Patients ?? System.Array.Empty<SpaceTrip>();
        bays[dock] = null;
        lasers[dock] = null;
        return patients;
    }

    internal MedicalBay BayAt(int dock) => bays[dock];
    internal StationLaser LaserAt(int dock) => lasers[dock];
    internal float ChargeAt(int dock) => lasers[dock]?.Charge ?? 0f;

    internal void Run(float seconds)
    {
        for (int dock = 0; dock < StationPlan.Places; dock++)
        {
            bays[dock]?.Treat(seconds);
            lasers[dock]?.Recharge(seconds);
        }
    }

    internal bool TryAdmit(SpaceTrip visitor)
    {
        foreach (var bay in bays)
            if (bay != null && bay.TryAdmit(visitor))
                return true;
        return false;
    }

    internal void Discharge(SpaceTrip patient)
    {
        foreach (var bay in bays)
            bay?.Discharge(patient);
    }

    internal bool TryClaim(MeteorImpact meteor)
    {
        foreach (var laser in lasers)
            if (laser is { IsFree: true })
            {
                laser.Target = meteor;
                return true;
            }
        return false;
    }

    internal bool Claims(MeteorImpact meteor)
    {
        foreach (var laser in lasers)
            if (laser != null && laser.Target == meteor)
                return true;
        return false;
    }

    internal string Describe()
    {
        string text = "";
        foreach (var bay in bays)
            if (bay != null)
                text += $"\nMedical bay: {bay.Patients.Count} / {MedicalBay.Beds} beds";
        foreach (var laser in lasers)
            if (laser != null)
                text += laser.IsReady ? "\nLaser ready" : $"\nLaser ready in {laser.SecondsLeft} s";
        return text;
    }
}
