using FC.Core;
using UnityEngine;
using NumericsVector = System.Numerics.Vector3;

namespace FC.UnityClient
{
    internal sealed class FlightHud
    {
        private static readonly Color Panel = new Color32(12, 29, 44, 227);
        private static readonly Color Soft = new Color32(193, 211, 222, 255);
        private static readonly Color Mint = new Color32(115, 242, 219, 255);
        private static readonly Color Gold = new Color32(255, 218, 99, 255);
        private static readonly Color Coral = new Color32(255, 165, 158, 255);
        private readonly GUIStyle small = Style(13), body = Style(16), digit = Style(27);

        private static GUIStyle Style(int size) => new GUIStyle
        {
            fontSize = size, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter,
            clipping = TextClipping.Clip, wordWrap = false
        };

        internal void Draw(FlightSession f, Camera camera, PilotRosterView roster, int pilotIndex, string radio)
        {
            if (Event.current.type != EventType.Repaint) return;
            var oldMatrix = GUI.matrix;
            var oldColor = GUI.color;
            float scale = Mathf.Clamp(Mathf.Min(Screen.width / 1000f, Screen.height / 620f), .55f, 1.55f);
            float width = Screen.width / scale, height = Screen.height / scale;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            GUI.color = Color.white;
            try
            {
                if (!f.MatchOver)
                {
                    float panelTop = height - (f.HasClinch && f.HasOpponent ? 170f : 119f);
                    if (!f.ChaseDrill)
                        Target(camera, f.NextBuoy, width, height, false, f.BuoyTouchReady,
                            (f.CornerExitAvailable ? "EXIT " : "BUOY ") + (f.NextBuoyIndex+1).ToString("00"), f.DistanceToBuoy, panelTop);
                    if (f.HasOpponent)
                        Target(camera, f.PartnerPosition, width, height, true, f.BackTouchReady,
                            "RIVAL", NumericsVector.Distance(f.Position, f.PartnerPosition), panelTop);
                    var centre = new Vector2(width/2, height/2);
                    Fill(new Rect(centre.x-2, centre.y-2, 4, 4), Panel);
                    Fill(new Rect(centre.x-1, centre.y-1, 2, 2), Color.white);
                }
                Scoreboard(f);
                Telemetry(f, roster, pilotIndex, height);
                if (!string.IsNullOrEmpty(radio))
                {
                    Fill(new Rect(width-322,height-84,306,38), Panel);
                    Label(new Rect(width-318,height-84,62,38), "SECOND", small, Mint);
                    Label(new Rect(width-254,height-84,232,38), radio, body, Color.white);
                }
                Fill(new Rect(width-322,height-43,306,27), Panel);
                Label(new Rect(width-320,height-43,302,27), "V  VIEW     TAB  MAP     ESC  HELP", small, Soft);
                Feedback(f, width, height);
            }
            finally { GUI.matrix = oldMatrix; GUI.color = oldColor; }
        }

        private void Scoreboard(FlightSession f)
        {
            if (!f.MatchActive)
            {
                Fill(new Rect(16,16,208,44), Panel);
                Fill(new Rect(16,16,3,44), Gold);
                Label(new Rect(24,16,132,44), f.ChaseDrill ? "BACK TOUCH DRILL" : "BUOY DRILL", small, Gold);
                Label(new Rect(152,16,64,44), (f.ChaseDrill ? f.BackTouches : f.Score).ToString(), digit, Color.white);
                return;
            }
            Fill(new Rect(16,16,256,63), Panel);
            Fill(new Rect(16,16,80,3), Mint);
            Fill(new Rect(192,16,80,3), Coral);
            Label(new Rect(16,20,80,20), "YOU", small, Mint);
            Label(new Rect(192,20,80,20), "RIVAL", small, Coral);
            Label(new Rect(16,37,80,38), f.PlayerPoints.ToString(), digit, Color.white);
            Label(new Rect(192,37,80,38), f.OpponentPoints.ToString(), digit, Color.white);
            Label(new Rect(96,20,96,20), "MATCH", small, Soft);
            int clock = Mathf.CeilToInt(f.MatchSecondsLeft);
            Label(new Rect(96,38,96,34), $"{clock / 60}:{clock % 60:00}", digit, clock <= 30 ? Gold : Color.white);
        }

        private void Telemetry(FlightSession f, PilotRosterView roster, int pilotIndex, float height)
        {
            float y = height - 115;
            if (f.HasClinch && f.HasOpponent && !f.MatchOver)
            {
                Color tint = f.Clinching ? Mint : f.ClinchReady ? Gold : Soft;
                Fill(new Rect(16,y-50,266,47),Panel);
                Fill(new Rect(16,y-50,3,47),tint);
                Label(new Rect(22,y-49,84,22),"CLINCH",small,tint);
                Label(new Rect(152,y-49,120,22),f.ClinchStatus,small,tint);
                Label(new Rect(19,y-28,260,23),f.ClinchSetupHint,small,Color.white);
            }
            Fill(new Rect(16,y,266,99), Panel);
            roster.DrawPortrait(new Rect(16,y,63,63), pilotIndex);
            Label(new Rect(84,y+3,190,22), Pilots.Get(pilotIndex).Name.ToUpperInvariant(), small, Soft);
            Label(new Rect(81,y+25,63,34), $"{f.Speed*3.6f:0}", digit, Color.white);
            Label(new Rect(143,y+29,39,31), "km/h", small, Soft);
            Label(new Rect(185,y+29,88,31), $"ALT  {f.Position.Y:0} m", small, Soft);
            Color accent = f.Dashing ? Gold : Mint;
            float charge = 1f - Mathf.Clamp01(f.DashCooldown / 6f);
            string status = f.Repelling ? "RECOVERING" : f.Dashing ? "DASHING" :
                f.DashCooldown > 0 ? $"{f.DashCooldown:0.0} s" : "READY";
            Fill(new Rect(31,y+64,236,2), new Color(.28f,.4f,.48f));
            Fill(new Rect(31,y+64,236 * charge,2), accent);
            Label(new Rect(23,y+68,80,26), "G   DASH", small, Soft);
            Label(new Rect(173,y+68,100,26), status, small, accent);
        }

        private void Feedback(FlightSession f, float width, float height)
        {
            if (f.MatchOver)
            {
                string result = f.PlayerPoints == f.OpponentPoints ? "Draw" : f.PlayerPoints > f.OpponentPoints ? "You win" : "Rival wins";
                var area = new Rect(width/2-154,height/2-98,308,196);
                Fill(area,Panel);
                Label(new Rect(area.x,area.y+6,308,34),result,digit,Color.white);
                Label(new Rect(area.x+8,area.y+44,96,20),"YOU",small,Mint);
                Label(new Rect(area.x+204,area.y+44,96,20),"RIVAL",small,Coral);
                Label(new Rect(area.x+8,area.y+63,96,38),f.PlayerPoints.ToString(),digit,Color.white);
                Label(new Rect(area.x+204,area.y+63,96,38),f.OpponentPoints.ToString(),digit,Color.white);
                Label(new Rect(area.x+104,area.y+67,100,29),"TOTAL",small,Soft);
                ResultRow(area,101,"BUOY",f.PlayerBuoyPoints,f.OpponentBuoyPoints);
                ResultRow(area,126,"BACK",f.PlayerPoints-f.PlayerBuoyPoints,f.OpponentPoints-f.OpponentBuoyPoints);
                Fill(new Rect(area.x+18,area.y+153,272,1),Soft);
                Label(new Rect(area.x,area.y+158,308,33),"R  REMATCH     C  PILOTS     T  DRILLS",small,Mint);
                return;
            }
            if (f.PointKind != PracticePoint.None)
            {
                string point = f.PointKind == PracticePoint.Back ? "BACK TOUCH" :
                    !f.MatchActive && f.NextBuoyIndex == 0 ? "LAP COMPLETE" : "BUOY TOUCH";
                var rect = new Rect(width/2-111,22,222,40);
                Fill(rect,Panel);
                Label(new Rect(rect.x+5,rect.y,42,40),"+1",digit,f.OpponentScored ? Coral : Gold);
                Label(new Rect(rect.x+48,rect.y,169,40),(f.OpponentScored ? "RIVAL   " : "YOU   ") + point,small,Color.white);
            }
            string cue = f.PartnerClinching ? (f.DashCooldown <= 0f ? "MISAKI LOCKED ON   /   G  DASH" : "MISAKI LOCKED ON") :
                f.CornerExitFlash > 0 ? "CLEAN EXIT" : f.CornerExitAvailable ?
                (f.CornerExitReady ? "F   CORNER EXIT" : "TURN TOWARD NEXT BUOY") :
                f.RepelAge < 3f ? f.RecoveryCue() : null;
            if (string.IsNullOrEmpty(cue)) return;
            float span = f.PartnerClinching ? 310 : 258;
            var banner = new Rect((width-span)*.5f,height*.70f,span,34);
            Fill(banner,Panel);
            Label(banner,cue,body,f.PartnerClinching ? Coral : f.CornerExitAvailable || f.CornerExitFlash > 0 ? Mint : Color.white);
            if (f.CornerExitAvailable)
                Fill(new Rect(banner.x,banner.yMax-2,banner.width*Mathf.Clamp01(f.CornerExitTimeLeft/.85f),2),Mint);
        }

        private void ResultRow(Rect area, float offset, string label, int yours, int rivals)
        {
            Label(new Rect(area.x+8,area.y+offset,96,24),yours.ToString(),body,Color.white);
            Label(new Rect(area.x+104,area.y+offset,100,24),label,small,Soft);
            Label(new Rect(area.x+204,area.y+offset,96,24),rivals.ToString(),body,Color.white);
        }

        private void Target(Camera camera, NumericsVector point, float width, float height, bool rival,
            bool ready, string name, float distance, float panelTop)
        {
            Vector3 v = camera.WorldToViewportPoint(new Vector3(point.X,point.Y,point.Z));
            Vector2 centre = new Vector2(width*.5f,height*.5f);
            var ray = new Vector2((v.x-.5f)*width,(.5f-v.y)*height);
            if (v.z <= 0) ray = ray.sqrMagnitude > .01f ? -ray : Vector2.down;
            float edge = Mathf.Max(Mathf.Abs(ray.x)/Mathf.Max(1f,centre.x-78), Mathf.Abs(ray.y)/Mathf.Max(1f,centre.y-111));
            bool clipped = edge > 1f || v.z <= 0;
            var p = centre + (clipped ? ray / Mathf.Max(.0001f,edge) : ray);
            Color tint = ready ? Mint : rival ? Coral : Gold;
            if (clipped)
            {
                Vector2 dir = ray.normalized;
                var across = new Vector2(-dir.y,dir.x);
                Segment(p-dir*9+across*5,p,tint);
                Segment(p,p-dir*9-across*5,tint);
            }
            else if (rival)
            {
                const float r=8;
                Segment(p+Vector2.up*r,p+Vector2.right*r,tint);
                Segment(p+Vector2.right*r,p+Vector2.down*r,tint);
                Segment(p+Vector2.down*r,p+Vector2.left*r,tint);
                Segment(p+Vector2.left*r,p+Vector2.up*r,tint);
            }
            else
            {
                for(int sx=-1;sx<=1;sx+=2)
                for(int sy=-1;sy<=1;sy+=2)
                {
                    var corner = p + new Vector2(sx*9,sy*9);
                    Segment(corner,corner - new Vector2(sx*5,0),tint);
                    Segment(corner,corner - new Vector2(0,sy*5),tint);
                }
            }
            var tag = new Rect(p.x-70,p.y + (rival ? 14 : -38),140,23);
            if (tag.xMin < 286 && tag.yMax > panelTop) tag.y = Mathf.Min(p.y - 38,panelTop - tag.height);
            if (tag.xMax > width - 326 && tag.yMax > height - 88) tag.y = p.y - 38;
            if (tag.xMin < 276 && tag.yMin < 83) tag.y = Mathf.Max(p.y + 14, 83);
            Fill(tag,Panel);
            Fill(new Rect(tag.x,tag.y,2,23),tint);
            Label(tag, ready ? rival ? "F   TOUCH BACK" : "F   TOUCH BUOY" : $"{name}   {distance:0} m",small,tint);
        }

        private static void Segment(Vector2 a, Vector2 b, Color tint)
        {
            var old=GUI.matrix;
            var d=b-a;
            // Rotate in HUD coordinates before applying the resolution scale.
            GUI.matrix = old * Matrix4x4.TRS(new Vector3(a.x,a.y,0),
                Quaternion.AngleAxis(Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg,Vector3.forward), Vector3.one);
            Fill(new Rect(-1,-2,d.magnitude+2,4),Panel);
            Fill(new Rect(0,-1,d.magnitude,2),tint);
            GUI.matrix=old;
        }
        private static void Fill(Rect rect,Color color)
        {
            GUI.color=color;
            GUI.DrawTexture(rect,Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
        private static void Label(Rect rect,string text,GUIStyle style,Color color)
        {
            style.normal.textColor=color;
            GUI.Label(rect,text,style);
        }
    }
}
