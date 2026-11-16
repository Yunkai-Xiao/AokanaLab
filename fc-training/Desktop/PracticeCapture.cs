using System;
using System.Numerics;
using FC.Core;

namespace FC.Verification;

// Render checks use the same steering, touch input and simulation as an interactive flight.
internal static class PracticeCapture
{
    private const float Frame = 1f / 60f;

    internal static FlightInput SteerToward(FlightSession session, Vector3 delta)
    {
        float ahead = Vector3.Dot(delta, session.Forward);
        float side = Vector3.Dot(delta, session.Right);
        float up = Vector3.Dot(delta, session.Up);
        return new FlightInput
        {
            YawDelta = MathF.Atan2(side, ahead) * 180 / MathF.PI,
            PitchDelta = MathF.Atan2(up, MathF.Sqrt(side * side + ahead * ahead)) * 180 / MathF.PI,
            Throttle = 1
        };
    }

    internal static void Contact(FlightSession session, bool awardPoint)
    {
        for (int i = 0; i < 1800; i++)
        {
            var target = session.TrainingTarget;
            if (session.ChaseDrill && awardPoint) target -= session.PartnerForward * 3;
            var input = SteerToward(session, target - session.Position);
            input.Touch = awardPoint && session.DistanceToTarget < 7f;
            session.Step(input, Frame);
            bool reached = awardPoint ? session.LastBackTouched || session.LastTouchScored : session.LastRepelled;
            if (!reached) continue;
            for (int n = 0; n < (awardPoint ? 9 : 25); n++) session.Step(default, Frame);
            return;
        }
        throw new InvalidOperationException("The practice capture did not register contact.");
    }
}
