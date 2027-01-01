using Citizens.Actions;
using UnityEngine;

namespace Citizens
{
	/// <summary>Somebody a criminal makes stand still. The hold has to be renewed every frame, so nobody stays stuck when the criminal
	/// is stunned, caught or gone.</summary>
	internal sealed class HeldVictim
	{
		CitizenAction stopped;
		int renewed;

		public void Hold(CitizenBehaviour person)
		{
			renewed = Time.frameCount;
			var task = person.CurrentAction;
			if (task == stopped && task is not { actionPaused: false })
				return;
			Release();
			if (task is null or StunAction)
				return;
			task.PauseAction(true);
			stopped = task;
		}

		public void ReleaseUnlessRenewed()
		{
			if (renewed != Time.frameCount)
				Release();
		}

		public void Release()
		{
			if (stopped is { } task && task.Self != null)
				task.PauseAction(false);
			stopped = null;
		}
	}
}
