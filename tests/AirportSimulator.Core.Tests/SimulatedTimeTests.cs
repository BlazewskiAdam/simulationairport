using System;
using System.Linq;

namespace AirportSimulator.Core.Tests;

public class SimulatedTimeTests
{
    private static readonly int[] CompletedFlight = { Draws.AnyName, Draws.NotCanceled, Draws.NotDelayed };
    private static readonly int[] DelayedFlight = { Draws.AnyName, Draws.NotCanceled, Draws.Delayed };
    private static readonly int[] CanceledFlight = { Draws.AnyName, Draws.Canceled, Draws.Weather };

    private static (Airport Airport, RecordingObserver Observer) AirportWithPlanes(int planes, params int[][] flights)
    {
        var observer = new RecordingObserver();
        var airport = new Airport(100, null, null, null, observer, new ScriptedRandom(flights.SelectMany(f => f).ToArray()));
        for (int i = 0; i < planes; i++) airport.TryAddPlane();
        return (airport, observer);
    }

    private static int Minutes(SimulationEvent e) => (int)e.Time.TotalMinutes;

    [Fact]
    public void Completed_flight_boards_departs_after_30_minutes_and_lands_an_hour_later()
    {
        var (airport, observer) = AirportWithPlanes(1, CompletedFlight);

        airport.RunEpoch();

        var times = observer.All.Where(e => e.Plane != null).ToDictionary(e => e.Kind, Minutes);
        Assert.Equal(0, times[SimulationEventKind.Boarding]);
        Assert.Equal(30, times[SimulationEventKind.Departed]);
        Assert.Equal(90, times[SimulationEventKind.Landed]);
        Assert.Equal(90, times[SimulationEventKind.FlightFinished]);
    }

    [Fact]
    public void Delay_moves_departure_and_landing_by_the_delay()
    {
        var (airport, observer) = AirportWithPlanes(1, DelayedFlight);

        airport.RunEpoch();

        var times = observer.All.Where(e => e.Plane != null).ToDictionary(e => e.Kind, Minutes);
        Assert.Equal(30, times[SimulationEventKind.Delayed]);
        Assert.Equal(60, times[SimulationEventKind.Departed]);
        Assert.Equal(120, times[SimulationEventKind.Landed]);
    }

    [Fact]
    public void Cancellation_is_announced_20_minutes_after_boarding_starts()
    {
        var (airport, observer) = AirportWithPlanes(1, CanceledFlight);

        airport.RunEpoch();

        Assert.Equal(20, Minutes(observer.All.Single(e => e.Kind == SimulationEventKind.Canceled)));
    }

    [Fact]
    public void Flights_of_different_planes_interleave_in_time_order()
    {
        var (airport, observer) = AirportWithPlanes(2, CompletedFlight, CompletedFlight);
        string first = airport.Planes[0].PlaneId, second = airport.Planes[1].PlaneId;

        airport.RunEpoch();

        var log = observer.All.Where(e => e.Plane != null)
            .Select(e => $"{Minutes(e)} {(e.Plane.PlaneId == first ? "A" : "B")} {e.Kind}").ToList();
        Assert.Equal(new[]
        {
            "0 A Boarding",
            "15 B Boarding",
            "30 A Departed",
            "45 B Departed",
            "90 A Landed",
            "90 A FlightFinished",
            "105 B Landed",
            "105 B FlightFinished",
        }, log);
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Events_are_delivered_in_non_decreasing_time()
    {
        var (airport, observer) = AirportWithPlanes(3, DelayedFlight, CanceledFlight, CompletedFlight);

        airport.RunEpoch();

        var times = observer.All.Select(e => e.Time).ToList();
        Assert.Equal(times.OrderBy(t => t), times);
    }

    [Fact]
    public void Each_epoch_starts_three_hours_after_the_previous_one()
    {
        var (airport, observer) = AirportWithPlanes(1, CompletedFlight, CompletedFlight);

        airport.RunSimulation(epochs: 2);

        var starts = observer.All.Where(e => e.Kind == SimulationEventKind.EpochStarted).ToList();
        Assert.Equal(new[] { "1", "2" }, starts.Select(e => e.Detail));
        Assert.Equal(new[] { TimeSpan.Zero, Airport.EpochLength }, starts.Select(e => e.Time));
        Assert.Equal(2 * Airport.EpochLength, airport.Clock);
    }

    [Fact]
    public void A_full_fleet_with_delays_fits_in_one_epoch()
    {
        var flights = Enumerable.Repeat(DelayedFlight, Airport.MaxPlanes).ToArray();
        var (airport, observer) = AirportWithPlanes(Airport.MaxPlanes, flights);

        airport.RunEpoch();

        Assert.All(observer.All, e => Assert.True(e.Time <= Airport.EpochLength));
    }
}
