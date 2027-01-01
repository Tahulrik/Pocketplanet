using System.Collections.Generic;

namespace Buildings
{
	internal interface IEffectRule
	{
		/// <summary>Adds what the candidate would do to each building of a city it isn't part of yet.</summary>
		void OnOthers(Candidate candidate, IReadOnlyList<Building> city, List<BuildingEffect> found);

		/// <summary>Adds what that city would do to the candidate. These effects have no target.</summary>
		void OnItself(Candidate candidate, IReadOnlyList<Building> city, List<BuildingEffect> found);
	}
}
