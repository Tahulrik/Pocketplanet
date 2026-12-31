using Buildings;
using PocketPlanet.Planet;

/// <summary>The generators, and the power they give while no plant does.</summary>
internal sealed class GeneratorYard : BuriedYard<Generator>, IBackupPower
{
    const float RefuelSpeed = .5f;

    readonly PlanetFrame frame;
    readonly PlanetUtilities grid;

    internal GeneratorYard(BuriedGround ground, PlanetFrame frame, PlanetUtilities grid) : base(ground, "Backup generator")
    {
        this.frame = frame;
        this.grid = grid;
        grid.Backup = this;
    }

    internal bool Needed => !grid.Has(UtilityKind.Power) && grid.Has(UtilityKind.Water);

    public bool Any
    {
        get
        {
            for (int i = 0; i < All.Count; i++)
                if (All[i].CanSupply)
                    return true;
            return false;
        }
    }

    public bool Supplies(UnityEngine.Vector2 place)
    {
        if (All.Count == 0)
            return false;
        float arc = frame.ToCoord(place).Arc;
        for (int i = 0; i < All.Count; i++)
            if (All[i].CanSupply && Reaches(All[i], arc))
                return true;
        return false;
    }

    internal bool Reaches(Generator generator, float arc) =>
        ArcRange.Centered(generator.Arc, Generator.Reach * 2, frame.Circumference).Contains(arc);

    /// <summary>Power alone runs nothing, so fuel is saved while the water is gone too.</summary>
    internal void Tick(float seconds)
    {
        float change = grid.Has(UtilityKind.Power) ? seconds * RefuelSpeed : Needed ? -seconds : 0;
        for (int i = 0; i < All.Count; i++)
            All[i].AddFuel(change);
    }
}
