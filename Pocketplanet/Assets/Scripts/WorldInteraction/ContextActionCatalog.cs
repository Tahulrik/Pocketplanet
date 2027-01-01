using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ContextActionCatalog
{
	readonly List<IContextActionProvider> providers = new List<IContextActionProvider>
	{
		new BuildingActionProvider(),
		new CitizenActionProvider(),
		new BunkerActionProvider(),
		new VaultActionProvider(),
		new GeneratorActionProvider(),
		new TunnelActionProvider(),
		new TrainActionProvider(),
		new MoveStandActionProvider(),
		new ActorActionProvider()
	};

	public List<ContextAction> For(GameObject target) =>
		providers.Where(p => p.Handles(target)).SelectMany(p => p.ActionsFor(target)).ToList();

	public bool HasActions(GameObject target)
	{
		foreach (var provider in providers)
			if (provider.Handles(target))
				return true;
		return false;
	}
}
