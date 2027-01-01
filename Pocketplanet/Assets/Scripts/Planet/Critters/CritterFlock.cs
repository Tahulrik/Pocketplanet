using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    // Decides how many animals the mood brings, and lets them come and go one at a time.
    public sealed class CritterFlock
    {
        public const float FirstMood = 0.2f;
        public const int Most = 30;
        const int First = 4;
        const float SecondsBetween = 0.9f;
        const float Spacing = 0.5f;
        const float ShortestStay = 60f;
        const float LongestStay = 180f;
        const int SpotTries = 12;

        readonly ICritterGround ground;
        readonly System.Random random;
        readonly List<Critter> critters = new List<Critter>();
        readonly Dictionary<Critter, float> stays = new Dictionary<Critter, float>();
        readonly List<CritterKind> candidates = new List<CritterKind>();
        float wait;

        public CritterFlock(ICritterGround ground, int seed)
        {
            this.ground = ground;
            random = new System.Random(seed);
        }

        public IReadOnlyList<Critter> Critters => critters;

        public static int SizeAt(float mood) =>
            mood < FirstMood ? 0 : Mathf.RoundToInt(Mathf.Lerp(First, Most, Mathf.InverseLerp(FirstMood, 1f, mood)));

        public void Tick(float seconds, float mood)
        {
            for (int i = critters.Count - 1; i >= 0; i--)
                Tick(critters[i], seconds);
            wait -= seconds;
            if (wait > 0f)
                return;
            wait = SecondsBetween;
            int size = SizeAt(mood);
            int staying = CountStaying();
            if (staying < size)
                Invite();
            // One too many may stay, so a mood that wavers doesn't chase the same animal off again and again.
            else if (staying > size + (size > 0 ? 1 : 0))
                SendOff();
        }

        void Tick(Critter critter, float seconds)
        {
            critter.Tick(seconds);
            stays[critter] -= seconds;
            if (stays[critter] <= 0f)
                critter.Leave();
            if (!critter.IsGone)
                return;
            critters.Remove(critter);
            stays.Remove(critter);
        }

        int CountStaying()
        {
            int count = 0;
            foreach (var critter in critters)
                if (!critter.IsLeaving)
                    count++;
            return count;
        }

        void SendOff()
        {
            foreach (var critter in critters)
            {
                if (critter.IsLeaving)
                    continue;
                critter.Leave();
                return;
            }
        }

        void Invite()
        {
            for (int i = 0; i < SpotTries; i++)
            {
                float arc = (float)random.NextDouble() * ground.Circumference;
                SurfaceRow? row = SurfaceRows.FrontToBack[random.Next(SurfaceRows.FrontToBack.Count)];
                var kind = PickFor(row, arc);
                // Where its layer is built up it takes the pavement, so a town without gaps has animals too.
                if (kind == null)
                    kind = PickFor(row = null, arc);
                if (kind == null)
                    continue;
                var critter = new Critter(kind, row, arc, ground, random);
                critters.Add(critter);
                stays[critter] = Mathf.Lerp(ShortestStay, LongestStay, (float)random.NextDouble());
                return;
            }
        }

        int Count(CritterKind kind)
        {
            int count = 0;
            foreach (var critter in critters)
                if (critter.Kind == kind)
                    count++;
            return count;
        }

        bool IsCrowded(SurfaceRow? row, float arc)
        {
            foreach (var critter in critters)
                if (critter.Row == row && ArcRange.Distance(critter.Arc, arc, ground.Circumference) < Spacing)
                    return true;
            return false;
        }

        CritterKind PickFor(SurfaceRow? row, float arc)
        {
            if (IsCrowded(row, arc))
                return null;
            candidates.Clear();
            foreach (var kind in CritterKind.All)
                if (Count(kind) < kind.Most && ground.Suits(kind, row, arc))
                    candidates.Add(kind);
            return candidates.Count == 0 ? null : candidates[random.Next(candidates.Count)];
        }
    }
}
