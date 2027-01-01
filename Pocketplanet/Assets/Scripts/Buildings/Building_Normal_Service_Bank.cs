using System.Collections;
using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
namespace Buildings
{
	public partial class Building_Normal_Service_Bank : Building_Normal_Service, IStartsSmall, IGrows {

        const float FullFrontHeight = 963f;
        BuildingGrowth growth;

        float MaxMoney = 1000f;
        internal int RecoveryBonus { get; set; }
        internal override bool TakesDamage => false;
        protected override bool CanBurn => false;
        // Cities from before the bank was for good can have a spare one.
        internal override bool CanBeDemolished => IsSpare;
        internal bool IsSpare => GameHandler.Instance.Treasury.Bank is { } main && main != this;

        internal BuildingGrowth Growth => growth ??= new BuildingGrowth(this);
        BuildingGrowth IGrows.Growth => Growth;
        bool IStartsSmall.IsSmall => Growth.Level == 1;
        internal bool Outranks(Building_Normal_Service_Bank other) => Growth.Level != other.Growth.Level
            ? Growth.Level > other.Growth.Level : Growth.Work != null && other.Growth.Work == null;
        internal int PointRoom => LevelRules.At(LevelRules.BankRoom, Growth.Level);
        internal override IWorkInProgress Work => Growth.Work ?? base.Work;
        string IGrows.NextBenefit => $"Room for {LevelRules.At(LevelRules.BankRoom, Growth.Level + 1)} points\nDaily interest, {Interest.Describe(Growth.Level + 1)}";
        float IGrows.RoomFrontHeight => FullFrontHeight;
        Sprite IGrows.FrontAt(int level) => StationFront.Raised("Bank", level);
        ArcRange? IGrows.NextReach(float arc) => null;
        void IGrows.Grow() => Growth.Raise();

        internal override IWorkCover RaiseCover(ScaffoldPurpose purpose) => purpose == ScaffoldPurpose.Upgrade
            ? Growth.RaiseScaffold()
            : base.RaiseCover(purpose);

        protected override void Update()
        {
            base.Update();
            if (!IsOperational)
                return;

            if (moneyAmount < MaxMoney)
            {

                moneyAmount += Time.deltaTime * 0.05f * (1f + RecoveryBonus / 100f);
            }

            moneyAmount = Mathf.Clamp(moneyAmount, 0, MaxMoney);
        }

        protected override void CompletePurchase(CitizenBehaviour customer)
        {
            var boughtItemPrice = (moneyAmount / 100f) * Random.Range(1f, 10f);

            boughtItemPrice = Mathf.Clamp(boughtItemPrice, 30, 100);

            customer.stats.MoneyAmount += boughtItemPrice;
            moneyAmount -= boughtItemPrice;
        }
    }
}
