using System;
using System.Threading;
using AirportSimulator.Core;

namespace AirportSimulator.Cli;

/// <summary>
/// Prints simulation events to the console with short pauses,
/// so the user can follow each flight as it happens.
/// </summary>
public class ConsoleSimulationObserver : ISimulationObserver
{
    public void PlaneBoarding(Plane plane)
    {
        Console.WriteLine($"Plane {plane.PlaneId}: passengers are boarding.");
        Thread.Sleep(500);
    }

    public void PlaneDeparted(Plane plane)
    {
        Console.WriteLine($"Plane {plane.PlaneId}: departed.");
        Thread.Sleep(500);
    }

    public void PlaneLanded(Plane plane)
    {
        Console.WriteLine($"Plane {plane.PlaneId}: landed.");
        Thread.Sleep(500);
    }

    public void FlightDelayed(Plane plane, int delayMinutes)
    {
        Console.WriteLine($"Flight delayed by {delayMinutes} minutes.");
        Thread.Sleep(1000);
    }

    public void FlightCanceled(Plane plane, string reason)
    {
        Console.WriteLine($"Plane {plane.PlaneId}: flight canceled, reason: {reason}");
        Thread.Sleep(500);
    }

    public void FlightFinished(Plane plane, string status)
    {
        string label = status switch
        {
            "Canceled" => "CANCELED",
            "Delayed" => "DELAYED",
            _ => "COMPLETED",
        };
        Console.WriteLine($"Flight status: {label}");
        Console.WriteLine(new string('=', 40));
        Thread.Sleep(800);
        Console.WriteLine();
    }
}
