using System;
using System.Numerics;

namespace FC.Core
{
    public sealed partial class FlightSession
    {
        private struct CornerExit
        {
            internal const float Window = .85f;
            internal const float SpeedFraction = .55f;
            internal float Remaining;
            internal float Flash;
            internal bool LaunchedThisStep;

            internal void Arm(float entrySpeed, Pilot pilot)
            {
                Remaining = entrySpeed >= .70f * pilot.TopSpeed ? Window : 0;
                Flash = 0;
            }

            internal bool Aligned(Vector3 forward, Vector3 offset) =>
                Remaining > 0 && Vector3.Dot(forward, offset) >= .8660254f * offset.Length();

            internal bool TryLaunch(Vector3 forward, Vector3 offset)
            {
                if (!Aligned(forward, offset)) return false;
                Remaining = 0;
                Flash = .90f;
                LaunchedThisStep = true;
                return true;
            }

            internal void Step(float dt, bool recovering)
            {
                if (!recovering) Remaining = Math.Max(0f, Remaining - dt);
                Flash = Math.Max(0f, Flash - dt);
            }
        }

        private CornerExit playerExit, rivalExit;
        public bool CornerExitAvailable => !MatchOver && playerExit.Remaining > 0;
        public bool CornerExitReady => CornerExitAvailable && !Repelling && !Dashing &&
            playerExit.Aligned(Forward, NextBuoy - Position);
        public float CornerExitTimeLeft => playerExit.Remaining;
        public float CornerExitFlash => playerExit.Flash;
        public float PartnerCornerExitFlash => rivalExit.Flash;
        internal bool LastCornerExit => playerExit.LaunchedThisStep;
        internal bool LastPartnerCornerExit => rivalExit.LaunchedThisStep;
    }
}
