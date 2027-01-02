using System.Collections.Generic;
using Citizens;
using Citizens.Jobs;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Makes one kind of goods for the shops around it, and its smoke bothers the homes around it.</summary>
	public partial class Factory : GrowingLandmark, IGoodsSource, IHasRange, IBadNeighbour, IBusiness
	{
		const int BasicStockBonus = 1;
		const float SmokeNuisance = 10f;
		static readonly List<Factory> factories = new();
		internal static IReadOnlyList<Factory> ActiveFactories => factories;

		[SerializeField] Sprite van;
		readonly List<Building_Normal_Service> customers = new();
		int nextCustomer;
		float attendedUntil;

		internal Goods Product { get; private set; } = Goods.Food;
		internal Sprite Van => van;
		internal int MostCustomers => LevelRules.At(LevelRules.FactoryShops, Level);
		float Range => LevelRules.At(LevelRules.FactoryRange, Level);
		internal int ExtraStockBonus { get; set; }
		internal int SmokeFiltered { get; set; }
		/// <summary>Happiness for everybody who buys something in a shop it delivered to.</summary>
		internal int StockBonus => BasicStockBonus + ExtraStockBonus;
		public bool Running => IsOperational && !IsOnFire && IsAttended;
		internal override int Posts => 1;
		/// <summary>Whether somebody works here, or has only just left for a meal.</summary>
		bool IsAttended => IsStaffed || Time.time < attendedUntil;
		public virtual int Nuisance => Mathf.RoundToInt(SmokeNuisance * (100 - SmokeFiltered) / 100f);

		void OnEnable()
		{
			factories.Add(this);
			GoodsSupply.Register(this);
			NeighbourNuisance.Register(this);
		}

		void OnDisable()
		{
			factories.Remove(this);
			GoodsSupply.Unregister(this);
			NeighbourNuisance.Unregister(this);
		}

		protected override void Start()
		{
			base.Start();
			for (int i = 0; i < Vans; i++)
				DeliveryVan.Park(this, i);
		}

		protected override void Update()
		{
			base.Update();
			if (IsStaffed)
				RunOn();
		}

		void RunOn() => attendedUntil = Time.time + JobRules.UnattendedSeconds;

		bool IBusiness.TryLoseLevel() => Growth.TryLower();

		internal int Vans => LevelRules.At(LevelRules.FactoryVans, Level);

		private protected override void Grow()
		{
			int before = Vans;
			base.Grow();
			for (int i = before; i < Vans; i++)
				DeliveryVan.Park(this, i);
		}

		internal override string NextBenefit => $"Range +{(LevelRules.At(LevelRules.FactoryRange, Level + 1) / Range - 1f) * 100f:0}%"
			+ $"\nVans {LevelRules.At(LevelRules.FactoryVans, Level + 1)} · Shops {LevelRules.At(LevelRules.FactoryShops, Level + 1)}";

		internal override ArcRange? NextReach(float arc) =>
			Reach.Roads.Within(arc, LevelRules.At(LevelRules.FactoryRange, Level + 1));

		internal void Make(Goods product) => Product = product;

		bool IGoodsSource.SuppliesAt(float arc, Goods goods) =>
			Makes(goods) && Running && WouldReach(arc, Reach.ArcOf(this));

		/// <summary>Whether the shop sells what it makes. A general store takes anything.</summary>
		internal bool HasGoodsFor(Building_Normal_Service shop) => shop.IsShop && Makes(shop.Products);

		bool Makes(Goods goods) => goods == Goods.None || (Product & goods) != 0;

		/// <summary>Whether its vans would drive that far from another place.</summary>
		internal bool WouldReach(float shopArc, float ownArc) => Reach.Roads.Walk(ownArc, shopArc) <= Range;

		ArcRange IHasRange.ReachedFrom(float arc) => Reach.Roads.Within(arc, Range);

		/// <summary>The shops in range that it has goods for, the nearest first.</summary>
		internal IReadOnlyList<Building_Normal_Service> FindCustomers()
		{
			customers.Clear();
			if (GameHandler.Instance == null || Reach.Land == null)
				return customers;
			foreach (var service in GameHandler.Instance.Finances.Services)
				if (service != null && HasGoodsFor(service) && service.Open && Reach.IsWithinDrive(this, service, Range))
					customers.Add(service);
			customers.Sort((a, b) => DriveTo(a).CompareTo(DriveTo(b)));
			if (customers.Count > MostCustomers)
				customers.RemoveRange(MostCustomers, customers.Count - MostCustomers);
			return customers;
		}

		internal Building_Normal_Service NextCustomer()
		{
			var shops = FindCustomers();
			return shops.Count == 0 ? null : shops[nextCustomer++ % shops.Count];
		}

		float DriveTo(Component shop) => Reach.Roads.Walk(Reach.ArcOf(this), Reach.ArcOf(shop));
	}
}
