using PocketPlanet.Planet;

internal interface IRocketLoad
{
    void Release(PlanetCoord place);
    void Lose();
}
