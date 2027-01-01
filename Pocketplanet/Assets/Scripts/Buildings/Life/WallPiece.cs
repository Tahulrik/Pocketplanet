using UnityEngine;

namespace Buildings
{
    // A block cut from a wall's own picture. It falls, bounces once and settles into the ground.
    internal sealed class WallPiece : MonoBehaviour
    {
        const float Block = 10f;
        const float Gravity = 5f;
        const float Bounce = .3f;
        const float SettleSeconds = .5f;

        Sprite picture;
        Vector2 velocity;
        float spin;
        float half;
        float settling;
        bool bounced;

        public static void Break(SpriteRenderer wall, Transform ground, Vector2 at, float side)
        {
            var source = wall.sprite;
            int columns = Random.Range(5, 11), rows = Random.Range(4, 8);
            var size = new Vector2(Mathf.Min(columns * Block, source.rect.width), Mathf.Min(rows * Block, source.rect.height));
            var corner = source.rect.position + new Vector2(
                Mathf.Floor(Random.Range(0f, source.rect.width - size.x) / Block) * Block,
                Mathf.Floor(Random.Range(0f, source.rect.height - size.y) / Block) * Block);

            var piece = new GameObject("Wall piece") { layer = wall.gameObject.layer }.AddComponent<WallPiece>();
            piece.transform.SetParent(ground, false);
            piece.transform.localPosition = at;
            piece.transform.localScale = wall.transform.localScale;
            piece.picture = Sprite.Create(source.texture, new Rect(corner, size), Vector2.one * .5f, source.pixelsPerUnit);
            piece.half = piece.picture.bounds.extents.y;
            piece.velocity = new Vector2(side * Random.Range(.25f, .8f), Random.Range(.1f, .7f));
            piece.spin = -side * Random.Range(90f, 320f);
            piece.Paint(wall);
        }

        void Paint(SpriteRenderer wall)
        {
            var skin = gameObject.AddComponent<SpriteRenderer>();
            skin.sprite = picture;
            skin.sharedMaterial = wall.sharedMaterial;
            skin.color = wall.color;
            skin.sortingLayerID = wall.sortingLayerID;
            skin.sortingOrder = wall.sortingOrder + 2;
        }

        void Update()
        {
            if (settling > 0f)
            {
                Settle();
                return;
            }
            velocity += Vector2.down * (Gravity * Time.deltaTime);
            transform.localPosition += (Vector3)(velocity * Time.deltaTime);
            transform.Rotate(0f, 0f, spin * Time.deltaTime);
            if (transform.localPosition.y > half || velocity.y > 0f)
                return;
            if (bounced)
                settling = SettleSeconds;
            bounced = true;
            velocity = new Vector2(velocity.x * .5f, -velocity.y * Bounce);
            spin *= .4f;
        }

        void Settle()
        {
            settling -= Time.deltaTime;
            transform.localPosition += Vector3.down * (2.5f * half / SettleSeconds * Time.deltaTime);
            if (settling <= 0f)
                Destroy(gameObject);
        }

        void OnDestroy() => Destroy(picture);
    }
}
