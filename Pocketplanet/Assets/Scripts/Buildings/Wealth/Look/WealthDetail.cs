using UnityEngine;

namespace Buildings
{
	/// <summary>One coloured rectangle on a facade, in blocks from its lower left corner.</summary>
	internal readonly struct WealthDetail
	{
		public readonly RectInt Area;
		public readonly Color32 Color;
		readonly WealthLevel level;
		readonly float turn;

		/// <summary>Details of one level appear one by one. The turn, from 0 to 1, says when this one does.</summary>
		public WealthDetail(RectInt area, Color32 color, WealthLevel level, float turn)
		{
			Area = area;
			Color = color;
			this.level = level;
			this.turn = turn;
		}

		public bool IsShownAt(float wealth)
		{
			float beyond = level < WealthLevel.Modest ? (int)level + 1 - wealth : wealth - (int)level + 1;
			return beyond > turn * .9f;
		}
	}
}
