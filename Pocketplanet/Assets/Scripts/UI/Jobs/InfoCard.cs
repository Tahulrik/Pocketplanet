using System.Linq;
using UnityEngine;

/// <summary>What is known about somebody, in words.</summary>
internal sealed class InfoCard : IJobCard
{
	const float LettersPerLine = 38f;
	readonly GameObject person;
	readonly string words;

	public InfoCard(GameObject person, string words)
	{
		this.person = person;
		this.words = words;
	}

	public bool Exists => person != null;
	public int Version => 0;

	public void Draw(JobSheet sheet)
	{
		sheet.Title(CharacterNames.Of(person));
		sheet.Text(words, words.Split('\n').Sum(line => Mathf.Max(1, Mathf.CeilToInt(line.Length / LettersPerLine))));
	}
}
