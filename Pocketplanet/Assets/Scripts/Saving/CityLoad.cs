using System;
using UnityEngine;

namespace Saving
{
	/// <summary>One go at loading a city. Whatever fails is skipped, so the rest of the city still comes back.</summary>
	internal sealed class CityLoad
	{
		public SavedLinks Links { get; } = new();
		public PlotReservations Plots { get; } = new();
		public bool Failed { get; private set; }

		public void Each(SavedSection section, Action<SavedValues> load)
		{
			foreach (var record in section.Records)
				Attempt(() => load(record));
		}

		public void Attempt(Action load)
		{
			try
			{
				load();
			}
			catch (Exception problem)
			{
				Failed = true;
				Debug.LogException(problem);
			}
		}

		public void Report(string problem)
		{
			Failed = true;
			Debug.LogError("Loading the city: " + problem);
		}
	}
}
