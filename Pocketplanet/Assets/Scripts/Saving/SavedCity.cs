using System;
using System.Collections.Generic;
using UnityEngine;

namespace Saving
{
	/// <summary>Everything one part of the game remembers: values of its own and one record for each of its things.</summary>
	[Serializable]
	public sealed class SavedSection
	{
		[SerializeField] string name;
		[SerializeField] SavedValues values = new();
		[SerializeField] List<SavedValues> records = new();

		public string Name => name;
		public SavedValues Values => values;
		public IReadOnlyList<SavedValues> Records => records;

		SavedSection() { }
		public SavedSection(string name) => this.name = name;

		public SavedValues AddRecord()
		{
			var record = new SavedValues();
			records.Add(record);
			return record;
		}
	}

	/// <summary>The whole save.</summary>
	[Serializable]
	public sealed class SavedCity
	{
		public const int CurrentVersion = 1;

		[SerializeField] int version = CurrentVersion;
		[SerializeField] List<SavedSection> sections = new();

		public int Version => version;

		public SavedSection AddSection(string name)
		{
			var section = new SavedSection(name);
			sections.Add(section);
			return section;
		}

		public SavedSection Find(string name) => sections.Find(section => section.Name == name);

		public string Write() => JsonUtility.ToJson(this);

		/// <summary>Null when the text is no save.</summary>
		public static SavedCity Read(string text)
		{
			try
			{
				var city = JsonUtility.FromJson<SavedCity>(text);
				return city is { version: > 0, sections: { Count: > 0 } } ? city : null;
			}
			catch (ArgumentException)
			{
				return null;
			}
		}
	}
}
