namespace FC.Core
{
    public sealed partial class FlightSession
    {
        public string ClinchStatus => Clinching ? "LOCKED" : ClinchCooldown > 0 ? $"{ClinchCooldown:0.0} s" :
            ClinchReady ? "X   ENGAGE" : "SET UP";

        public string ClinchSetupHint
        {
            get
            {
                if (Clinching) return BackTouchReady ? "F   Touch back" : "Closing on the rival's back";
                if (ClinchCooldown > 0) return "Recharging";
                switch (ClinchSetupState)
                {
                    case ClinchSetup.GainSpeed: return "Both pilots need 22 km/h";
                    case ClinchSetup.CloseDistance: return "Close to within 16 m";
                    case ClinchSetup.FallBack: return "Slip alongside or just behind";
                    case ClinchSetup.Align: return "Match the rival's heading";
                    case ClinchSetup.Recover: return "Regain space and steady flight";
                    case ClinchSetup.Ready: return "Follow inverted, then tag with F";
                    default: return "Find a flying opponent";
                }
            }
        }
    }
}
