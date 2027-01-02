using System;
using Buildings;

/// <summary>How many points the player can hold. Only earning stops at the limit, nothing is ever taken away.</summary>
internal sealed class Treasury
{
    internal const int Pocket = 10;
    /// <summary>At level 1. LevelRules has the others.</summary>
    internal const int BankRoom = 100;
    /// <summary>At level 1. BuriedRules has the others.</summary>
    internal const int VaultRoom = 50;

    readonly CityFinances city;

    internal Treasury(CityFinances city) => this.city = city;

    /// <summary>The bank with the vault below it. It is the only one, except in old cities, where a second one adds nothing. There it is the one that grew or is growing.</summary>
    internal Building_Normal_Service_Bank Bank
    {
        get
        {
            var services = city.Services;
            Building_Normal_Service_Bank best = null;
            for (int i = 0; i < services.Count; i++)
                if (services[i] is Building_Normal_Service_Bank bank && bank != null && bank.Ready
                    && (best == null || bank.Outranks(best)))
                    best = bank;
            return best;
        }
    }

    internal int Capacity => BaseRoom + ExtraRoom;

    static int ExtraRoom => PlanetDistricts.Current != null ? PlanetDistricts.Current.Vaults.Room : 0;

    internal int BaseRoom => Bank is { } bank ? bank.PointRoom : Pocket;

    internal int Fitting(int points, int held) => Math.Clamp(Capacity - held, 0, points);

    /// <summary>The vaults still to build before the player could save up this much.</summary>
    internal int VaultsMissingFor(int cost) => Math.Max(0, (cost - Capacity + VaultRoom - 1) / VaultRoom);
}
