using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Draws the bank's vault and the extra ones, filled in that order.</summary>
internal sealed class VaultMap
{
    const float CellarDepth = .18f;

    readonly PlanetDistricts city;
    readonly VaultPicture cellar;
    readonly UndergroundFinish finish;
    readonly BuriedPictures<Vault, VaultPicture> pictures;

    internal VaultMap(RectTransform root, PlanetDistricts city)
    {
        this.city = city;
        cellar = VaultPicture.OfBank(root);
        finish = UndergroundFinish.Add(cellar.Root, "Vault");
        pictures = new(city.Planet.Frame, () => VaultPicture.Extra(root));
    }

    internal void Draw()
    {
        DrawCellar();
        var vaults = city.Vaults.All;
        for (int i = 0; i < vaults.Count; i++)
            pictures.Of(vaults[i]).Show(city.Gold.BarsIn(vaults[i]), !vaults[i].HasCollapsed, vaults[i].Level);
        pictures.KeepOnly(vaults);
    }

    void DrawCellar()
    {
        var bank = city.Bank;
        finish.Owner = bank;
        cellar.Root.gameObject.SetActive(bank != null);
        if (bank == null)
            return;
        pictures.Place(cellar, city.Planet.Frame.ToCoord(bank.transform.position).Arc, CellarDepth);
        cellar.Show(city.Gold.BarsInBank);
    }
}
