namespace AirportSimulator.Core;

/// <summary>
/// Receives simulation events in simulated-time order. The engine only
/// reports events; presentation (console output, pacing, logging) is up
/// to the implementation.
/// </summary>
public interface ISimulationObserver
{
    void OnEvent(SimulationEvent simulationEvent);
}

/// <summary>Observer that ignores every event, used when nobody is listening.</summary>
public sealed class NullSimulationObserver : ISimulationObserver
{
    public static readonly NullSimulationObserver Instance = new NullSimulationObserver();

    private NullSimulationObserver() { }

    public void OnEvent(SimulationEvent simulationEvent) { }
}
