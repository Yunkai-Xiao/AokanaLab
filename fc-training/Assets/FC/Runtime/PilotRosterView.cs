using System;
using FC.Core;
using UnityEngine;

namespace FC.UnityClient
{
    internal sealed class PilotRosterView
    {
        private readonly Texture2D portraits = Resources.Load<Texture2D>("PilotPortraits");
        private readonly Texture2D coast = Resources.Load<Texture2D>("CoastalKeyArt");
        internal int Highlight { get; set; }

        internal void Draw(Action launch, Action watch, bool inFlight)
        {
            float scale = Mathf.Min(Screen.width / 1080f, Screen.height / 650f);
            var oldMatrix = GUI.matrix;
            Color oldColor = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), coast, ScaleMode.ScaleAndCrop);
            Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(.025f, .10f, .18f, .76f));
            Vector2 origin = new Vector2((Screen.width - 1080 * scale) / 2, (Screen.height - 650 * scale) / 2);
            GUI.matrix = Matrix4x4.TRS(origin, Quaternion.identity, new Vector3(scale, scale, 1));
            var heading = new GUIStyle(GUI.skin.label) { fontSize = 38, fontStyle = FontStyle.Bold };
            var name = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold };
            var detail = new GUIStyle(GUI.skin.label) { fontSize = 16 };
            GUI.Label(new Rect(44, 48, 850, 60), "Select your pilot", heading);
            GUI.Label(new Rect(46, 116, 800, 32), inFlight ? "Coastal course" : "Coastal match", detail);
            for (int i = 0; i < Pilots.Count; i++)
            {
                var card = new Rect(44 + i * 252, 164, 238, 336);
                var data = Pilots.Get(i);
                Fill(card, Highlight == i ? Accent(data) : new Color(.09f, .19f, .26f));
                DrawPortrait(new Rect(card.x + 3, card.y + 3, 232, 232), i);
                Fill(new Rect(card.x + 3, card.y + 235, 232, 98), new Color(.045f, .12f, .20f));
                GUI.Label(new Rect(card.x + 12, card.y + 239, 216, 32), data.Name, name);
                GUI.Label(new Rect(card.x + 12, card.y + 270, 216, 26),
                    data.HasClinch ? data.Style + "   ·   Clinch [X]" : data.Style, detail);
                GUI.Label(new Rect(card.x + 12, card.y + 297, 216, 28),
                    $"Accel {data.Acceleration:0} m/s²   Top {data.TopSpeed*3.6f:0} km/h", detail);
                if (GUI.Button(card, GUIContent.none, GUIStyle.none)) Highlight = i;
            }
            GUI.Label(new Rect(44, 523, 550, 38), "1–4 or arrow keys to select   ·   Enter to fly", detail);
            if (Pilots.Get(Highlight).HasClinch)
                GUI.Label(new Rect(44, 578, 970, 34),
                    "Clinch   ·   Fly close alongside your rival, match her heading, then press X to turn inverted.", detail);
            if (GUI.Button(new Rect(594, 516, 194, 52), "Watch match  [O]")) watch();
            if (GUI.Button(new Rect(804, 516, 235, 52), inFlight ? "Fly as pilot" : "Start match")) launch();
            GUI.matrix = oldMatrix;
            GUI.color = oldColor;
        }

        internal void DrawPortrait(Rect rect, int index)
        {
            GUI.DrawTextureWithTexCoords(rect, portraits,
                new Rect((index % 2) * .5f, index < 2 ? .5f : 0, .5f, .5f));
        }

        private static Color Accent(Pilot pilot) => new Color32(
            (byte)(pilot.AccentRgb >> 16), (byte)(pilot.AccentRgb >> 8), (byte)pilot.AccentRgb, 255);

        private static void Fill(Rect rect, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
    }
}
