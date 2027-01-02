using System;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Military
{
	/// <summary>The place in a hangar where the robot stands, drawn as the hangar is drawn in its row.</summary>
	internal sealed class RobotBay
	{
		const float FloorHeight = .1f;
		const float BayOffset = .21f;

		readonly Building hangar;
		readonly Action returned;

		internal RobotBay(Building hangar, Action returned)
		{
			this.hangar = hangar;
			this.returned = returned;
		}

		internal void Receive() => returned();

		internal bool Exists => hangar != null && hangar.Plot != null;
		internal PlanetCoord Place => Reach.Frame.ToCoord(hangar.transform.position + (hangar.transform.right * BayOffset + hangar.transform.up * FloorHeight) * Scale);
		internal float Scale => Exists ? RowDepth.Scale(Row) : 1f;
		internal Color Tint => Exists ? RowDepth.Tint(Row) : Color.white;
		internal int Order => RowDepth.SortingOrder(Row, RowDepthKind.Scaffold);

		SurfaceRow Row => hangar.Plot.Value.Row;
	}
}
