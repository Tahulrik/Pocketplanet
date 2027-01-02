using Buildings;
using UnityEngine;

namespace Citizens
{
	/// <summary>Somebody who comes to take what belongs to others. Nobody keeps the loot, it is lost to the city.</summary>
	public abstract class Citizen_Criminal : CitizenBehaviour
	{
		internal static event System.Action<Citizen_Criminal> Arrived;

		readonly HeldVictim victim = new();

		internal abstract void PlanCrime();

		/// <summary>Makes somebody stand still for this frame.</summary>
		internal void Hold(CitizenBehaviour person) => victim.Hold(person);

		protected override void Start()
		{
			base.Start();
			if (CurrentAction == null)
				PlanCrime();
			Arrived?.Invoke(this);
		}

		protected override void Update()
		{
			if (HomeBuilding == null || HomeBuilding.IsAbandoned)
			{
				Destroy(gameObject);
				return;
			}
			base.Update();
			victim.ReleaseUnlessRenewed();
		}

		// What they are doing notices by itself that its building is gone.
		protected override void TargetDestroyed(GameObject building) { }

		protected override void OnDestroy()
		{
			victim.Release();
			var target = Errand?.CurrentActionTarget;
			if (inBuilding && target != null && target.TryGetComponent<Building>(out var place))
				place.PeopleInside.Remove(gameObject);
			base.OnDestroy();
		}
	}
}
