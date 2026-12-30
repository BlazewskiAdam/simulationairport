using System;

namespace AirportSimulator.Core;

public enum SimulationEventKind
{
    EpochStarted,
    Boarding,
    Delayed,
    Departed,
    Landed,
    Canceled,
    FlightFinished,
}

/// <summary>
/// Something that happens at a point in simulated time.
/// <see cref="Time"/> is measured from the start of the simulation (day 1, 06:00).
/// </summary>
/// <param name="Plane">The plane involved; null for <see cref="SimulationEventKind.EpochStarted"/>.</param>
/// <param name="Flight">The flight involved; null for <see cref="SimulationEventKind.EpochStarted"/>.</param>
/// <param name="Detail">Cancel reason for Canceled, the epoch number for EpochStarted, otherwise null.</param>
public sealed record SimulationEvent(
    TimeSpan Time,
    SimulationEventKind Kind,
    Plane Plane = null,
    Flight Flight = null,
    string Detail = null);
