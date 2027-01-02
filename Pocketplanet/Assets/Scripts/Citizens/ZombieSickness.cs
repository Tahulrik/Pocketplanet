using System.Collections.Generic;
using Citizens.Actions;
using Saving;
using UnityEngine;

namespace Citizens
{
    internal sealed class ZombieSickness
    {
        const float ReachOfBite = .23f;
        static readonly List<ZombieSickness> cases = new();
        readonly Citizen_Civilian patient;
        readonly bool severe;
        readonly SpriteRenderer mask;
        float contagiousAt;
        float nextSearch;
        float direction = 1;
        Citizen_Civilian victim;

        float Interval => severe ? 15 : 45;
        int Limit => severe ? 16 : 6;
        internal static int Count => cases.Count;
        // A brief stun stops a bite, but only subduing the last walker makes the streets safe.
        internal static bool OutbreakActive => cases.Exists(infection => infection.Loose);
        bool Loose => patient != null && !patient.inBuilding && !patient.Travel.Riding
            && patient.stats.CurrentStatus is Status.Alive or Status.Injured;
        internal bool OnFoot => Loose && !patient.isStunned;

        ZombieSickness(Citizen_Civilian person, bool severe)
        {
            patient = person;
            this.severe = severe;
            cases.Add(this);
            person.Sickness = this;
            person.mood.Sick = true;
            person.Job?.Quit();
            person.CurrentAction?.StopAction();
            person.CurrentAction = new ZombieWalk(person, this);
            mask = CitizenLayers.Add(person, "Zombie", 14);
            mask.sprite = Resources.Load<Sprite>("Night/Zombie");
            contagiousAt = Time.time + Interval;
        }

        internal static bool Susceptible(Citizen_Civilian person) =>
            person != null && person.Sickness == null && person.Wolf == null && !person.IsInvited && !person.inBuilding
            && !person.isStunned && !person.Travel.Riding && person.Travel.Vehicle == null && !person.HiddenOnBridge
            && person.stats.CurrentStatus == Status.Alive && person.CurrentState == ActionState.Idle
            && person.CurrentAction is null or FreeTime { actionPaused: false } or WaitAction { actionPaused: false }
            && person.transform.GetChild(0).gameObject.activeInHierarchy && person.HomeBuilding != null
            && !person.TryGetComponent<SecretIdentity>(out _);

        internal static bool Infect(Citizen_Civilian person, bool severe)
        {
            if (GodMode.ProtectCity || Count >= (severe ? 16 : 6) || !Susceptible(person))
                return false;
            new ZombieSickness(person, severe);
            return true;
        }

        internal void Save(SavedValues to)
        {
            to.Set("infection", severe ? 2 : 1);
            to.Set("knockedOut", patient.stats.CurrentStatus == Status.Incapacitated);
            to.Set("cooldown", Mathf.Max(0, contagiousAt - Time.time));
        }

        internal static void Restore(Citizen_Civilian person, SavedValues from)
        {
            var sickness = new ZombieSickness(person, from.Whole("infection") == 2);
            sickness.contagiousAt = Time.time + from.Number("cooldown");
        }

        internal void Cure()
        {
            cases.Remove(this);
            patient.Sickness = null;
            patient.mood.Sick = false;
            Object.Destroy(mask.gameObject);
            if (patient.CurrentAction is ZombieWalk)
                patient.CurrentAction.StopAction();
        }

        internal void Forget() => cases.Remove(this);

        internal static Citizen_Civilian Nearest(Vector3 place, float distance, EmergencyStation station = null)
        {
            Citizen_Civilian nearest = null;
            float best = distance * distance;
            foreach (var infection in cases)
            {
                if (!infection.OnFoot || station != null && (infection.HasPursuer || !infection.ReachableBy(station)))
                    continue;
                float gap = (infection.patient.transform.position - place).sqrMagnitude;
                if (gap >= best)
                    continue;
                nearest = infection.patient;
                best = gap;
            }
            return nearest;
        }

        internal CitizenBehaviour Pursuer { get; set; }
        bool ReachableBy(EmergencyStation station) => station is CallStation ? station.Serves(patient)
            : Reach.IsWithinWalk(station, patient, station.ServiceRange);
        bool HasPursuer => Pursuer != null && Pursuer.Errand is SubdueZombie chase && chase.Target == patient;

        internal void KnockOut()
        {
            if (!OnFoot)
                return;
            patient.stats.Sedate();
            patient.stats.CallForHelp();
            ComicPunch.Show(patient.transform.position, patient.transform.up);
        }

        internal void Walk()
        {
            if (!OnFoot)
                return;
            if (Time.time >= contagiousAt && Count < Limit && !GodMode.ProtectCity)
                Seek();
            else
                victim = null;
            if (!patient.Travel.Stroll(direction, 2.4f * Time.deltaTime))
                direction *= -1;
            patient.CurrentSubState = SubState.Moving;
            CitizenAction.Turn(patient, direction > 0 ? WalkDirection.Left : WalkDirection.Right);
        }

        void Seek()
        {
            if (Time.time >= nextSearch)
            {
                victim = FindVictim();
                nextSearch = Time.time + .6f;
            }
            if (!Susceptible(victim))
                return;
            float from = Reach.ArcOf(patient);
            float to = Reach.ArcOf(victim);
            if (Reach.Land.Walk(from, to) <= ReachOfBite && Infect(victim, severe))
            {
                contagiousAt = Time.time + Interval;
                victim = null;
            }
            else
                direction = Reach.Land.Heading(from, to);
        }

        Citizen_Civilian FindVictim()
        {
            float best = 4;
            Citizen_Civilian found = null;
            float from = Reach.ArcOf(patient);
            foreach (var person in WorldObjects.People)
            {
                if (person is not Citizen_Civilian other || !Susceptible(other))
                    continue;
                float distance = Reach.Land.Walk(from, Reach.ArcOf(other));
                if (distance >= best)
                    continue;
                best = distance;
                found = other;
            }
            return found;
        }
    }

    internal sealed class ZombieWalk : CitizenAction
    {
        readonly ZombieSickness sickness;

        internal ZombieWalk(Citizen_Civilian person, ZombieSickness sickness)
        {
            Self = person;
            this.sickness = sickness;
        }

        public override void ExecuteAction()
        {
            if (!actionPaused)
                sickness.Walk();
        }
    }
}
