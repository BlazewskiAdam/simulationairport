using System.Collections.Generic;
using System.Linq;

namespace AirportSimulator.Core.Tests;

/// <summary>Records every simulation event in the order it was delivered.</summary>
internal sealed class RecordingObserver : ISimulationObserver
{
    public List<SimulationEvent> All { get; } = new List<SimulationEvent>();

    /// <summary>Flight events as short strings, without epoch markers.</summary>
    public List<string> Events => All
        .Where(e => e.Kind != SimulationEventKind.EpochStarted)
        .Select(Describe)
        .ToList();

    public void OnEvent(SimulationEvent simulationEvent) => All.Add(simulationEvent);

    private static string Describe(SimulationEvent e) => e.Kind switch
    {
        SimulationEventKind.Boarding => "Boarding",
        SimulationEventKind.Departed => "Departed",
        SimulationEventKind.Landed => "Landed",
        SimulationEventKind.Delayed => $"Delayed {e.Flight.DelayMinutes}",
        SimulationEventKind.Canceled => "Canceled",
        SimulationEventKind.FlightFinished => $"Finished {e.Detail}",
        _ => e.Kind.ToString(),
    };
}
