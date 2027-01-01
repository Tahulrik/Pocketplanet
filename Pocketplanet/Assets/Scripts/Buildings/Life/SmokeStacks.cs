using System.Collections.Generic;
using UnityEngine;

namespace Buildings
{
    // The chimneys painted on the power plant and the factory. They smoke while it works. Cooling towers only steam.
    internal sealed class SmokeStacks : RooftopPiece
    {
        static readonly Color Soot = new(.62f, .62f, .67f);
        static readonly HashSet<string> BurnsCoal = new() { "PowerPlant", "PowerPlant2" };

        // Mouths as fractions of the artwork, with the size and pace of each plume.
        static readonly Dictionary<string, (Vector2 mouth, float scale, float pace)[]> StacksByArtwork = new()
        {
            ["PowerPlant"] = new[]
            {
                (new Vector2(0.183f, 0.99f), 2f, 2.2f)
            },
            ["PowerPlant2"] = new[]
            {
                (new Vector2(0.15f, 0.99f), 2.2f, 2.2f),
                (new Vector2(0.4f, 0.88f), 2f, 2f),
                (new Vector2(0.875f, 0.83f), 1f, 1.2f)
            },
            ["PowerPlant3"] = new[]
            {
                (new Vector2(0.28f, 0.98f), 3.4f, 1.6f),
                (new Vector2(0.45f, 0.98f), 3.4f, 1.6f),
                (new Vector2(0.75f, 0.83f), 3.2f, 1.8f)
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
        Color smoke;

        public static bool AreOn(Sprite artwork) => artwork != null && StacksByArtwork.ContainsKey(artwork.name);

        protected override void Assemble(SpriteRenderer facade)
        {
            var size = Vector3.Scale(facade.sprite.bounds.size, facade.transform.localScale);
            var stacks = StacksByArtwork[facade.sprite.name];
            plumes = new Smoke[stacks.Length];
            smoke = BurnsCoal.Contains(facade.sprite.name) ? Soot : Color.white;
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
                plume.Update(Owner is Factory factory ? factory.Running : Owner.IsOperational, smoke * Tint);
        }
    }
}
