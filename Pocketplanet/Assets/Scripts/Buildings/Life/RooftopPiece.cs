using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    // Something small built from plain blocks on a roof, shaded with the layer its building stands in.
    // It is drawn behind the facade and reaches below the roofline, because some artwork has empty rows at the top.
    internal abstract class RooftopPiece : MonoBehaviour
    {
        const int BehindFacade = -20;

        readonly List<(SpriteRenderer block, Color color)> blocks = new();
        SpriteRenderer wall;
        RowDepthStyle row;

        protected Building Owner { get; private set; }
        protected Color Tint { get; private set; } = Color.white;

        public void Build(Building owner, SpriteRenderer facade, RowDepthStyle style)
        {
            Owner = owner;
            wall = facade;
            row = style;
            Assemble(facade);
        }

        protected abstract void Assemble(SpriteRenderer facade);
        protected abstract void Animate();

        protected static int OrderBehind(SpriteRenderer facade) => facade.sortingOrder + BehindFacade - 1;

        protected SpriteRenderer Block(string label, Vector2 center, Vector2 size, Color color)
        {
            var block = new GameObject(label).AddComponent<SpriteRenderer>();
            block.gameObject.layer = gameObject.layer;
            block.transform.SetParent(transform, false);
            block.transform.localPosition = center;
            block.transform.localScale = new Vector3(size.x, size.y, 1f);
            block.sprite = SolidSprite.White;
            block.sortingOrder = wall.sortingOrder + BehindFacade + blocks.Count;
            block.color = color * Tint;
            blocks.Add((block, color));
            return block;
        }

        void LateUpdate()
        {
            var tint = row == null ? Color.white : RowDepth.Tint(row.Row);
            if (tint != Tint)
            {
                Tint = tint;
                foreach (var (block, color) in blocks)
                    block.color = color * tint;
            }
            Animate();
        }
    }
}
