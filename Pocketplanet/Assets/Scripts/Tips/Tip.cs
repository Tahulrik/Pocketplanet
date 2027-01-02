using System.Collections.Generic;

/// <summary>What one tip says, and the symbols beside it.</summary>
internal sealed class Tip
{
	internal string Title { get; }
	internal string Text { get; }
	/// <summary>The sign of each building it is about.</summary>
	internal IReadOnlyList<string> Signs { get; }

	internal Tip(string title, string text, params string[] signs)
	{
		Title = title;
		Text = text;
		Signs = signs;
	}
}
