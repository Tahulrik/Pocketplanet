using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    // Makes a shop sign flash: painted bulbs blink in turn, signs without bulbs get a passing glint.
    // Follows the sign when the shop changes trade or mounts a new board, and goes dark when the shop is abandoned.
    internal sealed class SignLights : MonoBehaviour
    {
        const string Board = "Shop sign";
        const float BlinksPerSecond = 0.8f;
        const float GlintSeconds = 0.5f;
        const float GlintPeriod = 2.6f;
        const float GlintSize = 0.07f;
        const float GlintWidth = 0.012f;

        static readonly Color Panel = new Color32(53, 71, 105, 255);
        static readonly Color Glow = new(1f, 0.86f, 0.45f, 0.35f);
        static readonly Color Shine = new(1f, 1f, 0.92f, 0.95f);

        SpriteRenderer facade;
        RowDepthStyle row;
        Material lit;
        SpriteRenderer board;
        Sprite shown;
        SignArt art;
        Lamp left;
        Lamp right;
        float phase;

        public static void Mount(SpriteRenderer facade, RowDepthStyle row)
        {
            var node = new GameObject("Sign lights");
            node.layer = facade.gameObject.layer;
            node.transform.SetParent(facade.transform, false);
            var lights = node.AddComponent<SignLights>();
            lights.facade = facade;
            lights.row = row;
            lights.lit = facade.sharedMaterial;
            lights.phase = Random.value * 10f;
            lights.left = new Lamp(node.transform, facade);
            lights.right = new Lamp(node.transform, facade);
        }

        void LateUpdate()
        {
            Follow(CurrentSign());
            // An abandoned shop has the material of its whole facade replaced.
            if (art == null || facade.sharedMaterial != lit)
            {
                left.Hide();
                right.Hide();
                return;
            }
            var tint = row == null ? Color.white : RowDepth.Tint(row.Row);
            var time = Time.time + phase;
            if (art.HasBulbs)
            {
                bool leftOn = Mathf.Repeat(time * BlinksPerSecond, 1f) < 0.5f;
                left.Blink(leftOn, tint);
                right.Blink(!leftOn, tint);
                return;
            }
            left.Glint(GlintAt(time), tint);
            right.Glint(GlintAt(time + GlintPeriod / 2f), tint);
        }

        static float GlintAt(float time)
        {
            float progress = Mathf.Repeat(time, GlintPeriod) / GlintSeconds;
            return progress < 1f ? Mathf.Sin(progress * Mathf.PI) : 0f;
        }

        SpriteRenderer CurrentSign()
        {
            if (board == null)
            {
                var mounted = facade.transform.Find(Board);
                board = mounted != null ? mounted.GetComponent<SpriteRenderer>() : null;
            }
            return board != null && board.gameObject.activeSelf ? board : facade;
        }

        void Follow(SpriteRenderer sign)
        {
            if (sign.sprite == shown)
                return;
            shown = sign.sprite;
            art = SignArt.For(shown);
            if (art == null)
                return;
            var bounds = shown.bounds;
            Vector2 scale = sign == facade ? Vector3.one : sign.transform.localScale;
            Vector2 origin = (Vector2)(sign == facade ? Vector3.zero : sign.transform.localPosition) + bounds.min * scale;
            var size = bounds.size * scale;
            left.Place(origin + art.Left * size, art.Bulb * size);
            right.Place(origin + art.Right * size, art.Bulb * size);
        }

        sealed class Lamp
        {
            readonly SpriteRenderer across;
            readonly SpriteRenderer upright;
            Vector2 bulb;

            public Lamp(Transform parent, SpriteRenderer facade)
            {
                across = Bar(parent, facade);
                upright = Bar(parent, facade);
            }

            static SpriteRenderer Bar(Transform parent, SpriteRenderer facade)
            {
                var bar = new GameObject("Light").AddComponent<SpriteRenderer>();
                bar.gameObject.layer = facade.gameObject.layer;
                bar.transform.SetParent(parent, false);
                bar.sprite = SolidSprite.White;
                bar.sharedMaterial = facade.sharedMaterial;
                bar.sortingOrder = facade.sortingOrder + 2;
                bar.color = Color.clear;
                return bar;
            }

            public void Place(Vector2 center, Vector2 size)
            {
                bulb = size;
                across.transform.localPosition = upright.transform.localPosition = center;
            }

            public void Hide() => across.color = upright.color = Color.clear;

            // Lit, the painted bulb shows through a soft halo. Unlit, it is covered in the colour of the panel.
            public void Blink(bool on, Color tint)
            {
                across.transform.localScale = on ? bulb * 2.4f : bulb * 1.1f;
                across.color = (on ? Glow : Panel) * tint;
                upright.color = Color.clear;
            }

            public void Glint(float strength, Color tint)
            {
                float reach = GlintSize * strength;
                across.transform.localScale = new Vector3(reach, GlintWidth, 1f);
                upright.transform.localScale = new Vector3(GlintWidth, reach, 1f);
                across.color = upright.color = strength > 0f ? Shine * tint : Color.clear;
            }
        }
    }
}
