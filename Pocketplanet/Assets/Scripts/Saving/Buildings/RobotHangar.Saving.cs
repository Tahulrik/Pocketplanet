using Military;
using Saving;

namespace Buildings
{
	public sealed partial class RobotHangar
	{
		private protected override void SaveUpgrades(SavedValues to) => to.Set("robot", Robot.Health);
		private protected override void LoadUpgrades(SavedValues from) => Robot.Restore(from.Number("robot", RobotRules.Health));
	}
}
