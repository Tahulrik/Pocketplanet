using Citizens.Jobs;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    /// <summary>Supplies the whole city while somebody works there, and for a while after they left. At its highest level it needs nobody.</summary>
    public sealed partial class UtilityPlant : Building, IGrows, IBadNeighbour, IHasRange
    {
        const float FirstFrontHeight = 801f;
        const int PowerNuisance = 8;
        const int WaterNuisance = 5;

        [SerializeField] UtilityKind service;
        float reserve = JobRules.UnattendedSeconds;
        BuildingGrowth growth;

        public UtilityKind Service => service;
        public override bool IsOperational => Ready && (RunsAlone || IsStaffed || reserve > 0f);
        public bool Running => IsOperational && !IsOnFire;
        public int Nuisance => service == UtilityKind.Power ? PowerNuisance : WaterNuisance;
        internal override int Posts => RunsAlone ? 0 : 1;
        internal override bool StaffStaysOnDuty => true;
        internal override bool AdmitsStaff => Ready;
        internal bool RunsAlone => float.IsInfinity(FullReserve);
        float FullReserve => LevelRules.At(LevelRules.PlantReserve, Growth.Level);

        internal BuildingGrowth Growth => growth ??= new BuildingGrowth(this);
        BuildingGrowth IGrows.Growth => Growth;
        internal override IWorkInProgress Work => Growth.Work ?? base.Work;
        string IGrows.NextBenefit => PlantBenefit.Of(service, Growth.Level + 1);
        float IGrows.RoomFrontHeight => FirstFrontHeight;
        Sprite IGrows.FrontAt(int level) => StationFront.Raised($"{service}Plant", level);
        ArcRange? IGrows.NextReach(float arc) => null;

        // Its supply reaches everywhere, so only its bad air has an end.
        ArcRange IHasRange.ReachedFrom(float arc) => NeighbourNuisance.Around(arc);

        void IGrows.Grow()
        {
            Growth.Raise();
            reserve = Mathf.Max(reserve, FullReserve);
        }

        internal override IWorkCover RaiseCover(ScaffoldPurpose purpose) => purpose == ScaffoldPurpose.Upgrade
            ? Growth.RaiseScaffold()
            : base.RaiseCover(purpose);

        internal override bool IsVital => !RunsAlone && Utilities != null && !Utilities.HasOtherWorkers(this);
        internal float RunsOnFor => IsStaffed || float.IsInfinity(reserve) ? 0f : Mathf.Max(0f, reserve);

        protected override void Start()
        {
            base.Start();
            Utilities.Register(this);
            NeighbourNuisance.Register(this);
        }

        protected override void Update()
        {
            base.Update();
            if (IsStaffed)
                reserve = FullReserve;
            else if (Ready && !Saving.CitySaver.IsLoading && !Utilities.HasClean(service))
                reserve -= Time.deltaTime;
        }

        void OnDestroy()
        {
            NeighbourNuisance.Unregister(this);
            if (Utilities != null)
                Utilities.Unregister(this);
        }
    }
}
