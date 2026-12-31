using UnityEngine;

namespace Buildings
{
	internal sealed class GroundColors
	{
		public static readonly GroundColors Sand = new(new(255, 238, 190, 255), new(206, 172, 116, 255),
			new(244, 220, 160, 255), new(236, 208, 144, 255), new(228, 198, 132, 255));
		public static readonly GroundColors Lawn = new(new(150, 208, 108, 255), new(98, 168, 84, 255),
			new(112, 184, 92, 255), new(104, 176, 88, 255), new(98, 168, 84, 255));

		readonly Color32[] grains;

		GroundColors(Color32 rim, Color32 waterEdge, params Color32[] grains)
		{
			Rim = rim;
			WaterEdge = waterEdge;
			this.grains = grains;
		}

		public Color32 Rim { get; }
		public Color32 WaterEdge { get; }

		public Color32 Grain(int number) => grains[number % grains.Length];
	}
}
