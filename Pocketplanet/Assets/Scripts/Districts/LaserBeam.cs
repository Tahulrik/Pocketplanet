using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>A flash of light from a laser to what it burns, which narrows until it is gone.</summary>
internal sealed class LaserBeam
{
    const int Order = 159;
    const float Seconds = .4f;
    const float Width = .22f;
    static readonly Color Glow = new(.92f, .34f, .31f, .75f);
    static readonly Color Heart = new(1f, .96f, .85f);
    static Sprite block;

    readonly Transform root;
    readonly Transform glow;
    readonly Transform heart;
    readonly float length;
    float left = Seconds;

    internal LaserBeam(Vector2 from, Vector2 to)
    {
        root = new GameObject("Laser beam").transform;
        root.SetPositionAndRotation(from, Quaternion.FromToRotation(Vector3.right, to - from));
        length = (to - from).magnitude;
        glow = Ray("Glow", Glow, Order);
        heart = Ray("Heart", Heart, Order + 1);
        Shape();
    }

    Transform Ray(string name, Color color, int order)
    {
        if (block == null)
            block = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0, .5f), 4);
        var picture = new GameObject(name).AddComponent<SpriteRenderer>();
        picture.transform.SetParent(root, false);
        picture.sprite = block;
        picture.color = color;
        picture.sortingOrder = order;
        return picture.transform;
    }

    void Shape()
    {
        float width = Width * left / Seconds;
        glow.localScale = new Vector3(length, width, 1);
        heart.localScale = new Vector3(length, width * .4f, 1);
    }

    /// <summary>False once it is gone.</summary>
    internal bool Fade(float seconds)
    {
        left -= seconds;
        if (left > 0)
        {
            Shape();
            return true;
        }
        Remove();
        return false;
    }

    internal void Remove()
    {
        if (root != null)
            Object.Destroy(root.gameObject);
    }
}
