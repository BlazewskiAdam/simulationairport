using System.Threading;

namespace AirportSimulator.Core;

public class Plane
{
    private static int lastPlaneNumber;

    public string PlaneId { get; }
    public bool IsOperational { get; set; }
    public Pilot AssignedPilot { get; set; }

    public int FlightsTotal { get; set; }
    public int FlightsDelayed { get; set; }
    public int FlightsCanceled { get; set; }
    public int PassengersTotal { get; set; }
    public int IncomeTotal { get; set; }
    public int RepairsTotal { get; set; }

    public Plane(bool isOperational, Pilot assignedPilot)
    {
        PlaneId = "PLEU-" + Interlocked.Increment(ref lastPlaneNumber);
        IsOperational = isOperational;
        AssignedPilot = assignedPilot;
    }
}
