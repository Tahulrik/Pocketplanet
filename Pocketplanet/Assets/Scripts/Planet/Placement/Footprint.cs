using System.Collections.Generic;

namespace PocketPlanet.Planet
{
    // Values are serialized by index in prefabs, so new members go at the end.
    public enum RowPreference
    {
        Back,
        Front,
        Any,
        Middle
    }

    public sealed class Footprint
    {
        static readonly string[] NoTags = new string[0];

        public Footprint(float width, RowPreference row, IPlacementRule rule,
            IReadOnlyCollection<string> requiredTags = null, IReadOnlyCollection<string> forbiddenTags = null,
            bool deepFoundation = false, bool onMountain = false, bool onBeach = false, bool orInland = false,
            bool acrossSea = false)
        {
            AcrossSea = acrossSea;
            OrInland = orInland;
            OnBeach = onBeach;
            OnMountain = onMountain;
            Width = width;
            DeepFoundation = deepFoundation;
            Row = row;
            Rule = rule;
            RequiredTags = requiredTags ?? NoTags;
            ForbiddenTags = forbiddenTags ?? NoTags;
        }

        public float Width { get; }
        public bool DeepFoundation { get; }
        public bool OnMountain { get; }
        // Together with OnMountain either will do, and the mountain comes first.
        public bool OnBeach { get; }
        // Ordinary land will do as well when neither fits.
        public bool OrInland { get; }
        // From shore to shore, whatever the width.
        public bool AcrossSea { get; }
        public RowPreference Row { get; }
        public IPlacementRule Rule { get; }
        public IReadOnlyCollection<string> RequiredTags { get; }
        public IReadOnlyCollection<string> ForbiddenTags { get; }
    }
}
