using UnityEngine;

namespace Citizens.Actions
{
	internal sealed class TreeSight : Attraction
	{
		readonly Transform tree;

		internal TreeSight(Transform tree) => this.tree = tree;

		internal override bool IsThere => tree != null;
		internal override float Arc => Reach.ArcOf(tree);
		internal override bool IsHigh => true;
	}
}
