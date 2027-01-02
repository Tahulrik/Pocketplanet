using UnityEngine;

namespace Citizens.Actions
{
    internal sealed class SubdueZombie : PublicServantAction
    {
        readonly EmergencyStation station;
        internal Citizen_Civilian Target { get; private set; }

        internal SubdueZombie(CitizenBehaviour officer, EmergencyStation home, Citizen_Civilian patient)
        {
            Self = officer;
            station = home;
            Target = patient;
            patient.Sickness.Pursuer = officer;
            animator = officer.anim;
            ExitBuilding(home);
            StartRunning();
        }

        public override void ExecuteAction()
        {
            if (actionPaused || station == null)
                return;
            if (Target != null && Target.Sickness is { OnFoot: true } illness
                && (station is CallStation ? Buildings.CrewRoute.Allows(station, Self, Target)
                    : Reach.IsWithinWalk(station, Target, station.ServiceRange + 1)))
            {
                if (Vector2.Distance(Self.transform.position, Target.transform.position) > .4f)
                {
                    targetPosition = Target.transform;
                    MoveToTarget(Self.CurrentMoveSpeed);
                    return;
                }
                illness.KnockOut();
            }
            Target = null;
            targetPosition = station.transform;
            if (!ReachedTarget(Self.gameObject, targetPosition.position))
            {
                MoveToTarget(Self.CurrentMoveSpeed);
                return;
            }
            StopRunning();
            EnterBuilding(station);
            station.ReturnFromPatrol(Self);
            StopAction();
        }

        protected override void OnUnreachable()
        {
            Target = null;
            ReturnAtOnce();
        }
    }
}
