using System.Collections.Generic;
using Buildings;

internal static class FactoryActions
{
	static readonly Goods[] Products = { Goods.Food, Goods.Cars, Goods.Construction, Goods.Haircuts, Goods.Electronics };

	public static ContextAction ChooseProduct(Factory factory)
	{
		var choices = new List<ContextAction>();
		foreach (var product in Products)
			choices.Add(new ContextAction(NameOf(product), _ => factory.Make(product), icon: ActionIcons.Inside,
				availableWhen: () => factory != null && factory.Product != product));
		return new ContextAction("Product", choices, ActionIcons.Upgrade, NameOf(factory.Product));
	}

	public static string Describe(Factory factory) => factory.Running
		? $"Makes {NameOf(factory.Product).ToLowerInvariant()}\nSupplies {factory.FindCustomers().Count} shops"
		: "Stopped";

	static string NameOf(Goods product) => product switch
	{
		Goods.Construction => "Tools",
		Goods.Haircuts => "Hair care",
		_ => product.ToString()
	};
}
