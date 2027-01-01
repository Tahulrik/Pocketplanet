using System.Collections.Generic;
using UnityEngine;

namespace Buildings
{
    // The chimneys painted on the power plant and the factory. They smoke while it works.
    internal sealed class SmokeStacks : RooftopPiece
    {
        // Mouths as fractions of the artwork, with the size and pace of each plume.
        static readonly Dictionary<string, (Vector2 mouth, float scale, float pace)[]> StacksByArtwork = new()
        {
            ["PowerPlant"] = new[]
            {
                (new Vector2(0.22f, 0.99f), 2.2f, 2.2f),
                (new Vector2(0.555f, 0.865f), 1.8f, 1.8f),
                (new Vector2(0.825f, 0.705f), 1f, 1.2f)
            },
            ["PowerPlant2"] = new[]
            {
                (new Vector2(0.22f, 0.992f), 2.2f, 2.2f),
                (new Vector2(0.555f, 0.887f), 1.8f, 1.8f),
                (new Vector2(0.825f, 0.754f), 1f, 1.2f)
            },
            ["PowerPlant3"] = new[]
            {
                (new Vector2(0.22f, 0.993f), 2.2f, 2.2f),
                (new Vector2(0.555f, 0.903f), 1.8f, 1.8f),
                (new Vector2(0.85f, 0.94f), 1.8f, 2f)
            },
            ["Factory"] = new[]
            {
                (new Vector2(0.77f, 0.985f), 1.9f, 1.8f),
                (new Vector2(0.9f, 0.845f), 1.4f, 1.5f)
            },
            ["FactoryLarge"] = new[]
            {
                (new Vector2(0.77f, 0.987f), 1.9f, 1.8f),
                (new Vector2(0.9f, 0.864f), 1.4f, 1.5f)
            },
            ["FactorySmall"] = new[] { (new Vector2(0.84f, 0.94f), 1.4f, 1.5f) }
        };

        Smoke[] plumes;

        public static bool AreOn(Sprite artwork) => artwork != null && StacksByArtwork.ContainsKey(artwork.name);

        protected override void Assemble(SpriteRenderer facade)
        {
            var size = Vector3.Scale(facade.sprite.bounds.size, facade.transform.localScale);
            var stacks = StacksByArtwork[facade.sprite.name];
            plumes = new Smoke[stacks.Length];
            for (int i = 0; i < stacks.Length; i++)
            {
                var (mouth, scale, pace) = stacks[i];
                var offset = new Vector2(size.x * mouth.x, size.y * (mouth.y - 1f));
                plumes[i] = new Smoke(transform, offset, facade, OrderBehind(facade), scale, pace);
            }
        }

        protected override void Animate()
        {
            foreach (var plume in plumes)
                plume.Update(Owner is Factory factory ? factory.Running : Owner.IsOperational, Tint);
        }
    }
}
