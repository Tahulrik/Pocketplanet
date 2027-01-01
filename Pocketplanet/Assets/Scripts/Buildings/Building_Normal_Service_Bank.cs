using System.Collections;
using System.Collections.Generic;
using Citizens;
using UnityEngine;
namespace Buildings
{
	public class Building_Normal_Service_Bank : Building_Normal_Service {

        float MaxMoney = 1000f;
        internal int RecoveryBonus { get; set; }
        internal override bool TakesDamage => false;
        protected override bool CanBurn => false;
        // Cities from before the bank was for good can have a spare one.
        internal override bool CanBeDemolished => GameHandler.Instance.Treasury.Bank is { } main && main != this;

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
