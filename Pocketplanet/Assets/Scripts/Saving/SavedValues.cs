using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Saving
{
	/// <summary>Named values of one thing in the save. A name that isn't there gives the default, so older saves keep loading.</summary>
	[Serializable]
	public sealed class SavedValues
	{
		const char Separator = ' ';

		[Serializable]
		struct Entry
		{
			public string name;
			public string value;
		}

		[UnityEngine.SerializeField] List<Entry> entries = new();

		public bool Has(string name) => Find(name) != null;

		public void Set(string name, string value)
		{
			if (value == null)
				return;
			var entry = new Entry { name = name, value = value };
			for (int i = 0; i < entries.Count; i++)
				if (entries[i].name == name)
				{
					entries[i] = entry;
					return;
				}
			entries.Add(entry);
		}

		public void Set(string name, bool value)
		{
			if (value)
				Set(name, "1");
		}

		public void Set(string name, int value) => Set(name, value.ToString(CultureInfo.InvariantCulture));
		public void Set(string name, float value) => Set(name, Write(value));
		public void Set(string name, IEnumerable<float> values) => Set(name, string.Join(Separator, values.Select(Write)));
		public void Set(string name, IEnumerable<int> values) => Set(name, values.Select(value => (float)value));

		public string Text(string name, string otherwise = null) => Find(name) ?? otherwise;
		public bool Flag(string name) => Find(name) == "1";

		public int Whole(string name, int otherwise = 0) =>
			int.TryParse(Find(name), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : otherwise;

		public float Number(string name, float otherwise = 0f) => Read(Find(name)) ?? otherwise;

		public float[] Numbers(string name)
		{
			var text = Find(name);
			return string.IsNullOrEmpty(text) ? Array.Empty<float>() : text.Split(Separator).Select(part => Read(part) ?? 0f).ToArray();
		}

		public int[] Wholes(string name) => Numbers(name).Select(value => (int)value).ToArray();

		public T Choice<T>(string name, T otherwise) where T : struct, Enum =>
			Enum.TryParse(Find(name), out T value) && Enum.IsDefined(typeof(T), value) ? value : otherwise;

		string Find(string name)
		{
			foreach (var entry in entries)
				if (entry.name == name)
					return entry.value;
			return null;
		}

		static string Write(float value) => value.ToString("R", CultureInfo.InvariantCulture);

		static float? Read(string text) =>
			float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value) && !float.IsNaN(value) && !float.IsInfinity(value)
				? value : null;
	}
}
