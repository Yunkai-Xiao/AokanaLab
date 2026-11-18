using System;
using System.Numerics;

namespace FC.Core
{
    public enum ClinchSetup { Unavailable, Recover, GainSpeed, CloseDistance, FallBack, Align, Ready }

    public sealed partial class FlightSession
    {
        private const float ClinchDuration = 2.4f;
        private const float AiReachDelay = .85f;
        private const float AiEscapeDelay = 1.85f;
        private bool clinchByPartner;
        private float clinchRemaining, clinchSide, inversion;

        public bool HasClinch => Pilots.Get(pilotIndex).HasClinch;
        public bool PartnerHasClinch => partner.Pilot.HasClinch;
        public bool Clinching => clinchRemaining > 0f && !clinchByPartner;
        public bool PartnerClinching => clinchRemaining > 0f && clinchByPartner;
        public float ClinchCooldown { get; private set; }
        public float PartnerClinchCooldown { get; private set; }
        public float ClinchRoll => clinchByPartner ? 0f : RollEnvelope;
        public float PartnerClinchRoll => clinchByPartner ? RollEnvelope : 0f;
        private float RollEnvelope => inversion * inversion * (3f - 2f * inversion);
        public ClinchSetup ClinchSetupState => EvaluateClinch(false);
        public bool ClinchReady => ClinchSetupState == ClinchSetup.Ready;
        internal bool LastClinch { get; private set; }
        internal bool LastPartnerClinch { get; private set; }
        private bool ClinchAiReaching => clinchRemaining > 0 && clinchRemaining <= ClinchDuration - AiReachDelay;

        private ClinchSetup EvaluateClinch(bool rival)
        {
            if (!(rival ? PartnerHasClinch : HasClinch) || !HasOpponent || MatchOver)
                return ClinchSetup.Unavailable;
            if (clinchRemaining > 0 || (rival ? PartnerClinchCooldown : ClinchCooldown) > 0 ||
                Repelling || PartnerRepelling || Dashing || PartnerBursting || partner.NeedsSeparation)
                return ClinchSetup.Recover;
            if (Velocity.LengthSquared() < 36f || PartnerVelocity.LengthSquared() < 36f)
                return ClinchSetup.GainSpeed;
            var offset = rival ? PartnerPosition - Position : Position - PartnerPosition;
            if (offset.LengthSquared() > 16f * 16f) return ClinchSetup.CloseDistance;
            if (offset.LengthSquared() < 4f) return ClinchSetup.Recover;
            // Adjacent racing lanes can converge. Allow a 20° lead off the defender's wing,
            // while still rejecting someone directly in front even at touching distance.
            if (Vector3.Dot(offset, rival ? Forward : PartnerForward) > .34202f * offset.Length())
                return ClinchSetup.FallBack;
            const float headingAlignment = .642788f; // cosine of 50°
            if (Vector3.Dot(Forward, PartnerForward) < headingAlignment ||
                Vector3.Dot(Velocity, PartnerVelocity) < headingAlignment * Speed * PartnerVelocity.Length())
                return ClinchSetup.Align;
            return ClinchSetup.Ready;
        }

        private void StartClinch(bool rival)
        {
            if (EvaluateClinch(rival) != ClinchSetup.Ready) return;
            clinchByPartner = rival;
            clinchRemaining = ClinchDuration;
            Vector3 offset = rival ? PartnerPosition - Position : Position - PartnerPosition;
            Vector3 right = ClinchRight(rival ? Forward : PartnerForward);
            clinchSide = Vector3.Dot(offset, right) < 0 ? -1f : 1f;
            if (rival) { LastPartnerClinch = true; PartnerClinchCooldown = 9f; }
            else { LastClinch = true; ClinchCooldown = 9f; }
        }

        private void StepClinch(float dt, bool brake)
        {
            ClinchCooldown = Math.Max(0f, ClinchCooldown - dt);
            PartnerClinchCooldown = Math.Max(0f, PartnerClinchCooldown - dt);
            if (clinchRemaining > 0)
            {
                if (clinchRemaining <= ClinchDuration - AiEscapeDelay && MatchActive)
                {
                    if (Clinching) partner.Burst.TryStart();
                    else if (Spectating) dash.TryStart();
                }
                var defenderVelocity = clinchByPartner ? Velocity : PartnerVelocity;
                if (brake || Dashing || PartnerBursting || defenderVelocity.LengthSquared() < 4f ||
                    Vector3.Dot(Forward, PartnerForward) < .42f ||
                    Vector3.DistanceSquared(Position, PartnerPosition) > 22f * 22f)
                    clinchRemaining = 0f;
                else clinchRemaining = Math.Max(0f, clinchRemaining - dt);
            }
            inversion = Clamp(inversion + (clinchRemaining > 0 ? dt / .36f : -dt / .42f), 0f, 1f);
        }

        private void ResetClinch()
        {
            clinchRemaining = inversion = ClinchCooldown = PartnerClinchCooldown = 0;
            LastClinch = LastPartnerClinch = false;
        }

        private static Vector3 ClinchRight(Vector3 forward)
        {
            var right = Vector3.Cross(Vector3.UnitY, forward);
            return right.LengthSquared() < .0001f ? Vector3.UnitX : Vector3.Normalize(right);
        }

        private static Vector3 LimitLength(Vector3 value, float limit)
        {
            float length = value.Length();
            return length > limit ? value * (limit / length) : value;
        }

        private Vector3 ClinchVelocity(Vector3 position, Vector3 velocity, Vector3 target, Vector3 targetForward,
            Vector3 targetVelocity, Pilot pilot, float dt)
        {
            Vector3 right = ClinchRight(targetForward);
            Vector3 slot = target - targetForward * 4.5f + right * (3.1f * clinchSide)
                + Vector3.Cross(targetForward, right) * 1.1f;
            Vector3 desired = targetVelocity + LimitLength((slot - position) * 2.8f, 12f);
            return velocity + LimitLength(LimitLength(desired, pilot.TopSpeed * 1.35f) - velocity, 32f * dt);
        }

        private static Vector3 InvertHeel(Vector3 heel, float roll) => roll <= 0 ? heel :
            Vector3.Transform(heel, Quaternion.CreateFromAxisAngle(Vector3.UnitZ, roll * (float)Math.PI));
    }
}
