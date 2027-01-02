using UnityEngine;

namespace Buildings
{
    // A door leaf that swings inwards around its hinge: it gets narrower, and its free edge recedes.
    internal readonly struct LeafShape
    {
        const float WidestAngle = 78f * Mathf.Deg2Rad;
        const float Recession = .1f;

        readonly Rect leaf;
        readonly float hinge;
        readonly float width;
        readonly float depth;

        public LeafShape(Rect leaf, bool hingedRight, float openness)
        {
            this.leaf = leaf;
            hinge = hingedRight ? leaf.xMax : leaf.xMin;
            float angle = openness * WidestAngle;
            width = Mathf.Cos(angle);
            depth = Mathf.Sin(angle) * Recession;
        }

        public Vector2 Place(Vector2 painted)
        {
            float fromHinge = painted.x - hinge;
            float receding = depth * Mathf.Abs(fromHinge) / leaf.width;
            return new Vector2(hinge + fromHinge * width, Mathf.Lerp(painted.y, leaf.center.y, receding));
        }
    }
}
