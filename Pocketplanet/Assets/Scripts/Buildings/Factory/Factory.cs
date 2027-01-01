using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Makes one kind of goods for the shops around it, and its smoke bothers the homes around it.</summary>
	public sealed partial class Factory : Building, ILandmark, IGoodsSource, IHasRange
	{
		const int MostCustomers = 4;
		const int BasicStockBonus = 20;
		internal const float Range = 8f;
		const float SmokeDistance = 4f;
		const float SmokeNuisance = 10f;
		static readonly List<Factory> factories = new();

		[SerializeField] Sprite van;
		readonly List<Building_Normal_Service> customers = new();
		int nextCustomer;

		internal Goods Product { get; private set; } = Goods.Food;
		internal Sprite Van => van;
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
			DeliveryVan.Park(this);
		}

		internal void Make(Goods product) => Product = product;

		Goods IGoodsSource.Product => Product;

		bool IGoodsSource.Supplies(Building_Normal_Service shop, Goods goods) =>
			(Product & goods) != 0 && Running && Reaches(shop);

		ArcRange IHasRange.ReachedFrom(float arc) => Reach.Roads.Within(arc, Range);

		bool Reaches(Component shop) => Reach.IsWithinDrive(this, shop, Range);

		internal static int SmokeAt(Building home)
		{
			int worst = 0;
			foreach (var factory in factories)
				if (factory.Nuisance > worst && factory.Running && Reach.IsWithinWalk(home, factory, SmokeDistance))
					worst = factory.Nuisance;
			return worst;
		}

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
