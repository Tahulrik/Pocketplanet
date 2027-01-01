namespace Citizens.Actions
{
	/// <summary>The errand of whoever mans a tank or a jet. It stands still on board, so all that is left is reporting back.</summary>
	internal sealed class MachineDuty : PublicServantAction
	{
		readonly Building_PublicService_MilitaryBase home;

		public MachineDuty(CitizenBehaviour self, Building_PublicService_MilitaryBase home)
		{
			Self = self;
			animator = self.anim;
			this.home = home;
			ExitBuilding(home);
		}

		public override void ExecuteAction()
		{
			base.ExecuteAction();
			if (actionPaused)
				return;
			EnterBuilding(home);
			home.Welcome(Self);
			StopAction();
		}
	}
}
