using Citizens;
using UnityEngine;

/// <summary>Where the player taps somebody: in the city or inside a building. The same actions work in both.</summary>
internal interface IPersonScreen
{
	/// <summary>Lets the player pick a building in the city for something, and comes back here afterwards.</summary>
	void Pick(IPlaceChoice choice);
	void Follow(Transform person);
}

internal sealed class CityPersonScreen : IPersonScreen
{
	public void Pick(IPlaceChoice choice) => PlacePicker.Open(choice);
	public void Follow(Transform person) => GameHandler.Instance.CameraController.Follow(person);
}
