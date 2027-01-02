using System.Collections.Generic;
using Lean.Touch;
using UnityEngine;

/// <summary>Stops the game the first time something happens, and tells what the player can do about it.</summary>
internal sealed class FirstTips : MonoBehaviour
{
	const float SecondsBetweenTips = 2f;

	readonly List<TipMoment> waiting = new();
	TipAnswers answers;
	float nextTip;

	internal TipProgress Progress { get; } = new();
	internal TipAnswers Answers => answers ??= new TipAnswers(Progress);

	// Scripts and tests that start the game themselves don't expect it to stop.
	void Awake() => enabled = Saving.SaveLocation.StartedByHand;

	internal bool IsAwaited(TipKind kind) => enabled && !Progress.HasSeen(kind);

	internal void Notice(TipMoment moment)
	{
		if (IsAwaited(moment.Kind))
			waiting.Add(moment);
	}

	void Update()
	{
		if (waiting.Count == 0 || Saving.CitySaver.IsLoading)
			return;
		waiting.RemoveAll(moment => moment.IsOver || Progress.HasSeen(moment.Kind));
		if (IsPlayerFree && waiting.Find(moment => moment.IsReady) is { } next)
			Show(next);
	}

	bool IsPlayerFree => Time.unscaledTime >= nextTip && Time.timeScale > 0f && LeanTouch.Fingers.Count == 0
		&& !CityInterior.IsOpen && !WorldTapSelector.IsPlacingSomething && CameraRig.Controller is { IsAtRest: true };

	void Show(TipMoment moment)
	{
		var tip = TipTexts.For(moment.Kind, Answers, Answers.IsHandled(moment.Kind, moment.Subject));
		TipDialog.Open(tip, moment.Subject.gameObject, moment.Kind == TipKind.Layers, () =>
		{
			Progress.MarkSeen(moment.Kind);
			nextTip = Time.unscaledTime + SecondsBetweenTips;
		});
	}
}
