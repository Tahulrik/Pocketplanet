using UnityEngine;

namespace Buildings
{
    // Rocks the giant model on a shop roof and makes it bounce now and then. An abandoned shop's model stands still.
    [RequireComponent(typeof(SpriteRenderer))]
    internal sealed class SignWobble : MonoBehaviour
    {
        const float Tilt = 2f;
        const float RocksPerSecond = 0.35f;
        const float BouncePeriod = 6f;
        const float BounceSeconds = 1.1f;
        const float BouncesPerSecond = 3f;
        const float Squash = 0.09f;

        SpriteRenderer sign;
        Material lit;
        float phase;

        void Awake()
        {
            sign = GetComponent<SpriteRenderer>();
            lit = sign.sharedMaterial;
            phase = Random.value * BouncePeriod;
        }

        void LateUpdate()
        {
            // Abandoning a shop replaces the material of its whole facade.
            bool open = sign.sharedMaterial == lit;
            float time = Time.time + phase;
            float tilt = open ? Tilt * Mathf.Sin(time * RocksPerSecond * 2f * Mathf.PI) : 0f;
            float bounce = open ? Bounce(Mathf.Repeat(time, BouncePeriod)) : 0f;
            transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
            transform.localScale = new Vector3(1f + bounce, 1f - bounce, 1f);
        }

        static float Bounce(float time)
        {
            if (time >= BounceSeconds)
                return 0f;
            float fade = 1f - time / BounceSeconds;
            return Squash * fade * fade * Mathf.Sin(time * BouncesPerSecond * 2f * Mathf.PI);
        }
    }
}
