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
            active.Load("Audio/" + room);
            selected = room;
        }

        float amount = BankDialog.IsOpen ? 1 : HouseInterior.Openness;
        active?.Fade(room == null ? 0 : .32f * amount * gain, 1.25f);
        previous?.Fade(0, 1.6f);
    }

    internal void Stop()
    {
        active?.Stop();
        previous?.Stop();
    }

    static string CurrentRoom()
    {
        if (HouseInterior.InPark)
            return null;
        if (BankDialog.IsOpen)
            return "Interiors/Bank";

        var room = HouseInterior.InspectedRoom;
        if (room is { IsUnderConstruction: true })
            return "Construction";

        var building = HouseInterior.Observed;
        if (!building)
            return HouseInterior.IsOpen ? "Construction" : null;
        if (building is Building_Normal_Residence)
            return (room as HomeRoom)?.Kind switch
            {
                RoomKind.Kitchen => "City/Cook",
                RoomKind.Study => "City/Pages",
                RoomKind.LivingRoom => "City/Lounge",
                _ => "Interiors/Home"
            };

        var rooms = building.Workplace?.All;
        if (rooms == null || rooms.Count == 0)
            return null;

        var art = (room as WorkplaceRoom ?? rooms[0]).Art;
        return art switch
        {
            WorkplaceArt.Barber => "Interiors/Barber",
            WorkplaceArt.Bakery => "Interiors/Bakery",
            WorkplaceArt.Electric => "Interiors/Electronics",
            WorkplaceArt.Hardware => "Interiors/Tools",
            WorkplaceArt.Restaurant => "Interiors/Dining",
            WorkplaceArt.Lounge or WorkplaceArt.BeachBar or WorkplaceArt.GameRoom or WorkplaceArt.CocktailBar or WorkplaceArt.ReadingRoom => "Interiors/Dining",
            WorkplaceArt.Bank => "Interiors/Bank",
            WorkplaceArt.Hospital => "Interiors/Hospital",
            WorkplaceArt.Police => "Interiors/Police",
            WorkplaceArt.Fire or WorkplaceArt.Armory => "Interiors/FireStation",
            WorkplaceArt.Shaft => "Interiors/Silo",
            WorkplaceArt.Power => "Interiors/Power",
            WorkplaceArt.Water or WorkplaceArt.WaterGarden => "Interiors/Water",
            WorkplaceArt.Hall when building is SubwayStation => "City/Rail",
            WorkplaceArt.Hall when building is Harbor => "City/Harbor",
            WorkplaceArt.Hall when building is Airport => "Airliner",
            WorkplaceArt.Hall => "City/Lounge",
            WorkplaceArt.Vault => "City/Secure",
            WorkplaceArt.Control or WorkplaceArt.Dispatch => "City/Console",
            WorkplaceArt.Stock when building is Factory => "City/Conveyor",
            WorkplaceArt.Stock or WorkplaceArt.CampShed => "Interiors/Tools",
            WorkplaceArt.Spa or WorkplaceArt.BeachSpa => "Interiors/Water",
            WorkplaceArt.BeachClub => "City/Lounge",
            WorkplaceArt.GuestRoom or WorkplaceArt.Suite or WorkplaceArt.BeachRoom or WorkplaceArt.BeachSuite => "Interiors/Home",
            _ => null
        };
    }
}
