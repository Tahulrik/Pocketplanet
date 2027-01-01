using UnityEngine;

namespace Buildings
{
	/// <summary>What a station says about a garage or a helipad before the player buys it.</summary>
	internal readonly struct ModuleOffer
	{
		public ModuleOffer(string name, string benefit, string picture)
		{
			Name = name;
			Benefit = benefit;
			Picture = Resources.Load<Sprite>(StationModules.Folder + picture);
		}

		public string Name { get; }
		public string Benefit { get; }
		public Sprite Picture { get; }
	}
}
