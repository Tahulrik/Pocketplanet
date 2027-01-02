using Buildings;
using Citizens;
using UnityEngine;

/// <summary>A station that gets calls. All of its kind hear one; only the quickest with someone free answers.</summary>
public abstract class CallStation : EmergencyStation
{
	Vehicle outbound;

	protected abstract bool IsAnswered(GameObject target);
	protected abstract void Dispatch(GameObject target);

	protected void Answer(GameObject target)
	{
		if (target == null || !HasFreeCrew || !HasRoomFor(target.transform))
			return;
		var route = CrewRoute.Find(this, Fleet, target.transform);
		if (!route.Exists || IsAnswered(target) || QuickestStation(target) != this)
			return;
		outbound = route.Vehicle;
		Dispatch(target);
		outbound = null;
	}

	CallStation QuickestStation(GameObject target)
	{
		CallStation quickest = null;
		float seconds = float.PositiveInfinity;
		foreach (var one in All)
		{
			if (one.GetType() != GetType() || one is not CallStation { HasFreeCrew: true } station || !station.HasRoomFor(target.transform))
				continue;
			float needed = CrewRoute.Find(station, station.Fleet, target.transform).Seconds;
			if (needed >= seconds)
				continue;
			quickest = station;
			seconds = needed;
		}
		return quickest;
	}

	protected override GameObject TakeCrewMember()
	{
		var member = base.TakeCrewMember();
		if (outbound != null)
			outbound.GiveTo(member.GetComponent<CitizenBehaviour>());
		return member;
	}
}
