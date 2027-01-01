using UnityEngine;

namespace PocketPlanet.Planet
{
    public readonly struct ActionArchFit
    {
        public const float NameHeight = 36f;
        const float LabelGap = 8f;
        const float Clearance = 14f;
        const float Gap = 14f;
        const float SecondaryWidth = 124f;
        const float MaxPrimaryRadius = 0.28f;
        readonly ArchShape shape;

        public float Scale { get; }
        public float Opening { get; }
        public float PrimaryEdge { get; }
        public float SecondaryStart => PrimaryEdge + Gap;
        public float OuterEdge { get; }
        public float MinimumOrtho { get; }
        public float NameOffset { get; }

        public ActionArchFit(Vector2 size, float objectRadius, float ortho, float widestCityOrtho,
            bool hasSubmenu, ArchShape shape = ArchShape.Surface, float nameWidth = 0f, float objectHeight = 0f,
            float planetRadius = float.PositiveInfinity, float maxOuterRadius = float.PositiveInfinity,
            float nameHeight = NameHeight)
        {
            this.shape = shape;
            bool circular = shape == ArchShape.Circle;
            bool hanging = shape == ArchShape.Hanging;
            float minimumOpening = hasSubmenu ? 148f : 72f;
            float primaryWidth = hasSubmenu ? 150f : 134f;
            float outerBand = hasSubmenu ? Gap + SecondaryWidth : 0f;
            float shortSide = Mathf.Min(size.x, size.y);
            float maxPrimary = shortSide * MaxPrimaryRadius;
            if (!circular)
                widestCityOrtho = Mathf.Min(widestCityOrtho, planetRadius * size.y / (2f * (maxPrimary + outerBand)));
            float halfWidth = hanging ? 0f : nameWidth * 0.5f;
            float minimumEdge = primaryWidth + Mathf.Max(minimumOpening, NameRadius(nameHeight, halfWidth));
            Scale = Mathf.Min(1f, maxPrimary / minimumEdge);
            Scale = Mathf.Min(Scale, maxOuterRadius / (minimumEdge + outerBand));
            if (!hasSubmenu && !circular)
                Scale = Mathf.Min(Scale, Mathf.Clamp(1.6f * size.x / size.y, 0.75f, 0.9f));

            float maximum = Mathf.Min(maxPrimary / Scale, maxOuterRadius / Scale - outerBand) - primaryWidth;
            maximum = Mathf.Max(maximum, minimumOpening);
            float factor = size.y / (2f * Scale);
            float required = Mathf.Max(objectRadius * factor / ortho + Clearance,
                hanging ? 0f : NameRadius(objectHeight * factor / ortho + nameHeight, halfWidth));
            Opening = Mathf.Clamp(required, minimumOpening, maximum);
            PrimaryEdge = Opening + primaryWidth;
            OuterEdge = PrimaryEdge + outerBand;
            float labelTop = NameTop(Opening, halfWidth);
            bool above = circular || labelTop >= objectHeight * factor / ortho + nameHeight;
            NameOffset = hanging ? -LabelGap - nameHeight * 0.5f : above ? labelTop - nameHeight * 0.5f : nameHeight * 0.5f;

            float headroom = NameTop(maximum, halfWidth) - nameHeight - LabelGap;
            float clearOrtho = factor * objectRadius / (maximum - Clearance);
            float labelOrtho = factor * objectHeight / Mathf.Max(1f, headroom);
            if (circular || labelOrtho <= widestCityOrtho)
                clearOrtho = Mathf.Max(clearOrtho, labelOrtho);
            MinimumOrtho = Mathf.Min(clearOrtho, widestCityOrtho);
        }

        static float NameRadius(float height, float halfWidth) =>
            new Vector2(halfWidth, height + LabelGap).magnitude + LabelGap;

        static float NameTop(float opening, float halfWidth)
        {
            float radius = opening - LabelGap;
            return Mathf.Sqrt(Mathf.Max(0f, radius * radius - halfWidth * halfWidth));
        }

        public bool NeedsFraming(Vector2 screen, Vector2 anchor, float canvasScale, float ortho) =>
            ortho < MinimumOrtho || ExtendsPastScreen(screen, anchor, canvasScale);

        public bool ExtendsPastScreen(Vector2 screen, Vector2 anchor, float canvasScale, Vector2 radial = default)
        {
            float margin = OuterEdge * Scale * canvasScale;
            var (side, below, above) = Extents(margin, radial);
            return anchor.x < side || anchor.x > screen.x - side
                || anchor.y < below || anchor.y + above > screen.y;
        }

        public bool OverlapsTray(Rect screen, Vector2 anchor, float canvasScale, Vector2 radial, float inset)
        {
            return inset > 0f && screen.Contains(anchor)
                && anchor.y < inset + Extents(OuterEdge * Scale * canvasScale, radial).below;
        }

        (float side, float below, float above) Extents(float margin, Vector2 radial)
        {
            if (shape == ArchShape.Circle)
                return (margin, margin, margin);
            if (shape == ArchShape.Hanging)
                return (margin, margin, radial == Vector2.zero ? 0f : Mathf.Abs(radial.normalized.x) * margin);
            if (radial == Vector2.zero)
                return (margin, 0f, margin);
            // Each end extends from the rotated diameter down to the planet.
            Vector2 up = radial.normalized;
            float drop = -ArchSector.Ground(margin, radial.magnitude);
            float side = Mathf.Max(margin, Mathf.Abs(up.y) * margin + Mathf.Abs(up.x) * drop);
            return (side, Mathf.Abs(up.x) * margin + Mathf.Max(0f, up.y) * drop, margin);
        }
    }
}
