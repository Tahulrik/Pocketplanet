using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Buildings;
using Citizens;

public partial class Building_Normal_Service : Building_Normal {

	internal virtual Goods Products => Goods.None;
	internal bool Open => IsOperational && !IsOnFire;
	internal bool Trading => DoesBusiness && IsStaffed;
	internal override bool DoesBusiness => Open && GoodsSupply.Covers(this);
	internal override int Posts => 1;
	internal int RoomHappiness { get; set; }
	internal ShopStock Stock { get; } = new();
	/// <summary>For everybody who has finished shopping here.</summary>
	internal int VisitorHappiness => RoomHappiness + Stock.BonusAt(Time.time);
	private protected virtual string Sign => Facade.sprite.name;
	protected void ShowSign() => BuildingSign.Show(this, Sign);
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
		ShowSign();
		if (GameHandler.Instance != null)
			GameHandler.Instance.Finances.Register(this);

		targetScript = GetComponent<HostileCitizenTarget> ();

		buildingSize = BuildingSize.Special;

		targetScript.SetValidTarget(IsOperational);


	}

    internal void Please(CitizenBehaviour customer)
    {
        if (Trading && customer.mood != null)
            customer.mood.Enjoy(BuffKind.Shops, Kinds.ToString(), VisitorHappiness);
    }

    protected override void Update()
	{
		base.Update();
		NoteStaff();
		if (!IsOperational)
		{
			targetScript.SetValidTarget(false);
			return;
		}

		targetScript.SetValidTarget(!targetScript.isTargeted && !targetScript.actionInProgress);
	}
		

}
