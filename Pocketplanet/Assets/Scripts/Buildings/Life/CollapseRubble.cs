using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    // Pieces of a collapsing wall and the dust they raise along its foot.
    internal sealed class CollapseRubble : MonoBehaviour
    {
        const int PiecesPerFloor = 3;
        const int PuffsPerFloor = 7;
        const float PuffSeconds = .8f;
        const int DustOrder = 6;

        static readonly Color Shade = new(.72f, .6f, .52f);
        static readonly Color Light = new(.93f, .84f, .72f);

        readonly List<Puff> puffs = new();
        SpriteRenderer wall;
        EffectMesh dust;
        float halfWidth;

        struct Puff
        {
            public Vector2 From;
            public Vector2 Drift;
            public float Size;
            public float Age;
        }

        public static CollapseRubble Create(Transform ground, SpriteRenderer wall)
        {
            var rubble = ground.gameObject.AddComponent<CollapseRubble>();
            rubble.wall = wall;
            rubble.halfWidth = wall.sprite.bounds.extents.x * Mathf.Abs(wall.transform.localScale.x);
            rubble.dust = EffectMesh.Create(ground, "Collapse dust", DustOrder);
            return rubble;
        }

        public void Throw(float wallHeight)
        {
            for (int i = 0; i < PiecesPerFloor; i++)
            {
                float side = i % 2 == 0 ? 1f : -1f;
                WallPiece.Break(wall, transform, new Vector2(side * halfWidth * Random.Range(.55f, .95f), wallHeight * Random.Range(.35f, .95f)), side);
            }
            for (int i = 0; i < PuffsPerFloor; i++)
            {
                float across = Mathf.Lerp(-1f, 1f, (i + Random.value) / PuffsPerFloor);
                puffs.Add(new Puff
                {
                    From = new Vector2(across * halfWidth * 1.05f, Random.Range(0f, .08f) * halfWidth),
                    Drift = new Vector2(across * Random.Range(.2f, .7f), Random.Range(.05f, .3f)) * halfWidth,
                    Size = Random.Range(.25f, .5f) * halfWidth
                });
            }
        }

        void LateUpdate()
        {
            for (int i = puffs.Count - 1; i >= 0; i--)
            {
                var puff = puffs[i];
                puff.Age += Time.deltaTime / PuffSeconds;
                puffs[i] = puff;
                if (puff.Age >= 1f)
                    puffs.RemoveAt(i);
                else
                    Draw(puff);
            }
            dust.Present();
        }

        void Draw(Puff puff)
        {
            float spread = 1f - (1f - puff.Age) * (1f - puff.Age);
            float size = puff.Size * (.6f + .8f * spread) * (1f - .7f * puff.Age * puff.Age);
            float alpha = .85f * (1f - puff.Age * puff.Age);
            var at = puff.From + puff.Drift * spread;
            dust.Block(at, size, size * .7f, WithAlpha(Shade, alpha));
            dust.Block(at + new Vector2(0f, size * .22f), size * .7f, size * .4f, WithAlpha(Light, alpha));
        }

        static Color WithAlpha(Color color, float alpha) => new(color.r, color.g, color.b, alpha);
    }
}
