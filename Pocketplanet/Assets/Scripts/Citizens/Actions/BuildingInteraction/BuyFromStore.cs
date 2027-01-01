using Buildings;
using UnityEngine;

namespace Citizens.Actions
{
	public class BuyFromStore : BuildingVisit
	{
		readonly Building_Normal_Service store;
		internal Goods Product { get; }

		internal BuyFromStore(Citizen_Civilian self, Building_Normal_Service target, Goods product)
			: this(self, target)
		{
			Product = product;
		}

		public BuyFromStore(CitizenBehaviour self, Building_Normal_Service target)
			: base(self, target, Random.Range(7.5f, 15f))
		{
			store = target;
		}

		protected override bool CanEnter => store.Trading;

		protected override void OnArrival()
		{
			if (store is Building_Normal_Service_Store)
				AudioManager.Active?.Speak(Speech.Shopping, Self, store);
		}

		protected override void OnDeparture(bool completed)
		{
			if (!completed || store == null)
				return;
			if (Product == Goods.None)
				store.BuyItem(Self);
			else if (Self is Citizen_Civilian customer)
				ShoppingNeeds.Checkout(customer, store, Product);
			Self.mood.BuyAt(store.Kinds);
		}
	}
}
