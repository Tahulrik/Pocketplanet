using UnityEngine;

namespace Buildings
{
    // The three chimneys painted on the power plant. They never stop: the city always needs power.
    internal sealed class SmokeStacks : RooftopPiece
    {
        public const string Artwork = "PowerPlant";

        // Mouths as fractions of the artwork, with the size and pace of each plume.
        static readonly (Vector2 mouth, float scale, float pace)[] Stacks =
        {
            (new Vector2(0.22f, 0.99f), 2.2f, 2.2f),
            (new Vector2(0.555f, 0.865f), 1.8f, 1.8f),
            (new Vector2(0.825f, 0.705f), 1f, 1.2f)
        };

        readonly Smoke[] plumes = new Smoke[Stacks.Length];

        protected override void Assemble(SpriteRenderer facade)
        {
            var size = Vector3.Scale(facade.sprite.bounds.size, facade.transform.localScale);
            for (int i = 0; i < Stacks.Length; i++)
            {
                var (mouth, scale, pace) = Stacks[i];
                var offset = new Vector2(size.x * mouth.x, size.y * (mouth.y - 1f));
                plumes[i] = new Smoke(transform, offset, facade, OrderBehind(facade), scale, pace);
            }
        }

        protected override void Animate()
        {
            foreach (var plume in plumes)
                plume.Update(true, Tint);
        }
    }
}
