using System;
using System.Collections.Generic;
using System.Linq;

namespace Citizens
{
	internal enum BuffKind { Shops, Chats, Home, Outings, Guests, Satellites, SpaceStation, Fireworks, Earlier }

	/// <summary>The good things somebody still feels. A source gives its buff once, and enjoying it again adds nothing.</summary>
	internal sealed class Buffs
	{
		readonly Dictionary<(BuffKind kind, string source), int> strengths = new();

		internal int Total { get; private set; }

		internal bool HasBeenToSpace => strengths.ContainsKey((BuffKind.SpaceStation, ""));
		internal int Of(BuffKind kind) => strengths.Where(buff => buff.Key.kind == kind).Sum(buff => buff.Value);
		internal IEnumerable<(BuffKind kind, string source, int strength)> All =>
			strengths.Select(buff => (buff.Key.kind, buff.Key.source, buff.Value));

		/// <summary>Returns the part that this source did not add, because it was felt already.</summary>
		internal int Enjoy(BuffKind kind, string source, int strength)
		{
			strengths.TryGetValue((kind, source), out int felt);
			int gained = Math.Max(0, strength - felt);
			if (gained > 0)
			{
				Set(kind, source, strength);
				if (WasInOldSaves(kind))
					Replace(gained);
			}
			return strength - gained;
		}

		static bool WasInOldSaves(BuffKind kind) => kind is BuffKind.Chats or BuffKind.Home or BuffKind.Outings or BuffKind.Guests;

		// What an older save brought along came from the same things, so it must not count twice.
		void Replace(int gained)
		{
			int earlier = Of(BuffKind.Earlier);
			if (earlier > 0)
				Set(BuffKind.Earlier, "", earlier - gained);
		}

		internal void Set(BuffKind kind, string source, int strength)
		{
			if (strength > 0)
				strengths[(kind, source)] = strength;
			else
				strengths.Remove((kind, source));
			Total = strengths.Values.Sum();
		}

		internal void Clear()
		{
			strengths.Clear();
			Total = 0;
		}
	}
}
