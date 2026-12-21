using System.Collections.Generic;

namespace AirportSimulator.Core.Tests;

/// <summary>Records simulation events as short strings, in order.</summary>
internal sealed class RecordingObserver : ISimulationObserver
{
    public List<string> Events { get; } = new List<string>();

    public void PlaneBoarding(Plane plane) => Events.Add("Boarding");
    public void PlaneDeparted(Plane plane) => Events.Add("Departed");
    public void PlaneLanded(Plane plane) => Events.Add("Landed");
    public void FlightDelayed(Plane plane, int delayMinutes) => Events.Add($"Delayed {delayMinutes}");
    public void FlightCanceled(Plane plane, string reason) => Events.Add("Canceled");
    public void FlightFinished(Plane plane, string status) => Events.Add($"Finished {status}");
}
