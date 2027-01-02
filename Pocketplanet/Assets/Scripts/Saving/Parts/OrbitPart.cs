namespace Saving
{
	/// <summary>Satellites and the space stations. What a rocket is still bringing up has arrived after loading.</summary>
	internal sealed class OrbitPart : ISavedPart
	{
		public string Name => "Orbit";
		public void Save(SavedSection to, SavedLinks links) => PlanetDistricts.Current?.Orbit.Save(to.Values);
		public void Place(SavedSection from, CityLoad load) { }
		public void Restore(SavedSection from, CityLoad load) =>
			load.Attempt(() => PlanetDistricts.Current?.Orbit.Load(from.Values));
	}
}
