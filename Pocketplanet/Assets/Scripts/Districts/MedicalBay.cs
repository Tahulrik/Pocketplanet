using System.Collections.Generic;

/// <summary>The beds of one medical bay. Whoever lies in one slowly gets over what happened to them.</summary>
internal sealed class MedicalBay
{
    internal const int Beds = 2;
    internal const float SecondsPerPoint = 10f;

    readonly List<SpaceTrip> patients = new();
    float elapsed;

    internal IReadOnlyList<SpaceTrip> Patients => patients;

    internal bool TryAdmit(SpaceTrip visitor)
    {
        if (patients.Count >= Beds || !visitor.NeedsCare)
            return false;
        patients.Add(visitor);
        return true;
    }

    internal void Treat(float seconds)
    {
        patients.RemoveAll(patient => !patient.Exists);
        if (patients.Count == 0)
            return;
        elapsed += seconds;
        while (elapsed >= SecondsPerPoint)
        {
            elapsed -= SecondsPerPoint;
            foreach (var patient in patients)
                patient.Self.mood.Treat(1);
        }
    }

    internal bool Discharge(SpaceTrip patient) => patients.Remove(patient);
}
