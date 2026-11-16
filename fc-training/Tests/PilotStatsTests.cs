using System;
using System.Numerics;
using FC.Core;

internal static partial class Program
{
    private static void PilotPerformance()
    {
        var corner = new float[Pilots.Count];
        for (int i = 0; i < Pilots.Count; i++)
        {
            var profile = Pilots.Get(i);
            var flight = new FlightSession();
            flight.SelectPilot(i);
            Advance(flight, new FlightInput { Throttle = 1 }, 60);
            Check(Math.Abs(flight.CruiseSpeed - profile.Acceleration) < .02f, $"{profile.Key} start");
            Advance(flight, new FlightInput { Throttle = 1 }, 300);
            Check(Math.Abs(flight.Speed - profile.TopSpeed) < .02f, $"{profile.Key} level speed");
            flight.Step(new FlightInput { YawDelta = 90 }, Frame);
            Advance(flight, default, 3);
            corner[i] = Vector3.Dot(Vector3.Normalize(flight.Velocity), flight.Forward);

            flight.StartMatch();
            var opponent = Pilots.Get((i + 1) % Pilots.Count);
            Advance(flight, default, 60);
            Check(Math.Abs(flight.PartnerCruiseSpeed - opponent.Acceleration) < .02f, $"{opponent.Key} AI start");

            var racer = new FlightPartner { Pilot = profile };
            var guide = new MatchOpponent();
            guide.Reset();
            racer.ResetMatch(new Vector3(0,100,0), Vector3.UnitZ);
            for (int step = 0; step < 360; step++)
                racer.FlyMatch(guide, new Vector3(400,100,0), Vector3.UnitZ, Vector3.Zero,
                    new Vector3(0,100,500), 0, Frame);
            Check(Math.Abs(racer.Velocity.Length() - profile.TopSpeed) < .02f, $"{profile.Key} AI level speed");
        }
        Check(corner[1] > corner[0] && corner[0] > corner[2] && corner[2] > corner[3],
            "Fighter, all-rounder and speeder cornering order");
    }
}
