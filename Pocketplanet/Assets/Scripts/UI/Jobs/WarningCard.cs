using System;
using Buildings;

/// <summary>Asks before the city loses its power or water.</summary>
internal sealed class WarningCard : IJobCard
{
	readonly UtilityKind service;
	readonly Action cancel;
	readonly Action agree;

	public WarningCard(UtilityKind service, Action cancel, Action agree)
	{
		this.service = service;
		this.cancel = cancel;
		this.agree = agree;
	}

	public bool Exists => true;
	public int Version => 0;

	public void Draw(JobSheet sheet)
	{
		string name = service.ToString().ToLowerInvariant();
		sheet.Title($"No more {name}?");
		sheet.Text($"Nobody would be left to run the {name} plant, and the city would soon have no {name}.", 3);
		sheet.Buttons(("Cancel", true, () => cancel()), ("Do it anyway", false, () => agree()));
	}
}
