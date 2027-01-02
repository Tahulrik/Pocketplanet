using Citizens.Actions;

namespace Citizens
{
	public class Citizen_PublicServant_PoliceOfficer : Citizen_PublicServant {

		public float TimeToCatch = 5f;
		public float GunDamage = 10f;

		protected override void OnDestroy()
		{
			if (gameObject.scene.isLoaded)
				(Errand as CatchCriminal)?.LetGo();
			base.OnDestroy();
		}
	}
}
