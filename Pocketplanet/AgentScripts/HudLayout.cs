using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static class HudLayout
{
    public static string Run()
    {
        var money = GameObject.Find("Money");
        if (money == null)
            return "Planet panel not found";
        var panel = money.transform;
        while (panel.parent != null && panel.parent.GetComponent<Canvas>() == null)
            panel = panel.parent;
        var log = new StringBuilder($"canvas={panel.parent?.name} ");
        Describe(panel, 0, log);
        return log.ToString();
    }

    static void Describe(Transform t, int depth, StringBuilder log)
    {
        var rect = t as RectTransform;
        var image = t.GetComponent<Image>();
        log.Append($"\n{new string(' ', depth * 2)}{t.name} active={t.gameObject.activeSelf}");
        if (rect != null)
            log.Append($" anchor={rect.anchorMin}-{rect.anchorMax} pivot={rect.pivot} pos={rect.anchoredPosition} size={rect.sizeDelta}");
        if (image != null)
            log.Append($" sprite={(image.sprite != null ? image.sprite.name : "none")}");
        if (depth < 3)
            foreach (Transform child in t)
                Describe(child, depth + 1, log);
    }
}
