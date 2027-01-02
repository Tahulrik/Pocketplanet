using Buildings;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens
{
    internal sealed class Werewolf
    {
        readonly Citizen_Civilian person;
        readonly SpriteRenderer mask;
        readonly Daylight clock;
        float nextHowl;

        internal Werewolf(Citizen_Civilian person)
        {
            this.person = person;
            clock = Daylight.For(PlanetHost.Active);
            mask = CitizenLayers.Add(person, "Werewolf", 14);
            mask.sprite = Resources.Load<Sprite>("Night/Wolf");
            mask.enabled = false;
        }

        internal void Check()
        {
            mask.enabled = !clock.IsDay(person.transform.position);
            if (!mask.enabled || Time.time < nextHowl || !Fright.InStreet(person))
                return;
            nextHowl = Time.time + 1;
            Fright.Scare(person.transform.position, true);
        }
    }

    internal sealed class Fright
    {
        float safeUntil;
        float safeFromWolf;
        float runUntil;
        float away;

        internal static bool InStreet(Citizen_Civilian person) => !person.inBuilding && !person.Travel.Riding
            && person.Travel.Vehicle == null && !person.isStunned && !person.IsInvited && !person.HiddenOnBridge
            && person.stats.CurrentStatus == Status.Alive && person.transform.GetChild(0).gameObject.activeInHierarchy
            && person.CurrentAction is not (TalkAction or SpaceTrip or StunAction or { actionPaused: true });

        internal static void Scare(Vector3 place, bool flee)
        {
            if (GodMode.ProtectCity || Saving.CitySaver.IsLoading)
                return;
            foreach (var actor in WorldObjects.People)
            {
                if (actor is not Citizen_Civilian person || person == null || person.Sickness != null || person.Wolf != null
                    || (person.transform.position - place).sqrMagnitude > .81f || !InStreet(person))
                    continue;
                var fear = person.Fear ??= new Fright();
                if (Time.time < (flee ? fear.safeFromWolf : fear.safeUntil))
                    continue;
                fear.safeUntil = Time.time + 30;
                person.mood.Suffer(flee ? 8 : 3);
                if (!flee)
                    continue;
                fear.safeFromWolf = fear.safeUntil;
                fear.away = Mathf.Sign(ArcRange.SignedDelta(Reach.Frame.ToCoord(place).Arc, Reach.ArcOf(person), Reach.Frame.Circumference));
                fear.runUntil = Time.time + 2;
            }
        }

        internal static bool Run(Citizen_Civilian person)
        {
            if (person.Fear is not { } fear || Time.time >= fear.runUntil || !InStreet(person) || person.Sickness != null)
                return false;
            if (!person.Travel.Stroll(fear.away, 8 * Time.deltaTime))
                fear.away *= -1;
            CitizenAction.Turn(person, fear.away > 0 ? WalkDirection.Left : WalkDirection.Right);
            person.CurrentSubState = SubState.Moving;
            return true;
        }
    }
}
