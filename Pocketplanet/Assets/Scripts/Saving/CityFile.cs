using System.IO;
using System.Text;
using UnityEngine;

namespace Saving
{
	/// <summary>The one save file. A write that is cut off leaves the previous city readable.</summary>
	public sealed class CityFile
	{
		readonly string path;

		string Unfinished => path + ".new";
		string Backup => path + ".old";
		string Failed => path + ".failed";

		public CityFile(string path) => this.path = path;

		public static CityFile Default => new(Path.Combine(Application.persistentDataPath, "city.json"));

		public SavedCity Read() => ReadFrom(path) ?? ReadFrom(Backup);

		public void Write(SavedCity city)
		{
			var bytes = Encoding.UTF8.GetBytes(city.Write());
			using (var stream = new FileStream(Unfinished, FileMode.Create, FileAccess.Write))
			{
				stream.Write(bytes, 0, bytes.Length);
				stream.Flush(true);
			}
			if (File.Exists(path))
				File.Replace(Unfinished, path, Backup);
			else
				File.Move(Unfinished, path);
		}

		/// <summary>Keeps a copy of a city that could not be loaded completely, before the next save replaces it.</summary>
		public void KeepFailed()
		{
			if (File.Exists(path))
				File.Copy(path, Failed, true);
		}

		public void Delete()
		{
			foreach (string file in new[] { path, Unfinished, Backup })
				File.Delete(file);
		}

		static SavedCity ReadFrom(string file) => File.Exists(file) ? SavedCity.Read(File.ReadAllText(file)) : null;
	}
}
