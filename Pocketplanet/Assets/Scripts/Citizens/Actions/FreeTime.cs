namespace Citizens.Actions
{
	/// <summary>Something to do until there is anything better. Whoever needs them may interrupt it.</summary>
	public abstract class FreeTime : CitizenAction
	{
		protected const float LeisurelyDegrees = 3f;

		protected void Face(WalkDirection facing)
		{
			direction = facing;
			Turn(Self, facing);
		}
	}
}
