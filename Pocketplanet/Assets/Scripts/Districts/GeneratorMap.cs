using UnityEngine;

internal sealed class GeneratorMap
{
    readonly GeneratorYard yard;
    readonly BuriedPictures<Generator, GeneratorPicture> pictures;

    internal GeneratorMap(RectTransform root, PlanetDistricts city)
    {
        yard = city.Generators;
        pictures = new(city.Planet.Frame, () => new GeneratorPicture(root));
    }

    internal void Draw()
    {
        bool needed = yard.Needed;
        for (int i = 0; i < yard.All.Count; i++)
            pictures.Of(yard.All[i]).Show(yard.All[i], needed && yard.All[i].CanSupply);
        pictures.KeepOnly(yard.All);
    }
}
