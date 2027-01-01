using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Makes one kind of goods for the shops around it, and its smoke bothers the homes around it.</summary>
	public sealed partial class Factory : GrowingLandmark, IGoodsSource, IHasRange
	{
		const int BasicStockBonus = 20;
		const float SmokeDistance = 4f;
		const float SmokeNuisance = 10f;
		static readonly List<Factory> factories = new();

		[SerializeField] Sprite van;
		readonly List<Building_Normal_Service> customers = new();
		int nextCustomer;

		internal Goods Product { get; private set; } = Goods.Food;
		internal Sprite Van => van;
		internal int MostCustomers => LevelRules.At(LevelRules.FactoryShops, Level);
		float Range => LevelRules.At(LevelRules.FactoryRange, Level);
		internal int ExtraStockBonus { get; set; }
		internal int SmokeFiltered { get; set; }
		internal int StockBonus => BasicStockBonus + ExtraStockBonus;
		internal bool Running => IsOperational && !IsOnFire;
		int Nuisance => Mathf.RoundToInt(SmokeNuisance * (100 - SmokeFiltered) / 100f);

		void OnEnable()
		{
			factories.Add(this);
			GoodsSupply.Register(this);
		}

		void OnDisable()
		{
			factories.Remove(this);
			GoodsSupply.Unregister(this);
		}

		protected override void Start()
		{
			base.Start();
			for (int i = 0; i < Vans; i++)
				DeliveryVan.Park(this, i);
		}

		int Vans => LevelRules.At(LevelRules.FactoryVans, Level);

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

		Goods IGoodsSource.Product => Product;

		bool IGoodsSource.Supplies(Building_Normal_Service shop, Goods goods) =>
			(Product & goods) != 0 && Running && Reaches(shop);

		bool IGoodsSource.SuppliesAt(float arc, Goods goods) =>
			(Product & goods) != 0 && Running && WouldReach(arc, Reach.ArcOf(this));

		/// <summary>Whether its vans would drive that far from another place.</summary>
		internal bool WouldReach(float shopArc, float ownArc) => Reach.Roads.Walk(ownArc, shopArc) <= Range;

		ArcRange IHasRange.ReachedFrom(float arc) => Reach.Roads.Within(arc, Range);

		bool Reaches(Component shop) => Reach.IsWithinDrive(this, shop, Range);

		internal static int SmokeAt(Building home) => Reach.Land == null ? 0 : SmokeAt(Reach.ArcOf(home));

		internal static int SmokeAt(float arc, Factory except = null)
		{
			int worst = 0;
			foreach (var factory in factories)
				if (factory != except && factory.Nuisance > worst && factory.Running && Smells(arc, Reach.ArcOf(factory)))
					worst = factory.Nuisance;
			return worst;
		}

		/// <summary>How much worse the air at a home would get with this factory over there.</summary>
		internal int ExtraSmokeAt(float homeArc, float ownArc) =>
			Smells(homeArc, ownArc) ? Mathf.Max(0, Nuisance - SmokeAt(homeArc, this)) : 0;

		static bool Smells(float homeArc, float factoryArc) => Reach.Land.Walk(homeArc, factoryArc) <= SmokeDistance;

		/// <summary>The shops in range that sell its goods, the nearest first.</summary>
		internal IReadOnlyList<Building_Normal_Service> FindCustomers()
		{
			customers.Clear();
			if (GameHandler.Instance == null || Reach.Land == null)
				return customers;
			foreach (var service in GameHandler.Instance.Finances.Services)
				if (service != null && (service.Products & Product) != 0 && service.Open && Reaches(service))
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
