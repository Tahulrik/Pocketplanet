using Citizens;
using UnityEngine;

/// <summary>A person drawn underground. The portrait is made when somebody appears and removed when they leave.</summary>
internal sealed class SubwayFigure
{
    readonly Transform parent;
    CitizenPortrait portrait;

    internal SubwayFigure(Transform parent) => this.parent = parent;

    internal CitizenBehaviour Person => portrait?.Person;
    internal RectTransform Body => portrait?.Root;

    internal bool Show(CitizenBehaviour person)
    {
        if (portrait != null && portrait.Person == person && person != null)
            return false;
        if (portrait != null)
            Object.Destroy(portrait.Root.gameObject);
        portrait = person == null ? null : new CitizenPortrait(parent, person, null);
        return portrait != null;
    }
}
