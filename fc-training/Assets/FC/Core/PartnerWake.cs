using System.Collections.Generic;
using System.Numerics;

namespace FC.Core
{
    // A short shoe trail makes the partner's outgoing path visible after contact.
    internal sealed class PartnerWake
    {
        private const int PracticeCapacity = 32;
        private const int SpectatorCapacity = 8 * 24 + 1;
        private const float Interval = 1f / 24;
        private readonly List<Vector3> samples = new List<Vector3>(SpectatorCapacity);
        internal IReadOnlyList<Vector3> Samples { get; }
        private float elapsed;
        private int capacity = PracticeCapacity;

        internal PartnerWake() { Samples = samples.AsReadOnly(); }

        internal void Reset(Vector3 heel, bool spectating = false)
        {
            capacity = spectating ? SpectatorCapacity : PracticeCapacity;
            samples.Clear();
            samples.Add(heel);
            elapsed = 0;
        }

        internal void Step(Vector3 heel, float dt)
        {
            elapsed += dt;
            if (elapsed < Interval) return;
            elapsed -= Interval;
            if (samples.Count == capacity) samples.RemoveAt(0);
            samples.Add(heel);
        }
    }
}
