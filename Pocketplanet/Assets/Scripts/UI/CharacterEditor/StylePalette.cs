using System.Linq;
using UnityEngine;

/// <summary>The colors a player can choose from.</summary>
internal static class StylePalette
{
	public static readonly Color[] Skin = Colours(0xFFECDA, 0xFBE0CA, 0xE3C9B4, 0xEFCE96, 0xF0B465, 0xC68E5C, 0xB39F90, 0x886C51, 0x6B4A33, 0x4A3226);
	public static readonly Color[] Eyes = Colours(0x7EB6EC, 0x3F74C4, 0xA3DC94, 0x4E9A5A, 0x95DDC1, 0xC2AE55, 0xAF9172, 0x6A4630, 0x8C98A4, 0xA97BD6);
	public static readonly Color[] Hair = Colours(0x2A2B32, 0x4A3226, 0x7B6247, 0xA8542C, 0xE5995C, 0xF9FE87, 0xFFF2C0, 0xE8EAEE, 0x9AA0A8, 0xD6453D, 0xF08CC0, 0x8A5FD0, 0x4A79F7);
	public static readonly Color[] Cloth = Colours(0xFFFDE6, 0xB5B5B5, 0x6D7D8D, 0x2A2D3A, 0x4A79F7, 0xBBD6E2, 0x3FA79B, 0x9ED77F, 0xF2C94C, 0xE7CDA2, 0x9A6A44, 0xE58A3C, 0xF64A4A, 0xF08CC0, 0x8A5FD0);

	static Color[] Colours(params int[] values) =>
		values.Select(value => (Color)new Color32((byte)(value >> 16), (byte)(value >> 8), (byte)value, 255)).ToArray();
}
