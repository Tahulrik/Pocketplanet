using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>The ninja appears next to a criminal in a cloud of dust and sends them away.</summary>
	internal sealed class CriminalTakedown : CitizenAction
	{
		const float Seconds = 1.5f;
		const float Beside = .12f;
		const float Dust = .12f;

		readonly Citizen_Guest ninja;
		readonly CitizenBehaviour criminal;
		bool arrived;

		internal CriminalTakedown(Citizen_Guest ninja, CitizenBehaviour criminal)
		{
			Self = this.ninja = ninja;
			this.criminal = criminal;
			animator = ninja.anim;
			CurrentActionTarget = criminal.gameObject;
			ninja.CurrentState = ActionState.FightCrime;
		}

		/// <summary>Somebody who is at it right now, or null.</summary>
		internal static CitizenBehaviour FindCriminal() => WorldObjects.People.Find(IsAtIt);

		static bool IsAtIt(CitizenBehaviour person) => person is Citizen_Criminal { committedCrime: true, Protected: false } && !person.Travel.Riding
			&& person.stats.CurrentStatus is Status.Alive or Status.Injured;

		public override void ExecuteAction()
		{
			base.ExecuteAction();
			if (criminal == null || !IsAtIt(criminal))
			{
				StopAction();
				return;
			}
			ninja.Hold(criminal);
			if (!arrived)
				Teleport();
			timer += Time.deltaTime;
			if (timer < Seconds)
				return;
			GroundImpact.Play(criminal.transform, Dust);
			Object.Destroy(criminal.gameObject);
			StopAction();
		}

		void Teleport()
		{
			arrived = true;
			GroundImpact.Play(ninja.transform, Dust);
			var place = criminal.transform;
			ninja.transform.SetPositionAndRotation(place.position + place.right * Beside, place.rotation);
			FindDirectionToTarget(place.position - ninja.transform.position);
			WaitOutside();
			GroundImpact.Play(ninja.transform, Dust);
		}
	}
}
