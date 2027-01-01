using UnityEngine;

namespace Buildings
{
	/// <summary>Supplies the whole city with nobody at work, and bothers no neighbours.</summary>
	public sealed class CleanPlant : Building, ILandmark, IComesByItself
	{
		[SerializeField] UtilityKind service;
		[SerializeField] string title;

		public UtilityKind Service => service;
		internal string Title => title;
		public override bool IsOperational => Ready;
		protected override bool CanBurn => false;

		protected override void Start()
		{
			base.Start();
			Utilities.Register(this);
		}

		void OnDestroy()
		{
			if (Utilities != null)
				Utilities.Unregister(this);
		}
	}
}
