using System;
using System.Collections.Generic;
using System.Linq;

namespace Buildings
{
	/// <summary>Every type a shop has been, in order. It can go back to each of them.</summary>
	internal sealed class ShopPast
	{
		const char Separator = '|';
		readonly List<ShopType> types = new();

		public IReadOnlyCollection<ShopType> Types => types;
		public ShopType Best => types.OrderBy(type => type.Level).LastOrDefault() ?? ShopType.General;

		public bool Contains(ShopType type) => types.Contains(type);

		public void Add(ShopType type)
		{
			if (type != null && !types.Contains(type))
				types.Add(type);
		}

		/// <summary>Takes away the highest type above the first level, or returns null when there is none.</summary>
		public ShopType LoseBest(ShopType current)
		{
			int level = types.Max(type => type.Level);
			if (level == 1)
				return null;
			var lost = current.Level == level ? current : Best;
			types.Remove(lost);
			return lost;
		}

		public void LoseFrom(int level) => types.RemoveAll(type => type.Level >= level);

		public string Write() => string.Join(Separator, types.Select(type => type.Name));

		public void Read(string names)
		{
			types.Clear();
			foreach (string name in names.Split(Separator, StringSplitOptions.RemoveEmptyEntries))
				Add(ShopType.Named(name));
		}
	}
}
