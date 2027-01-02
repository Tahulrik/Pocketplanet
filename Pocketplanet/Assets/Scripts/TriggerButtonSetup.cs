using UnityEngine;
using UnityEngine.UI;

public class TriggerButtonSetup : MonoBehaviour
{
	static event System.Action<TriggerButtonSetup> Activated;
	static readonly int Trigger = Animator.StringToHash("Trigger");

	public GameObject Panel;
	Animator panelAnimator;

	void Awake()
	{
		panelAnimator = Panel.GetComponent<Animator>();
		panelAnimator.speed = 4f;
		GetComponent<Button>().onClick.AddListener(Toggle);
	}

	void OnEnable() => Activated += CloseOther;

	void OnDisable() => Activated -= CloseOther;

	void CloseOther(TriggerButtonSetup sender)
	{
		if (sender != this)
			panelAnimator.SetBool(Trigger, false);
	}

	void Toggle()
	{
		bool open = !panelAnimator.GetBool(Trigger);
		panelAnimator.SetBool(Trigger, open);
		if (open)
			Activated?.Invoke(this);
	}
}
