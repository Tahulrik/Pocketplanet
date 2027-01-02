using System.Collections.Generic;
using Buildings;

/// <summary>What one tip says, and the symbols beside it.</summary>
internal sealed class Tip
{
	internal string Title { get; }
	internal string Text { get; }
	/// <summary>The sign of each building it is about, and whether the city has it.</summary>
	internal IReadOnlyList<(string sign, NeedLevel level)> Signs { get; }

	internal Tip(string title, string text, params (string sign, NeedLevel level)[] signs)
	{
		Title = title;
		Text = text;
		Signs = signs;
	}
}
