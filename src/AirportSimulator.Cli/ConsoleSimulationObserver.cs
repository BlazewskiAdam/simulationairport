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
        Console.WriteLine($"Samolot {plane.PlaneId}: pasażerowie wchodzą na pokład.");
        Thread.Sleep(500);
    }

    public void PlaneDeparted(Plane plane)
    {
        Console.WriteLine($"Samolot {plane.PlaneId}: wystartował.");
        Thread.Sleep(500);
    }

    public void PlaneLanded(Plane plane)
    {
        Console.WriteLine($"Samolot {plane.PlaneId}: wylądował.");
        Thread.Sleep(500);
    }

    public void FlightDelayed(Plane plane, int delayMinutes)
    {
        Console.WriteLine($"Lot opozniony {delayMinutes} minut");
        Thread.Sleep(1000);
    }

    public void FlightCanceled(Plane plane, string reason)
    {
        Console.WriteLine($"Samolot {plane.PlaneId}: lot anulowany, powód: {reason}");
        Thread.Sleep(500);
    }

    public void FlightFinished(Plane plane, string status)
    {
        string label = status switch
        {
            "Canceled" => "ANULOWANY",
            "Delayed" => "OPÓŹNIONY",
            _ => "WYKONANY",
        };
        Console.WriteLine($"Status lotu: {label}");
        Console.WriteLine(new string('=', 40));
        Thread.Sleep(800);
        Console.WriteLine();
    }
}
