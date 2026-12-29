using System;
using System.Linq;

namespace AirportSimulator.Core.Tests;

public class SeedTests
{
    private static (Airport Airport, RecordingObserver Observer) Run(int seed)
    {
        var observer = new RecordingObserver();
        var airport = new Airport(120, null, null, null, observer, new Random(seed));
        airport.TryAddPlane();
        airport.TryAddPlane();
        airport.TryAddPlane();
        airport.HireEmployees(EmployeeRole.CheckIn, 3);
        airport.HireEmployees(EmployeeRole.Security, 2);
        airport.RunSimulation();
        return (airport, observer);
    }

    private static string Summary(Airport airport) => string.Join(";", airport.Planes.Select(p =>
        $"{p.AssignedPilot.Name},{p.FlightsTotal},{p.FlightsDelayed},{p.FlightsCanceled},{p.RepairsTotal},{p.IncomeTotal}"))
        + $";budget={airport.Budget}";

    private static string[] Timeline(RecordingObserver observer, Airport airport) => observer.All
        .Select(e => $"{e.Time} {e.Kind} {(e.Plane == null ? "-" : airport.Planes.IndexOf(e.Plane).ToString())} {e.Detail}")
        .ToArray();

    [Fact]
    public void Same_seed_gives_the_same_results_and_event_timeline()
    {
        var (first, firstLog) = Run(seed: 42);
        var (second, secondLog) = Run(seed: 42);

        Assert.Equal(Summary(first), Summary(second));
        Assert.Equal(Timeline(firstLog, first), Timeline(secondLog, second));
    }

    [Fact]
    public void Different_seeds_give_different_runs()
    {
        // Over 15 epochs with 3 planes, two seeds practically never produce identical timelines.
        var (first, firstLog) = Run(seed: 1);
        var (second, secondLog) = Run(seed: 2);

        Assert.NotEqual(Timeline(firstLog, first), Timeline(secondLog, second));
    }
}
