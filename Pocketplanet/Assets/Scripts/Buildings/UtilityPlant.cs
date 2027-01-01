using Citizens.Jobs;
using UnityEngine;

namespace Buildings
{
    /// <summary>Supplies the whole city while somebody works there, and for a while after they left.</summary>
    public sealed partial class UtilityPlant : Building
    {
        [SerializeField] UtilityKind service;
        float reserve = JobRules.UnattendedSeconds;

        public UtilityKind Service => service;
        public override bool IsOperational => Ready && (IsStaffed || reserve > 0f);
        internal override int Posts => 1;
        internal override bool StaffStaysOnDuty => true;
        internal override bool AdmitsStaff => Ready;
        internal override bool IsVital => Utilities != null && !Utilities.HasOtherWorkers(this);
        internal float RunsOnFor => IsStaffed || float.IsInfinity(reserve) ? 0f : Mathf.Max(0f, reserve);

        protected override void Start()
        {
            base.Start();
            Utilities.Register(this);
        }

        protected override void Update()
        {
            base.Update();
            if (IsStaffed)
                reserve = JobRules.UnattendedSeconds;
            else if (Ready && !Saving.CitySaver.IsLoading)
                reserve -= Time.deltaTime;
        }

        void OnDestroy()
        {
            if (Utilities != null)
                Utilities.Unregister(this);
        }
    }
}
