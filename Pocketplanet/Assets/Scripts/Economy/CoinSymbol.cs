using Buildings;
using UnityEngine;

/// <summary>A coin that rises from a building that earned a point, and fades.</summary>
internal sealed class CoinSymbol : MonoBehaviour
{
    const float Seconds = 2f;
    const float SolidShare = .5f;
    const float Size = .12f;
    const float Rise = .25f;
    const float Rim = .8f;
    const float Outline = .9f;
    const float Sharpness = 64f;
    const int OrdersInFront = 20;

    static readonly Color Edge = new(.12f, .12f, .15f);
    static readonly Color Dark = new(.86f, .5f, .22f);
    static Sprite coin;

    SpriteRenderer picture;
    Vector3 start;
    float age;

    static Sprite Coin => coin != null ? coin : coin = UiShapes.Create(Paint);

    internal static void Show(Building building)
    {
        var facade = building.Facade;
        if (facade == null)
            return;
        new GameObject("Coin").AddComponent<CoinSymbol>().Begin(building.transform, facade);
    }

    static Color Paint(Vector2 point)
    {
        float distance = point.magnitude;
        var color = distance > Outline ? Edge : distance > Rim || IsBolt(point) ? Dark : HudFrame.Gold;
        color.a = Mathf.Clamp01((1f - distance) * Sharpness);
        return color;
    }

    // Two slanted halves that overlap in the middle, like the bolt on the point counter.
    static bool IsBolt(Vector2 point)
    {
        bool upper = point.y > -.06f && point.y < .58f && Mathf.Abs(point.x + .1f - .45f * point.y) < .16f;
        bool lower = point.y < .06f && point.y > -.58f && Mathf.Abs(point.x - .1f - .45f * point.y) < .16f;
        return upper || lower;
    }

    void Begin(Transform building, SpriteRenderer facade)
    {
        picture = gameObject.AddComponent<SpriteRenderer>();
        picture.sprite = Coin;
        picture.sortingLayerID = facade.sortingLayerID;
        picture.sortingOrder = facade.sortingOrder + OrdersInFront;
        var roof = facade.sprite.bounds;
        start = facade.transform.TransformPoint(new Vector3(roof.center.x, roof.max.y));
        transform.SetPositionAndRotation(start, building.rotation);
        transform.localScale = Vector3.one * Size;
    }

    void Update()
    {
        age += Time.deltaTime;
        if (age >= Seconds)
        {
            Destroy(gameObject);
            return;
        }
        float progress = age / Seconds;
        transform.position = start + transform.up * (Rise * progress);
        picture.color = new Color(1f, 1f, 1f, Mathf.InverseLerp(1f, SolidShare, progress));
    }
}
