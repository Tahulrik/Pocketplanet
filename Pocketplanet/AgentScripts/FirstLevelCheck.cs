using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Buildings;
using UnityEngine;

// Lists the homes on offer in the Build menu, then takes one small house up to a large one through its upgrades in Play Mode.
public static class FirstLevelCheck
{
    public static async Task<string> Run()
    {
        if (!Application.isPlaying)
            return "skipped: not playing";
        var game = GameHandler.Instance;
        var log = new StringBuilder();
        var cards = Object.FindObjectsByType<DragObjectToWorld>(FindObjectsInactive.Include).Select(card => card.transform.parent.name).ToArray();
        log.AppendLine($"{cards.Length} cards: {string.Join(", ", cards)}");
        game.ConstructionHandler.CreateNewBuildingsAtRandomPosition(game.SmallHouses[0], 1);

        var home = await Finished(game.SmallHouses[0]);
        foreach (var bigger in new[] { game.MediumHouses, game.LargeHouses })
        {
            var upgrade = new BuildingActionProvider().ActionsFor(home.gameObject).First(action => action.Label == "Upgrade");
            log.AppendLine($"{home.buildingSize}: {upgrade.Children.Count} choices, {upgrade.Detail}");
            var prefab = bigger.FirstOrDefault(option => game.ConstructionHandler.UpgradeSelectedBuilding(home, option));
            if (prefab == null)
                return log.Append("NO ROOM").ToString();
            home.GetComponent<UpgradeWork>().Resume(1);
            await Task.Delay(300);
        }
        log.AppendLine($"ended as {home.buildingSize}");
        bool smaller = game.MediumHouses.Any(option => game.ConstructionHandler.UpgradeSelectedBuilding(home, option));
        return log.Append($"event downsizes it: {smaller}").ToString();
    }

    static async Task<Building_Normal_Residence> Finished(GameObject prefab)
    {
        var site = Object.FindObjectsByType<Building_ConstructionSite>().First(work => work.buildingPrefab == prefab);
        var before = Object.FindObjectsByType<Building_Normal_Residence>();
        site.BuildingProgress = 100;
        for (int i = 0; i < 60; i++)
        {
            await Task.Delay(100);
            var built = Object.FindObjectsByType<Building_Normal_Residence>().Except(before).FirstOrDefault(house => IsReady(house));
            if (built != null)
                return built;
        }
        throw new System.TimeoutException(prefab.name);
    }

    static bool IsReady(Building house) =>
        (bool)typeof(Building).GetProperty("Ready", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance).GetValue(house);
}
