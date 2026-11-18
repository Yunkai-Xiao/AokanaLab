namespace FC.Core
{
    /// <summary>Mouse deltas are angles for this frame; movement axes are signed unit inputs.</summary>
    public struct FlightInput
    {
        public float YawDelta;
        public float PitchDelta;
        public float Throttle;
        public float Strafe;
        public float Lift;
        public float Roll;
        public bool Brake;
        public bool Dash;
        public bool Skill;
        public bool FreeLook;
        public bool Touch;
    }
}
