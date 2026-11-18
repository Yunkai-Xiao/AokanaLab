using System;

namespace FC.Core
{
    public sealed class Pilot
    {
        public string Key { get; }
        public string Name { get; }
        public string JapaneseName { get; }
        public int AccentRgb { get; }
        public int ContrailRgb { get; }
        public string Style { get; }
        public bool HasClinch => Key == "misaki";
        public float Acceleration { get; } // metres per second squared
        public float TopSpeed { get; } // level flight, metres per second
        public float Agility { get; }

        internal Pilot(string key, string name, string japaneseName, int accentRgb, int contrailRgb,
            string style, float acceleration, float topSpeed, float agility)
        {
            Key = key;
            Name = name;
            JapaneseName = japaneseName;
            AccentRgb = accentRgb;
            ContrailRgb = contrailRgb;
            Style = style;
            Acceleration = acceleration;
            TopSpeed = topSpeed;
            Agility = agility;
        }
    }

    public static class Pilots
    {
        // This order also defines the four portrait atlas cells, left-to-right then top-to-bottom.
        private static readonly Pilot[] Roster =
        {
            new Pilot("asuka", "Asuka Kurashina", "倉科 明日香", 0xEF7480, 0xEF549D, "All-rounder", 8f, FlightSession.MaxSpeed, 1f),
            new Pilot("misaki", "Misaki Tobisawa", "鳶沢 みさき", 0xDEC74B, 0xFFD741, "Fighter", 10f, 21.5f, 1.24f),
            new Pilot("mashiro", "Mashiro Arisaka", "有坂 真白", 0xEDB656, 0x57E3DF, "Speeder", 7f, 26f, .91f),
            new Pilot("rika", "Rika Ichinose", "市ノ瀬 莉佳", 0xBB8BCD, 0xA0ECF6, "Speeder", 6f, 28f, .80f)
        };

        public static int Count => Roster.Length;
        public static Pilot Get(int index) => Roster[index];

        public static int IndexOf(string key)
        {
            for (int i = 0; i < Roster.Length; i++)
                if (string.Equals(Roster[i].Key, key, StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }
    }
}
