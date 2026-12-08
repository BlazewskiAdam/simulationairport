namespace AirportSimulator.Core;

/// <summary>
/// Receives notifications about what happens during a simulation epoch.
/// The engine only reports events; presentation (console output, delays,
/// logging) is up to the implementation.
/// </summary>
public interface ISimulationObserver
{
    void PlaneBoarding(Plane plane);
    void PlaneDeparted(Plane plane);
    void PlaneLanded(Plane plane);
    void FlightDelayed(Plane plane, int delayMinutes);
    void FlightCanceled(Plane plane, string reason);

    /// <param name="status">"Ready", "Delayed" or "Canceled".</param>
    void FlightFinished(Plane plane, string status);
}

/// <summary>Observer that ignores every event, used when nobody is listening.</summary>
public sealed class NullSimulationObserver : ISimulationObserver
{
    public static readonly NullSimulationObserver Instance = new NullSimulationObserver();

    private NullSimulationObserver() { }

    public void PlaneBoarding(Plane plane) { }
    public void PlaneDeparted(Plane plane) { }
    public void PlaneLanded(Plane plane) { }
    public void FlightDelayed(Plane plane, int delayMinutes) { }
    public void FlightCanceled(Plane plane, string reason) { }
    public void FlightFinished(Plane plane, string status) { }
}
