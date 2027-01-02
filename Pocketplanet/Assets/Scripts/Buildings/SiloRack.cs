using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>The panel under a launcher's doors that shows a small missile for each one left, and a dark shape for each one fired.</summary>
	internal sealed class SiloRack
	{
		const int Width = 30;
		const int Height = 9;
		const int Step = 4;
		static readonly Vector2 OnHatch = new(0f, .045f);

		static readonly string[] Missile = { ".r.", "rrR", "wwW", "wwW", "wwW", "r.R" };
		static readonly Color Board = new Color32(37, 47, 79, 255);
		static readonly Color Alarm = new Color32(214, 66, 62, 255);
		static readonly Color Fired = new Color32(18, 24, 44, 255);
		static readonly Dictionary<char, Color> Paint = new()
		{
			['r'] = new Color32(235, 87, 80, 255), ['R'] = new Color32(168, 51, 69, 255),
			['w'] = new Color32(255, 245, 222, 255), ['W'] = new Color32(178, 190, 212, 255)
		};
		static readonly Dictionary<(int held, int places), Sprite> pictures = new();

		readonly MissileStock stock;
		readonly SpriteRenderer panel;
		readonly int launcher;

		SiloRack(MissileStock stock, SpriteRenderer panel, int launcher)
		{
			this.stock = stock;
			this.panel = panel;
			this.launcher = launcher;
		}

		public static void Mount(Building_PublicService_MissileSilo silo, SpriteRenderer hatch, int launcher)
		{
			var panel = new GameObject("Missile rack").AddComponent<SpriteRenderer>();
			panel.gameObject.layer = hatch.gameObject.layer;
			panel.transform.SetParent(hatch.transform, false);
			panel.transform.localPosition = OnHatch;
			panel.sortingLayerID = hatch.sortingLayerID;
			panel.sortingOrder = hatch.sortingOrder + 1;
			silo.GetComponent<RowDepthStyle>().SetBaseColor(panel, Color.white);
			silo.Missiles.Changed += new SiloRack(silo.Missiles, panel, launcher).Refresh;
		}

		void Refresh()
		{
			var share = stock.At(launcher);
			if (!pictures.TryGetValue(share, out var picture) || picture == null)
				pictures[share] = picture = HudFrame.Draw(Width, Height, (x, y) => Pixel(x, y, share.held, share.places));
			panel.sprite = picture;
		}

		static Color Pixel(int x, int y, int held, int places)
		{
			bool rim = x == 0 || y == 0 || x == Width - 1 || y == Height - 1;
			if (rim)
				return held == 0 ? Alarm : Board;
			int along = x - (Width - places * Step + 1) / 2;
			int index = along / Step;
			int row = Missile.Length - 1 - (y - 1);
			if (along < 0 || index >= places || along % Step >= Missile[0].Length || row < 0 || row >= Missile.Length)
				return Board;
			char shade = Missile[row][along % Step];
			return shade == '.' ? Board : index < held ? Paint[shade] : Fired;
		}
	}
}
