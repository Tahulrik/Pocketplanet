using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Saving
{
	/// <summary>Writes cities one at a time, away from the main thread unless the game is about to close.</summary>
	internal sealed class CityWriter
	{
		readonly CityFile file;
		Task writing = Task.CompletedTask;

		public CityWriter(CityFile file) => this.file = file;

		public bool IsBusy => !writing.IsCompleted;

		public void Begin(SavedCity city) => writing = Task.Run(() => Write(city));

		public void WriteNow(SavedCity city)
		{
			writing.Wait();
			Write(city);
		}

		void Write(SavedCity city)
		{
			try
			{
				file.Write(city);
			}
			catch (Exception problem)
			{
				Debug.LogException(problem);
			}
		}
	}
}
