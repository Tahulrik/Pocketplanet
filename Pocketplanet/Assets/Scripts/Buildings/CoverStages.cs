using UnityEngine;

namespace Buildings
{
    // The clock of every cover: it goes up step by step, stands, and comes down faster, like the blue construction sites.
    internal sealed class CoverStages
    {
        const float SecondsUp = .67f;
        const float SecondsDown = .27f;

        readonly int last;
        float raised;
        float lowered;

        public CoverStages(int last) => this.last = last;

        public bool IsComingDown { get; private set; }
        public int Current => Mathf.Min(last, (int)(raised / SecondsUp)) - (int)(lowered / SecondsDown);
        public bool IsGone => Current < 0;

        public void Advance(float seconds)
        {
            if (IsComingDown)
                lowered += seconds;
            else
                raised += seconds;
        }

        public void CatchUp(float seconds) => raised = Mathf.Max(raised, seconds);

        public void ComeDown() => IsComingDown = true;
    }
}
