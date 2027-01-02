using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

public partial class Building_Normal_Service
{
	float attendedUntil;

	/// <summary>Whether it is there for the people in its range. Everybody may use the others.</summary>
	internal virtual bool IsShop => false;
	internal int Kinds => IsShop ? ShopAppeal.KindsOf(Products) : 0;

	/// <summary>Whether it makes people happy. They can only buy something while it is Trading.</summary>
	internal bool IsInService => DoesBusiness && HasStock && (IsStaffed || Time.time < attendedUntil);

	internal bool Serves(float arc) => ServesFrom(Reach.ArcOf(this), arc);

	/// <summary>Whether it would serve somebody from another place.</summary>
	internal bool ServesFrom(float ownArc, float arc) => IsShop && Reach.Land.Walk(ownArc, arc) <= Range;

	protected ArcRange GroundServedFrom(float arc) => Reach.Land.Within(arc, Range);

	float Range => PlotRules.For(this).ShopRange;

	void NoteStaff()
	{
		if (IsStaffed)
			StayInService();
	}

	void StayInService() => attendedUntil = Time.time + ShopAppeal.UnattendedSeconds;
}
