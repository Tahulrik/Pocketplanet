using System.Collections.Generic;
using Citizens;
using UnityEngine;

public class CitizenActionProvider : IContextActionProvider
{
	public bool Handles(GameObject target) => target.GetComponent<CitizenBehaviour>() != null;

	public IEnumerable<ContextAction> ActionsFor(GameObject target)
	{
		var citizen = target.GetComponent<CitizenBehaviour>();
		if (!Buried.TryFind(target, out _))
			yield return new ContextAction("Follow", _ => GameHandler.Instance.CameraController.Follow(citizen.transform), icon: ActionIcons.Follow);
		if (CharacterEditor.Editable(citizen) is { } person)
			yield return new ContextAction("Edit", _ => CharacterEditor.Open(person), closesMenu: false, icon: ActionIcons.Edit);
		if (JobActions.ResidentBehind(citizen) is { } resident)
			yield return JobActions.For(resident);
		yield return new ContextAction("Info", menu => menu.ShowInfo(Describe(citizen)), closesMenu: false, icon: ActionIcons.Info);
	}

	static string Describe(CitizenBehaviour citizen)
	{
		var role = RoleName(citizen);
		if (citizen.stats == null)
			return role;
		if (citizen is Citizen_Civilian civilian)
		{
			var needs = civilian.Needs;
			return $"{citizen.stats.CurrentStatus} · {citizen.stats.MoneyAmount:0} money · {citizen.CurrentState}\n" +
				$"{(needs.Hungry ? "Hungry" : "Fed")} · {(civilian.Car is { } car ? $"Car {car.Whereabouts}" : "No car")}\n" +
				$"Happiness {citizen.mood.Happiness}/100{(citizen.HomeBuilding == null ? " · No home" : "")}{Citizens.Jobs.StaffReport.Of(civilian)}" +
				(citizen.CurrentAction is SeekShelter { Inside: true } stay ? $"\nSheltered · Happiness −{stay.Stress}" : "") +
				(citizen.mood.IsBackFromSpace ? "\nBack from space" : "");
		}
		return $"{role}\n{citizen.stats.CurrentStatus} · {citizen.stats.MoneyAmount:0} money\n{citizen.CurrentState}";
	}

	// Class names look like "Citizen_Criminal_Robber"; the last part is the role.
	static string RoleName(CitizenBehaviour citizen)
	{
		var typeName = citizen.GetType().Name;
		return typeName.Substring(typeName.LastIndexOf('_') + 1);
	}
}
