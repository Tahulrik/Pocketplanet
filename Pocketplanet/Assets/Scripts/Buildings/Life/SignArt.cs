using System.Collections.Generic;
using UnityEngine;

namespace Buildings
{
    // Where the lights sit in each shop sign, as fractions of the artwork from its bottom left.
    internal sealed class SignArt
    {
        static readonly Dictionary<string, SignArt> BySprite = new()
        {
            ["Bakery"] = Bulbs(983, 948, 311, 331, 651, 821),
            ["Barber"] = Bulbs(633, 679, 131, 151, 471, 521),
            ["Electric"] = Bulbs(941, 564, 380, 390, 550, 481),
            ["Restaurant"] = Bulbs(777, 400, 293, 303, 463, 331),
            ["Market"] = Bulbs(48, 22, 6, 8, 40, 10),
            ["Dealership"] = Bulbs(48, 22, 6, 8, 40, 10),
            ["Supermarket"] = Glints(new Vector2(0.146f, 0.53f), new Vector2(0.84f, 0.53f)),
            ["Auto mall"] = Glints(new Vector2(0.146f, 0.53f), new Vector2(0.84f, 0.53f)),
            ["Car plaza"] = Glints(new Vector2(0.14f, 0.6f), new Vector2(0.78f, 0.69f)),
            ["Hardware"] = Glints(new Vector2(0.2f, 0.95f), new Vector2(0.69f, 0.9f))
        };

        SignArt(Vector2 left, Vector2 right, Vector2 bulb)
        {
            Left = left;
            Right = right;
            Bulb = bulb;
        }

        public Vector2 Left { get; }
        public Vector2 Right { get; }
        // Size of a painted bulb. Zero when the sign has none and only glints.
        public Vector2 Bulb { get; }
        public bool HasBulbs => Bulb.x > 0f;

        public static SignArt For(Sprite sprite) => sprite == null ? null : BySprite.GetValueOrDefault(sprite.name);

        static SignArt Glints(Vector2 left, Vector2 right) => new(left, right, Vector2.zero);

        static SignArt Bulbs(float width, float height, float left, float leftEnd, float right, float bottom)
        {
            float side = leftEnd - left;
            float y = (bottom + side / 2f) / height;
            return new SignArt(new Vector2((left + side / 2f) / width, y), new Vector2((right + side / 2f) / width, y),
                new Vector2(side / width, side / height));
        }
    }
}
