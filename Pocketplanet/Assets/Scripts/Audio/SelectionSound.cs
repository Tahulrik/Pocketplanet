using Buildings;
using UnityEngine;

internal static class SelectionSound
{
    internal static CityCue? For(GameObject target)
    {
        if (target.TryGetComponent<BuriedBuilding>(out var room))
            return room switch
            {
                { HasCollapsed: true } => null,
                { IsUnderConstruction: true } => CityCue.Hammer,
                Vault => CityCue.Unlock,
                Bunker => CityCue.Seal,
                Generator => CityCue.Relay,
                _ => null
            };

        if (target.TryGetComponent<Building_ConstructionSite>(out _))
            return CityCue.Hammer;
        if (target.TryGetComponent<Train>(out _))
            return CityCue.Board;
        if (!target.TryGetComponent<Building>(out var building))
            return null;
        return building switch
        {
            Building_Normal_Service_Bank => CityCue.Coins,
            Resort or AttractionBuilding => CityCue.Concierge,
            Factory => CityCue.Cargo,
            UtilityPlant { Service: UtilityKind.Water } or CleanPlant { Service: UtilityKind.Water } => CityCue.Faucet,
            UtilityPlant or Building_PublicService_MissileSilo or RobotHangar or CleanPlant => CityCue.Relay,
            Airport or SubwayStation => CityCue.Board,
            Harbor => CityCue.Moor,
            BunkerEntrance => CityCue.Seal,
            Bridge => CityCue.Bridge,
            _ => CityCue.Door
        };
    }
}
