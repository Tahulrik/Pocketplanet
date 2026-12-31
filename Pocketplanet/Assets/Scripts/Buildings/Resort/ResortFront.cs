using UnityEngine;

namespace Buildings
{
	internal static class ResortFront
	{
		public static void Show(Resort resort, Sprite picture)
		{
			resort.ResetFacadeEffects();
			resort.Facade.sprite = picture;
			var box = resort.GetComponentInChildren<BoxCollider2D>();
			box.size = picture.bounds.size;
			box.offset = picture.bounds.center;
		}
	}
}
