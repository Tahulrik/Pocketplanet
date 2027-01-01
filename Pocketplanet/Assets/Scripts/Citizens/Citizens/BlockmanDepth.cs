using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Draws Blockman in front of his opponent, or in turn in front and behind for moves that circle it.</summary>
internal sealed class BlockmanDepth : MonoBehaviour
{
    internal const int InFront = 5000;
    internal const int Behind = 0;
    SortingGroup group;
    Transform body;
    SpriteRenderer opponent;
    bool swapping;
    bool circles;

    /// <summary>He only changes sides once he is clear of the opponent.</summary>
    public bool Circles
    {
        set
        {
            circles = value;
            swapping = !circles && IsBehind;
        }
    }

    /// <summary>What he leaves behind in the air belongs just below him.</summary>
    public bool IsBehind => group.sortingOrder == Behind;

    public void Follow(Transform figure, Transform animatedBody)
    {
        body = animatedBody;
        group = figure.gameObject.AddComponent<SortingGroup>();
        group.sortingOrder = InFront;
    }

    public void Begin(Transform target) => opponent = target.GetComponentInChildren<SpriteRenderer>();

    public void Strike() => swapping = circles || IsBehind;

    public void End()
    {
        opponent = null;
        swapping = false;
        group.sortingOrder = InFront;
    }

    void LateUpdate()
    {
        if (!swapping || !opponent || !IsClear())
            return;
        swapping = false;
        group.sortingOrder = IsBehind ? InFront : Behind;
    }

    bool IsClear()
    {
        var place = opponent.transform.InverseTransformPoint(body.position);
        var outline = opponent.localBounds;
        return Mathf.Abs(place.x - outline.center.x) > outline.extents.x;
    }
}
