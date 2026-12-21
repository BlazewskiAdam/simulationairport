using System.Collections.Generic;
using System.Linq;

namespace AirportSimulator.Core.Tests;

public class FlightTests
{
    private static List<Plane> Planes(int count) =>
        Enumerable.Range(0, count).Select(_ => new Plane(true, null)).ToList();

    private static List<Employee> Staff(int checkIn, int security) =>
        Enumerable.Range(0, checkIn).Select(_ => (Employee)new CheckInWorker("C"))
            .Concat(Enumerable.Range(0, security).Select(_ => (Employee)new SecurityWorker("S")))
            .ToList();

    private static string Schedule(List<Plane> planes, List<Employee> staff, params int[] draws)
    {
        var flight = new Flight(planes[0], new ScriptedRandom(draws));
        flight.Schedule(planes, staff);
        return flight.Status;
    }

    [Theory]
    [InlineData(0, "Canceled")]
    [InlineData(14, "Canceled")]
    public void Cancel_roll_below_15_cancels_the_flight(int cancelRoll, string expected)
    {
        Assert.Equal(expected, Schedule(Planes(1), Staff(2, 1), cancelRoll));
    }

    [Fact]
    public void Canceled_flight_does_not_roll_for_delay()
    {
        // ScriptedRandom throws if a second draw is made.
        Assert.Equal("Canceled", Schedule(Planes(1), Staff(2, 1), 0));
    }

    [Theory]
    // Fully staffed (2 check-in and 1 security per plane): 20% delay chance.
    [InlineData(1, 2, 1, 19, "Delayed")]
    [InlineData(1, 2, 1, 20, "Ready")]
    // No staff for one plane: 20 + 2*10 + 1*10 = 50%.
    [InlineData(1, 0, 0, 49, "Delayed")]
    [InlineData(1, 0, 0, 50, "Ready")]
    // Five planes, no staff: 170% is capped at 70%.
    [InlineData(5, 0, 0, 69, "Delayed")]
    [InlineData(5, 0, 0, 70, "Ready")]
    // Heavily overstaffed: the chance never goes below 5%.
    [InlineData(1, 10, 10, 4, "Delayed")]
    [InlineData(1, 10, 10, 5, "Ready")]
    public void Delay_chance_depends_on_staffing(int planes, int checkIn, int security, int delayRoll, string expected)
    {
        Assert.Equal(expected, Schedule(Planes(planes), Staff(checkIn, security), Draws.NotCanceled, delayRoll));
    }

    [Fact]
    public void Delayed_flight_is_late_by_30_minutes_and_ready_flight_is_on_time()
    {
        var planes = Planes(1);
        var delayed = new Flight(planes[0], new ScriptedRandom(Draws.NotCanceled, Draws.Delayed));
        var ready = new Flight(planes[0], new ScriptedRandom(Draws.NotCanceled, Draws.NotDelayed));

        delayed.Schedule(planes, Staff(2, 1));
        ready.Schedule(planes, Staff(2, 1));

        Assert.Equal(30, delayed.DelayMinutes);
        Assert.Equal(0, ready.DelayMinutes);
    }

    [Fact]
    public void Weather_cancellation_leaves_the_plane_operational()
    {
        var plane = new Plane(true, null);
        var flight = new Flight(plane, new ScriptedRandom(Draws.Weather));

        string reason = flight.DrawCancelReason();

        Assert.Contains("weather", reason);
        Assert.True(plane.IsOperational);
    }

    [Fact]
    public void Technical_failure_marks_the_plane_as_broken()
    {
        var plane = new Plane(true, null);
        var flight = new Flight(plane, new ScriptedRandom(Draws.TechnicalFailure));

        string reason = flight.DrawCancelReason();

        Assert.Contains("technical failure", reason);
        Assert.False(plane.IsOperational);
    }
}
