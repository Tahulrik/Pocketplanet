using Buildings;
using UnityEngine;

/// <summary>A coin that rises from a building that earned a point, and fades.</summary>
internal sealed class CoinSymbol : MonoBehaviour
{
    const float Seconds = 2f;
    const float SolidShare = .5f;
    const float Size = .12f;
    const float Rise = .25f;
    const int OrdersInFront = 20;

    SpriteRenderer picture;
    Vector3 start;
    float age;

    internal static void Show(Building building)
    {
        var facade = building.Facade;
        if (facade == null)
            return;
        new GameObject("Coin").AddComponent<CoinSymbol>().Begin(building.transform, facade);
    }

    void Begin(Transform building, SpriteRenderer facade)
    {
        picture = gameObject.AddComponent<SpriteRenderer>();
        picture.sprite = PointLabel.Coin;
        picture.sortingLayerID = facade.sortingLayerID;
        picture.sortingOrder = facade.sortingOrder + OrdersInFront;
        var roof = facade.sprite.bounds;
        start = facade.transform.TransformPoint(new Vector3(roof.center.x, roof.max.y));
        transform.SetPositionAndRotation(start, building.rotation);
        transform.localScale = Vector3.one * (Size / picture.sprite.bounds.size.x);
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
