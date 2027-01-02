using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

internal sealed class DeclinedSound : MonoBehaviour, IPointerClickHandler
{
    Button button;

    internal static void Attach(Button target) => target.gameObject.AddComponent<DeclinedSound>().button = target;

    public void OnPointerClick(PointerEventData data)
    {
        if (button && !button.interactable && data.button == PointerEventData.InputButton.Left)
            CityAudio.Current?.Feedback(CityCue.Reject);
    }
}
