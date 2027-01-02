using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Play Mode check for the layer selector docked to the day/money panel.
public static class LayerBoxCheck
{
    public static async Task<string> Run()
    {
        if (!Application.isPlaying)
            return "Not playing";
        var money = GameObject.Find("Money")?.transform as RectTransform;
        var box = Object.FindObjectsByType<RectTransform>().FirstOrDefault(r => r.name == "LayerSelector");
        if (box == null)
            return $"No LayerSelector found (Money panel found={money != null})";

        var report = $"parent={box.parent.name} " + Edges("box", box) + " " + (money != null ? Edges("panel", money) : "no panel");
        var buttons = box.GetComponentsInChildren<Button>();
        var initial = BuildRowSelection.ActiveRow;
        if (buttons.Length != 3 || !initial.HasValue)
            throw new System.Exception("Expected three layer controls and a selected layer");

        try
        {
            foreach (var button in buttons)
            {
                var data = new PointerEventData(EventSystem.current) { position = button.transform.position };
                var hits = new List<RaycastResult>();
                EventSystem.current.RaycastAll(data, hits);
                if (hits.Count == 0 || hits[0].gameObject != button.gameObject)
                    throw new System.Exception($"Cannot tap {button.name}");
                ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerClickHandler);
                await Awaitable.NextFrameAsync();
                var marked = buttons.Single(b => b.transform.Find("Current").gameObject.activeInHierarchy);
                if (marked != button || marked.name != $"{BuildRowSelection.ActiveRow} layer")
                    throw new System.Exception($"Layer selection mismatch after pressing {button.name}");
                report += $"\ntap {button.name} → active={BuildRowSelection.ActiveRow}";
            }
        }
        finally
        {
            if (BuildRowSelection.Active != null)
                BuildRowSelection.Active.Select(initial.Value);
        }
        return report;
    }

    // Screen-space left/right/top/bottom, so box and panel can be compared directly.
    static string Edges(string label, RectTransform rect)
    {
        var corners = new Vector3[4];
        rect.GetWorldCorners(corners);
        return $"{label}[L={corners[0].x:0} R={corners[2].x:0} B={corners[0].y:0} T={corners[2].y:0}]";
    }
}
