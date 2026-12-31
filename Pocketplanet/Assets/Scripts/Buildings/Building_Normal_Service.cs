using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Buildings;
using Citizens;

public partial class Building_Normal_Service : Building_Normal {

	public float moneyAmount = 100;
	internal virtual Goods Products => Goods.None;
	internal bool Open => IsOperational && !IsOnFire;
	internal bool Trading => DoesBusiness && IsStaffed;
	internal override bool DoesBusiness => Open && GoodsSupply.Covers(this);
	internal override int Posts => 1;
	int roomSales;
	internal ShopStock Stock { get; } = new();
	internal int SalesBonus
	{
		get => roomSales + Stock.BonusAt(Time.time);
		set => roomSales = value;
	}
	internal bool IsEstablished => Ready;
	HostileCitizenTarget targetScript;

    //add sound and particle when character purchases
   // AudioSource purchaseSound;
    //ParticleSystem purchaseParticle;

	void OnEnable()
	{
		
	}

	void OnDisable()
	{

	}

	protected override void Start()
	{
		base.Start ();
		BuildingSign.Show(this, Facade.sprite.name);
		if (GameHandler.Instance != null)
			GameHandler.Instance.Finances.Register(this);

		targetScript = GetComponent<HostileCitizenTarget> ();

		buildingSize = BuildingSize.Special;

		targetScript.SetValidTarget(IsOperational);


	}

    public void BuyItem(CitizenBehaviour customer)
    {
        if (Trading)
            CompletePurchase(customer);
    }

    protected virtual void CompletePurchase(CitizenBehaviour customer)
    {
        var boughtItemPrice = (customer.stats.MoneyAmount / 100f) * Random.Range(1f, 15f) * (1f + SalesBonus / 100f);
        if (customer.stats.MoneyAmount >= boughtItemPrice)
        {
            moneyAmount += boughtItemPrice;
            customer.stats.MoneyAmount -= boughtItemPrice;
            //add happiness to costumer
        }

    }

    protected override void Update()
	{
		base.Update();
		if (!IsOperational)
		{
			targetScript.SetValidTarget(false);
			return;
		}

		if (targetScript.GetValidTarget ()) {
			if (moneyAmount <= 0) {
				targetScript.SetValidTarget (false);
			} else if (targetScript.isTargeted) {
				targetScript.SetValidTarget (false);
			}
			else if(targetScript.actionInProgress)
			{
				targetScript.SetValidTarget (false);
			}
		} else {
			if (moneyAmount > 0) {
				if (!targetScript.actionInProgress && !targetScript.isTargeted) {
					targetScript.SetValidTarget (true);
				}
			} 
		}
	}
		

}
