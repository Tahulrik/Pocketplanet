using System.Collections.Generic;
using UnityEngine;

namespace Saving
{
	/// <summary>Numbers for buildings and sites, so that something else in the save can refer to them.</summary>
	internal sealed class SavedLinks
	{
		const string Key = "id";
		readonly Dictionary<Component, int> numbers = new();
		readonly Dictionary<int, Component> things = new();

		public void Name(Component thing, SavedValues record)
		{
			numbers[thing] = numbers.Count;
			record.Set(Key, numbers[thing]);
		}

		public void Remember(Component thing, SavedValues record) => things[record.Whole(Key, -1)] = thing;

		/// <summary>What was placed for this record. Null when it could not be placed.</summary>
		public T Of<T>(SavedValues record) where T : Component => Find<T>(record, Key);

		public void Refer(SavedValues record, string name, Component thing)
		{
			if (thing != null && numbers.TryGetValue(thing, out int number))
				record.Set(name, number);
		}

		public T Find<T>(SavedValues record, string name) where T : Component =>
			things.TryGetValue(record.Whole(name, -1), out var thing) ? thing as T : null;
	}
}
