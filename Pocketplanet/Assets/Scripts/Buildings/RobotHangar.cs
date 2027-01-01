using Citizens;
using Military;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>A giant robot sleeps in it until a monster shows up. It turns up by itself, and can only be built in god mode.</summary>
	public sealed partial class RobotHangar : Building, ILandmark, IComesByItself
	{
		const string WithoutRobot = "GiantRobot/RobotHangarEmpty";

		Sprite occupied;
		bool isEmpty;
		GiantRobot robot;

		internal RobotCondition Robot { get; } = new();
		internal bool IsRobotOut => robot != null;
		public override bool IsOperational => Ready;
		protected override bool CanBurn => false;
		internal override bool CanLeaveNow => !IsRobotOut;
		internal override Sprite LookAt(PlacementResult plot) => occupied != null ? occupied : Facade.sprite;

		protected override void Start()
		{
			base.Start();
			occupied = Facade.sprite;
		}

		protected override void Update()
		{
			base.Update();
			if (IsRobotOut || !Ready)
				return;
			if (isEmpty)
				ShowRobot(true);
			Robot.Mend(Time.deltaTime);
			if (Robot.IsReady && Lookout.NearestFree(Reach.ArcOf(this)) is { } monster)
				Send(monster);
		}

		void Send(BlockZillaBehaviour monster)
		{
			robot = GiantRobot.Wake(new RobotBay(this, Welcome), Robot, monster);
			ShowRobot(false);
		}

		void Welcome()
		{
			robot = null;
			ShowRobot(true);
		}

		void ShowRobot(bool isHome)
		{
			isEmpty = !isHome;
			Facade.sprite = isHome ? occupied : Resources.Load<Sprite>(WithoutRobot);
		}

		internal string DescribeRobot() => IsRobotOut ? $"Robot: {robot.Describe()}"
			: $"Robot: {(Robot.IsReady ? "Asleep until Blockzilla comes" : "Being repaired")}\nHealth {Robot.Health:0} / {RobotRules.Health:0}";
	}
}
