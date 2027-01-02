using UnityEngine;

namespace Buildings
{
    public sealed class VillainLair : Building, ILandmark, IComesByItself
    {
        float nextSearch;
        bool collapsing;

        internal override bool CanMove => false;
        internal override bool CanBeDemolished => collapsing;
        public override bool IsOperational => Ready && !GodMode.ProtectCity;

        void IComesByItself.Appear() => Fade.In(this);

        protected override void Update()
        {
            if (!IsOperational || Saving.CitySaver.IsLoading || CityInterior.IsOpen
                || VillainIdentity.Current != null || Time.time < nextSearch)
                return;
            nextSearch = Time.time + 5;
            VillainIdentity.Choose(this);
        }

        private protected override void GiveWay()
        {
            collapsing = true;
            if (VillainIdentity.Current != null)
                VillainIdentity.Current.Revoke(this);
            base.GiveWay();
        }
    }
}
