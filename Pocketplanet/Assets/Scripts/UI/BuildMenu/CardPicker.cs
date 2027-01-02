using Lean.Touch;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tells the three things a finger can do on a card apart: hold it for its tooltip, drag it out into the world,
/// or scroll the drawer sideways. After holding, a drag in any direction takes the card out.
/// </summary>
public sealed class CardPicker : MonoBehaviour
{
	const float HoldSeconds = .3f;
	const float DragDistance = 20f;

	ScrollRect tray;
	HudTooltip tooltip;
	DragObjectToWorld card;
	LeanFinger finger;
	bool held;
	bool refused;

	internal void Watch(ScrollRect scroller)
	{
		tray = scroller;
		tooltip = new HudTooltip(null);
	}

	void OnEnable()
	{
		LeanTouch.OnFingerDown += Press;
		LeanTouch.OnFingerSet += Follow;
		LeanTouch.OnFingerUp += Lift;
	}

	void OnDisable()
	{
		LeanTouch.OnFingerDown -= Press;
		LeanTouch.OnFingerSet -= Follow;
		LeanTouch.OnFingerUp -= Lift;
		LetGo();
	}

	void OnDestroy() => tooltip?.Destroy();

	void Press(LeanFinger pressed)
	{
		if (finger != null || tray == null)
			return;
		var hits = LeanTouch.RaycastGui(pressed.ScreenPosition);
		if (hits.Count == 0 || !hits[0].gameObject.TryGetComponent(out card) || !card.transform.IsChildOf(transform))
			return;
		finger = pressed;
		refused = false;
	}

	void Follow(LeanFinger moved)
	{
		if (moved != finger || finger == null)
			return;
		if (card == null)
		{
			LetGo();
			return;
		}
		if (TakesOut())
			TakeOut();
		else if (!held && finger.Age >= HoldSeconds && !HasMoved)
			Hold();
	}

	bool HasMoved => finger.SwipeScreenDelta.magnitude * LeanTouch.ScalingFactor > DragDistance;

	bool TakesOut()
	{
		if (!HasMoved)
			return false;
		var moved = finger.SwipeScreenDelta;
		return held || moved.y > Mathf.Abs(moved.x) || moved.y > 0f && !IsOverTray;
	}

	bool IsOverTray => RectTransformUtility.RectangleContainsScreenPoint((RectTransform)tray.transform, finger.ScreenPosition);

	void Hold()
	{
		held = true;
		tray.enabled = false;
		var info = card.Info;
		tooltip.Show(info.Name, Describe(card), card.TopOnScreen);
	}

	static string Describe(DragObjectToWorld card)
	{
		if (card.AlreadyHere)
			return "Already in the city";
		if (card.NeedsHero)
			return HeroIdentity.Count == 2 ? "Both heroes already live here" : "No eligible resident yet";
		if (GodMode.ProtectCity && card.IsFire)
			return "Turn off Protect city to start a fire";
		if (card.Info.IsReserved)
			return card.Info.Detail + "\n" + (card.Available > 0 ? $"{card.Available} to build for free" : card.CanPlace ? "Free" : "None left to build");
		string price = card.CanPlace ? $"Costs {PointSign.Amount(card.Price)}" : $"Costs {PointSign.Amount(card.Price)}, you have {PointSign.Amount(GameHandler.Instance.gamePoints)}";
		return card.Info.Detail.Length == 0 ? price : card.Info.Detail + "\n" + price;
	}

	void TakeOut()
	{
		if (!card.CanPlace || card.NeedsHero)
		{
			if (!refused)
				CityAudio.Current?.Feedback(CityCue.Reject);
			refused = true;
			if (!held)
				Hold();
			return;
		}
		var taken = card;
		var holder = finger;
		LetGo();
		taken.BeginPlacement(holder);
	}

	void Lift(LeanFinger lifted)
	{
		if (lifted == finger)
			LetGo();
	}

	void LetGo()
	{
		if (held && tray != null)
			tray.enabled = true;
		held = false;
		card = null;
		finger = null;
		tooltip?.Hide();
	}
}
