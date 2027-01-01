using Buildings;
using UnityEngine;

/// <summary>The same pictures that the main screen and the building menus use for these things.</summary>
internal static class EffectIcons
{
	/// <summary>What a building gives is shown by its own icon, such as the one of the fire station.</summary>
	public static Sprite Of(BuildingEffect effect, Sprite giver) => effect.Kind switch
	{
		EffectKind.Wealth => PixelIcon.Coins,
		EffectKind.Happiness => effect.IsGood ? PixelIcon.Happy : PixelIcon.Sad,
		EffectKind.Goods => NeedIcons.Of(NeedKind.Goods),
		EffectKind.Food => BuildingIcons.Food,
		_ => giver
	};
}
