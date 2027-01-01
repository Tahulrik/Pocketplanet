using System;
using Buildings;

/// <summary>How many points the player can hold. Only earning stops at the limit, nothing is ever taken away.</summary>
internal sealed class Treasury
{
    internal const int Pocket = 10;
    internal const int BankRoom = 20;
    internal const int VaultRoom = 10;

    readonly CityFinances city;

    internal Treasury(CityFinances city) => this.city = city;

    /// <summary>The bank with the vault below it. It is the only one, except in old cities, where a second one adds nothing.</summary>
    internal Building_Normal_Service_Bank Bank
    {
        get
        {
            var services = city.Services;
            for (int i = 0; i < services.Count; i++)
                if (services[i] is Building_Normal_Service_Bank bank && bank != null && bank.Ready)
                    return bank;
            return null;
        }
    }

    internal int Capacity => BaseRoom + ExtraRoom;

    static int ExtraRoom => PlanetDistricts.Current != null ? PlanetDistricts.Current.Vaults.Standing * VaultRoom : 0;

    internal int BaseRoom => Bank != null ? BankRoom : Pocket;

    internal int Fitting(int points, int held) => Math.Clamp(Capacity - held, 0, points);

    /// <summary>The vaults still to build before the player could save up this much.</summary>
    internal int VaultsMissingFor(int cost) => Math.Max(0, (cost - Capacity + VaultRoom - 1) / VaultRoom);
}
