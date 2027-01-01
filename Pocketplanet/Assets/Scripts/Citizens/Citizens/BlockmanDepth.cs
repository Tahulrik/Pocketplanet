using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Lets Blockman circle his opponent: after every strike he swaps between passing in front and passing behind.</summary>
internal sealed class BlockmanDepth : MonoBehaviour
{
    internal const int InFront = 5000;
    internal const int Behind = 0;
    SortingGroup group;
    Transform body;
    SpriteRenderer opponent;
    bool swapping;

    /// <summary>What he leaves behind in the air belongs just below him.</summary>
    public bool IsBehind => group.sortingOrder == Behind;

    public void Follow(Transform figure, Transform animatedBody)
    {
        body = animatedBody;
        group = figure.gameObject.AddComponent<SortingGroup>();
        group.sortingOrder = InFront;
    }

    public void Begin(Transform target) => opponent = target.GetComponentInChildren<SpriteRenderer>();

    public void Strike() => swapping = true;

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
