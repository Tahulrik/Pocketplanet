using Buildings;
using UnityEngine;

internal sealed class InteriorAmbience
{
    PlanetSound active;
    PlanetSound previous;
    string selected;

    internal void Mix(GameObject owner, float gain)
    {
        string room = CurrentRoom();
        if (room != selected && room != null)
        {
            (active, previous) = (previous, active);
            active ??= new PlanetSound(owner);
            active.Load("Audio/Interiors/" + room);
            selected = room;
        }

        float amount = BankDialog.IsOpen ? 1 : HouseInterior.Openness;
        active?.Fade(room == null ? 0 : .25f * amount * gain, 1.6f);
        previous?.Fade(0, 1.6f);
    }

    internal void Stop()
    {
        active?.Stop();
        previous?.Stop();
    }

    static string CurrentRoom()
    {
        if (BankDialog.IsOpen)
            return "Bank";

        var building = HouseInterior.Observed;
        if (!building)
            return null;
        if (building is Building_Normal_Residence)
            return "Home";

        var rooms = building.Workplace?.All;
        if (rooms == null || rooms.Count == 0)
            return null;

        return rooms[0].Art switch
        {
            WorkplaceArt.Barber => "Barber",
            WorkplaceArt.Bakery => "Bakery",
            WorkplaceArt.Electric => "Electronics",
            WorkplaceArt.Hardware => "Tools",
            WorkplaceArt.Restaurant => "Dining",
            WorkplaceArt.Lounge or WorkplaceArt.BeachBar or WorkplaceArt.GameRoom or WorkplaceArt.CocktailBar or WorkplaceArt.ReadingRoom => "Dining",
            WorkplaceArt.Bank => "Bank",
            WorkplaceArt.Hospital => "Hospital",
            WorkplaceArt.Police => "Police",
            WorkplaceArt.Fire or WorkplaceArt.Armory => "FireStation",
            WorkplaceArt.Shaft => "Silo",
            WorkplaceArt.Power => "Power",
            WorkplaceArt.Water or WorkplaceArt.WaterGarden => "Water",
            _ => null
        };
    }
}
