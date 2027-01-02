using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>The bubble around the station while it has a shield. It glows softly and flashes when it stops a meteor.</summary>
internal sealed class StationShield
{
    const int Order = 158;
    const float Glow = .45f;
    const float GlowSwing = .12f;
    const float GlowSpeed = 1.6f;
    const float FadeSpeed = 1.5f;
    const float FlashGrowth = .08f;

    SpriteRenderer bubble;
    float strength;
    float flash;

    internal void Flash() => flash = 1;

    internal void Move(Transform station, bool raised, float delta)
    {
        strength = Mathf.MoveTowards(strength, raised ? 1 : 0, delta * FadeSpeed);
        flash = Mathf.MoveTowards(flash, 0, delta * FadeSpeed);
        if (strength == 0 && flash == 0)
        {
            Remove();
            return;
        }
        if (bubble == null)
            bubble = Create();
        float glow = strength * (Glow + GlowSwing * Mathf.Sin(Time.time * GlowSpeed));
        bubble.color = new Color(1, 1, 1, Mathf.Lerp(glow, 1, flash));
        bubble.transform.SetPositionAndRotation(station.position, station.rotation);
        bubble.transform.localScale = Vector3.one * (1 + FlashGrowth * flash);
    }

    // Not a part of the station itself, so a tap on the empty space inside does not select the station.
    static SpriteRenderer Create()
    {
        var picture = new GameObject("Station shield").AddComponent<SpriteRenderer>();
        picture.sprite = Resources.Load<Sprite>("StationParts/ShieldBubble");
        picture.sortingOrder = Order;
        return picture;
    }

    internal void Remove()
    {
        if (bubble != null)
            Object.Destroy(bubble.gameObject);
        bubble = null;
        strength = flash = 0;
    }
}
