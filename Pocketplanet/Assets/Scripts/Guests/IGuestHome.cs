using Buildings;
using Citizens;

/// <summary>Where one special guest lives while they visit the city.</summary>
internal interface IGuestHome
{
    Building Building { get; }
    /// <summary>Null when the whole building is theirs.</summary>
    InteriorRoom Room { get; }
    Citizen_Guest Guest { get; }
    bool Stands { get; }
    bool LetsIn { get; }
    /// <summary>How long a visit lasts before they have seen anything.</summary>
    float VisitSeconds => Citizen_Guest.FirstSeconds;
    void CheckIn(Citizen_Guest guest);
    void CheckOut(Citizen_Guest guest);
}
