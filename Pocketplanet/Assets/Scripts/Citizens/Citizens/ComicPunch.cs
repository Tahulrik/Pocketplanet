using UnityEngine;

/// <summary>A comic book word that bursts out where a punch lands.</summary>
internal sealed class ComicPunch : MonoBehaviour
{
    const int Order = BlockmanDepth.InFront - 2;
    const float PopSeconds = .09f;
    const float SettleSeconds = .17f;
    const float FadeStart = .42f;
    const float Seconds = .6f;
    const float Scale = 1.4f;
    const float Overshoot = 1.3f;
    const float Rise = .12f;
    const float Tilt = 14f;
    const float Distance = .27f;

    static Sprite[] words;
    static int last = -1;

    SpriteRenderer picture;
    Vector3 start;
    Vector3 up;
    float age;

    public static void Show(Vector3 place, Vector3 up)
    {
        words ??= Resources.LoadAll<Sprite>("ComicWords");
        last = Next();
        var punch = new GameObject("Comic punch").AddComponent<ComicPunch>();
        punch.picture = punch.gameObject.AddComponent<SpriteRenderer>();
        punch.picture.sprite = words[last];
        punch.picture.sortingOrder = Order;
        punch.start = place + (Vector3)(Random.insideUnitCircle.normalized * Distance);
        punch.up = up;
        punch.transform.rotation = Quaternion.LookRotation(Vector3.forward, up) * Quaternion.Euler(0f, 0f, Random.Range(-Tilt, Tilt));
        punch.Place();
    }

    static int Next() => last < 0 ? Random.Range(0, words.Length) : (last + Random.Range(1, words.Length)) % words.Length;

    void Update()
    {
        age += Time.deltaTime;
        if (age >= Seconds)
            Destroy(gameObject);
        else
            Place();
    }

    void Place()
    {
        float fading = Mathf.InverseLerp(FadeStart, Seconds, age);
        transform.position = start + up * (Rise * age / Seconds);
        transform.localScale = Vector3.one * (Scale * Size());
        picture.color = new Color(1f, 1f, 1f, 1f - fading);
    }

    float Size() => age < PopSeconds
        ? Mathf.Lerp(.35f, Overshoot, age / PopSeconds)
        : Mathf.Lerp(Overshoot, 1f, Mathf.InverseLerp(PopSeconds, SettleSeconds, age));
}
