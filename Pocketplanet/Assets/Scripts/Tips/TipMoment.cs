using System;
using UnityEngine;

/// <summary>Something that happens right now and that the player may not know yet.</summary>
internal sealed class TipMoment
{
	readonly Func<bool> goesOn;
	readonly Func<bool> canBeSeen;
	readonly float earliest;

	internal TipKind Kind { get; }
	internal Component Subject { get; }

	/// <summary>It is worth a tip for as long as it goes on. The delay lets it unfold before the game stops.</summary>
	internal TipMoment(TipKind kind, Component subject, Func<bool> goesOn = null, Func<bool> canBeSeen = null, float delay = 0f)
	{
		Kind = kind;
		Subject = subject;
		this.goesOn = goesOn;
		this.canBeSeen = canBeSeen;
		earliest = Time.time + delay;
	}

	internal bool IsOver => Subject == null || goesOn != null && !goesOn();
	internal bool IsReady => Time.time >= earliest && (canBeSeen == null || canBeSeen());
}
