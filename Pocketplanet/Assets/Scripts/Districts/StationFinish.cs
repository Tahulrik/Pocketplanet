using PocketPlanet.Planet;
using UnityEngine;

internal sealed class StationFinish : MonoBehaviour
{
    sealed class Detail
    {
        readonly SpriteRenderer picture;
        readonly string lower;
        readonly string upper;
        int state;

        internal Detail(SpriteRenderer hull, int order, string name, string lower, string upper)
        {
            this.lower = lower;
            this.upper = upper;
            picture = new GameObject(name).AddComponent<SpriteRenderer>();
            picture.transform.SetParent(hull.transform, false);
            picture.sortingOrder = order;
            picture.gameObject.SetActive(false);
        }

        internal void Show(float amount)
        {
            int value = Mathf.RoundToInt(amount * 20);
            if (state == value)
                return;
            if (value != 0 && (state == 0 || (state < 0) != (value < 0)))
                picture.sprite = Resources.Load<Sprite>(value < 0 ? lower : upper);
            state = value;
            picture.gameObject.SetActive(value != 0);
            picture.color = new Color(1, 1, 1, Mathf.Abs(amount));
        }
    }

    Detail trim;
    Detail sills;
    float next;

    internal static void Fit(StationPart part, SpriteRenderer hull)
    {
        var finish = hull.gameObject.AddComponent<StationFinish>();
        string path = "StationParts/" + part;
        finish.trim = new Detail(hull, 3, "Hull finish", path + "Worn", path + "Gold");
        finish.sills = new Detail(hull, 4, "Cabin sills", path + "Shut", path + "Bloom");
    }

    void LateUpdate()
    {
        if (Time.time < next || !GameHandler.Instance)
            return;
        next = Time.time + 1f;
        Show(GameHandler.Instance.CityWealth, GameHandler.Instance.Mood.Average);
    }

    internal void Show(float wealth, float happiness)
    {
        trim.Show(CityScale.Look(wealth, CityScale.Highest));
        sills.Show(CityScale.Look(happiness, 60));
    }
}
