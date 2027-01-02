using UnityEngine;

namespace Buildings
{
    // Rocks the giant model on a shop roof and makes it bounce now and then. The model of an abandoned shop stands still,
    // and so does one above scaffolding or on a selected shop.
    [RequireComponent(typeof(SpriteRenderer))]
    internal sealed class SignWobble : MonoBehaviour
    {
        const float Tilt = 2f;
        const float RocksPerSecond = 0.35f;
        const float BouncePeriod = 6f;
        const float BounceSeconds = 1.1f;
        const float BouncesPerSecond = 3f;
        const float Squash = 0.09f;
        const float SettleSeconds = .2f;

        SpriteRenderer sign;
        Material lit;
        Building building;
        float phase;
        float fit = 1f;
        float liveliness = 1f;

        internal void Fit(float scale)
        {
            fit = scale;
            transform.localScale = Vector3.one * fit;
        }

        void Awake()
        {
            sign = GetComponent<SpriteRenderer>();
            lit = sign.sharedMaterial;
            phase = Random.value * BouncePeriod;
        }

        void Start() => building = GetComponentInParent<Building>();

        void LateUpdate()
        {
            bool working = building != null && building.IsUnderWork;
            bool selected = building != null && WorldTapSelector.IsSelected(building.gameObject);
            liveliness = Mathf.MoveTowards(liveliness, working || selected ? 0f : 1f, Time.deltaTime / (selected ? SettleSeconds : 1f));
            // Abandoning a shop replaces the material of its whole facade.
            bool open = sign.sharedMaterial == lit;
            float time = Time.time + phase;
            float tilt = open ? liveliness * Tilt * Mathf.Sin(time * RocksPerSecond * 2f * Mathf.PI) : 0f;
            float bounce = open ? liveliness * Bounce(Mathf.Repeat(time, BouncePeriod)) : 0f;
            transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
            transform.localScale = new Vector3(1f + bounce, 1f - bounce, 1f) * fit;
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
