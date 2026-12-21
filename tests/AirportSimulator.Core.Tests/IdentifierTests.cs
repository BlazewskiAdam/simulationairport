using System.Linq;

namespace AirportSimulator.Core.Tests;

public class IdentifierTests
{
    [Fact]
    public void Every_flight_gets_its_own_number()
    {
        var plane = new Plane(true, null);

        var numbers = Enumerable.Range(0, 3).Select(_ => new Flight(plane).FlightNumber).ToList();

        Assert.Equal(3, numbers.Distinct().Count());
        Assert.All(numbers, n => Assert.Matches(@"^FL\d+$", n));
    }

    [Fact]
    public void Every_employee_gets_its_own_id()
    {
        Employee[] staff = { new SecurityWorker("A"), new CheckInWorker("B"), new Pilot("C") };

        Assert.Equal(3, staff.Select(e => e.EmployeeId).Distinct().Count());
        Assert.All(staff, e => Assert.Matches(@"^AW\d+$", e.EmployeeId));
    }

    [Fact]
    public void Generated_passengers_have_unique_ids()
    {
        var flight = new Flight(new Plane(true, null));

        flight.GeneratePassengers(3, "Guest");

        Assert.Equal(3, flight.Passengers.Select(p => p.PassengerId).Distinct().Count());
    }
}
