using System;
using System.Threading;
using AirportSimulator.Core;

namespace AirportSimulator.Cli;

/// <summary>
/// Prints simulation events with their simulated time. Between events it
/// waits in proportion to the simulated time that passed, so the log plays
/// back like a timetable; with zero <c>millisecondsPerSimulatedMinute</c>
/// it prints everything at once.
/// </summary>
public class ConsoleSimulationObserver : ISimulationObserver
{
    /// <summary>Simulated clock time at <see cref="TimeSpan.Zero"/>: day 1, 06:00.</summary>
    private static readonly TimeSpan DayStart = TimeSpan.FromHours(6);

    private readonly int millisecondsPerSimulatedMinute;
    private TimeSpan? lastEventTime;

    public ConsoleSimulationObserver(int millisecondsPerSimulatedMinute = 10)
    {
        this.millisecondsPerSimulatedMinute = millisecondsPerSimulatedMinute;
    }

    public void OnEvent(SimulationEvent e)
    {
        WaitUntil(e.Time);

        string stamp = $"[{FormatTime(e.Time)}]";
        string plane = e.Plane?.PlaneId;
        string message = e.Kind switch
        {
            SimulationEventKind.EpochStarted => $"\n--- Epoch {e.Detail} ---",
            SimulationEventKind.Boarding => $"{stamp} Plane {plane}: passengers are boarding.",
            SimulationEventKind.Delayed => $"{stamp} Plane {plane}: flight delayed by {e.Flight.DelayMinutes} minutes.",
            SimulationEventKind.Departed => $"{stamp} Plane {plane}: departed.",
            SimulationEventKind.Landed => $"{stamp} Plane {plane}: landed.",
            SimulationEventKind.Canceled => $"{stamp} Plane {plane}: flight canceled, reason: {e.Detail}",
            SimulationEventKind.FlightFinished => $"{stamp} Plane {plane}: flight status {StatusLabel(e.Detail)}",
            _ => $"{stamp} {e.Kind}",
        };
        Console.WriteLine(message);
    }

    /// <summary>Formats simulated time as "Day 1 06:00".</summary>
    public static string FormatTime(TimeSpan time)
    {
        var clock = DayStart + time;
        return $"Day {clock.Days + 1} {clock:hh\\:mm}";
    }

    private static string StatusLabel(string status) => status switch
    {
        "Canceled" => "CANCELED",
        "Delayed" => "DELAYED",
        _ => "COMPLETED",
    };

    private void WaitUntil(TimeSpan time)
    {
        if (lastEventTime is TimeSpan last && time > last && millisecondsPerSimulatedMinute > 0)
        {
            double minutes = (time - last).TotalMinutes;
            Thread.Sleep((int)Math.Min(minutes * millisecondsPerSimulatedMinute, 2000));
        }
        lastEventTime = time;
    }
}
