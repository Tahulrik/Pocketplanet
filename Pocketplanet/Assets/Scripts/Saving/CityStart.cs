using System;
using PocketPlanet.Planet;
using UnityEngine;

namespace Saving
{
	// Choose the landscape before PlanetHost generates it, while leaving city restoration after district setup.
	[DefaultExecutionOrder(-1000)]
	internal sealed class CityStart : MonoBehaviour
	{
		internal CityFile File { get; private set; }
		internal SavedCity City { get; private set; }

		void Awake()
		{
			File = SaveLocation.File;
			try
			{
				City = File?.Read();
				if (File != null && City == null)
					File.KeepFailed();
			}
			catch (Exception problem)
			{
				// Don't replace a city we couldn't read.
				Debug.LogException(problem);
				File = null;
				return;
			}
			var host = FindAnyObjectByType<PlanetHost>();
			if (host != null)
				host.ClimateSeed = Seed(City);
		}

		internal static int? Seed(SavedCity city)
		{
			if (city != null)
				return city.Find("Landscape")?.Values.Whole("climate");
#if UNITY_EDITOR
			if (TestLevels.TestLevel.IsChosen || Application.isBatchMode && SaveLocation.Trial == null)
				return null;
#endif
			return Guid.NewGuid().GetHashCode();
		}
	}
}
