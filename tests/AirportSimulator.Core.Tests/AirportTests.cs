using System.Linq;

namespace AirportSimulator.Core.Tests;

public class AirportTests
{
    private static Airport CreateAirport(int ticketPrice = 100, ISimulationObserver observer = null, params int[] draws) =>
        new Airport(ticketPrice, new Plane(true, null), new SecurityWorker("S"), new CheckInWorker("C"),
            observer, new ScriptedRandom(draws));

    [Fact]
    public void Fleet_is_limited_to_MaxPlanes()
    {
        var airport = CreateAirport();
        airport.Planes.Clear();

        for (int i = 0; i < Airport.MaxPlanes; i++)
            Assert.True(airport.TryAddPlane());

        Assert.False(airport.TryAddPlane());
        Assert.Equal(Airport.MaxPlanes, airport.Planes.Count);
    }

    [Fact]
    public void Hiring_adds_employees_of_the_requested_role()
    {
        var airport = CreateAirport(draws: new[] { 0, 1, 2, 3, 4 });
        airport.Employees.Clear();

        airport.HireEmployees(EmployeeRole.Security, 2);
        airport.HireEmployees(EmployeeRole.CheckIn, 3);

        Assert.Equal(2, airport.Employees.OfType<SecurityWorker>().Count());
        Assert.Equal(3, airport.Employees.OfType<CheckInWorker>().Count());
    }

    [Fact]
    public void Completed_flight_earns_ticket_income()
    {
        var observer = new RecordingObserver();
        var airport = CreateAirport(100, observer, Draws.AnyName, Draws.NotCanceled, Draws.NotDelayed);
        airport.Planes.Clear();
        airport.TryAddPlane();

        airport.RunEpoch();

        var plane = airport.Planes.Single();
        Assert.Equal(1, plane.FlightsTotal);
        Assert.Equal(0, plane.FlightsDelayed);
        Assert.Equal(124, plane.PassengersTotal);
        Assert.Equal(124 * 100, plane.IncomeTotal);
        Assert.NotNull(plane.AssignedPilot);
        Assert.Equal(new[] { "Boarding", "Departed", "Landed", "Finished Ready" }, observer.Events);
    }

    [Fact]
    public void Delayed_flight_still_flies_and_earns_income()
    {
        var observer = new RecordingObserver();
        var airport = CreateAirport(100, observer, Draws.AnyName, Draws.NotCanceled, Draws.Delayed);
        airport.Planes.Clear();
        airport.TryAddPlane();

        airport.RunEpoch();

        var plane = airport.Planes.Single();
        Assert.Equal(1, plane.FlightsTotal);
        Assert.Equal(1, plane.FlightsDelayed);
        Assert.Equal(124 * 100, plane.IncomeTotal);
        Assert.Equal(new[] { "Boarding", "Delayed 30", "Departed", "Landed", "Finished Delayed" }, observer.Events);
    }

    [Fact]
    public void Canceled_flight_earns_nothing()
    {
        var observer = new RecordingObserver();
        var airport = CreateAirport(100, observer, Draws.AnyName, Draws.Canceled, Draws.Weather);
        airport.Planes.Clear();
        airport.TryAddPlane();

        airport.RunEpoch();

        var plane = airport.Planes.Single();
        Assert.Equal(0, plane.FlightsTotal);
        Assert.Equal(1, plane.FlightsCanceled);
        Assert.Equal(0, plane.IncomeTotal);
        Assert.Equal(new[] { "Boarding", "Canceled", "Finished Canceled" }, observer.Events);
    }

    [Fact]
    public void Simulation_runs_one_flight_per_plane_per_epoch()
    {
        // 2 planes x 3 epochs, every flight completes.
        var draws = Enumerable.Repeat(new[] { Draws.AnyName, Draws.NotCanceled, Draws.NotDelayed }, 6)
            .SelectMany(d => d).ToArray();
        var airport = CreateAirport(100, null, draws);
        airport.Planes.Clear();
        airport.TryAddPlane();
        airport.TryAddPlane();

        airport.RunSimulation(epochs: 3);

        Assert.All(airport.Planes, p => Assert.Equal(3, p.FlightsTotal));
    }

    [Fact]
    public void Constructor_adds_the_initial_plane_and_staff()
    {
        var plane = new Plane(true, null);
        var security = new SecurityWorker("S");
        var checkIn = new CheckInWorker("C");

        var airport = new Airport(100, plane, security, checkIn);

        Assert.Equal(new[] { plane }, airport.Planes);
        Assert.Equal(new Employee[] { security, checkIn }, airport.Employees);
    }

    [Fact]
    public void Every_flight_is_recorded_with_its_status()
    {
        var draws = new[]
        {
            Draws.AnyName, Draws.NotCanceled, Draws.NotDelayed,
            Draws.AnyName, Draws.NotCanceled, Draws.Delayed,
            Draws.AnyName, Draws.Canceled, Draws.Weather,
        };
        var airport = CreateAirport(100, null, draws);
        airport.Planes.Clear();
        airport.TryAddPlane();

        airport.RunSimulation(epochs: 3);

        Assert.Equal(new[] { "Ready", "Delayed", "Canceled" }, airport.Flights.Select(f => f.Status));
        Assert.Contains("weather", airport.Flights[2].CancelReason);
    }
}
