using System;
using System.IO;

namespace AirportSimulator.Core.Tests;

public class StatisticsTests : IDisposable
{
    private readonly string path = Path.Combine(Path.GetTempPath(), $"airport-stats-{Guid.NewGuid():N}.csv");

    public void Dispose()
    {
        if (File.Exists(path)) File.Delete(path);
    }

    [Fact]
    public void Statistics_file_has_header_one_row_per_plane_and_net_profit()
    {
        var airport = new Airport(100, new Plane(true, null), new SecurityWorker("S"), new CheckInWorker("C"),
            random: new ScriptedRandom(Draws.AnyName, Draws.NotCanceled, Draws.NotDelayed));
        airport.Planes.Clear();
        airport.Employees.Clear();
        airport.TryAddPlane();
        airport.RunSimulation(epochs: 1);

        airport.SaveStatistics(path, clearFile: true);

        string[] lines = File.ReadAllLines(path);
        Assert.Equal("Plane,Pilot,Flights,Delayed,Canceled,Passengers,Income", lines[0]);
        Assert.Matches(@"^PLEU-\d+,John,1,0,0,124,12400$", lines[1]);
        Assert.Equal("", lines[2]);
        Assert.Equal("Airport net profit:;3400", lines[3]);
    }

    [Fact]
    public void Clearing_the_file_replaces_previous_results()
    {
        File.WriteAllText(path, "old content" + Environment.NewLine);
        var airport = new Airport(100, new Plane(true, null), new SecurityWorker("S"), new CheckInWorker("C"));
        airport.Planes.Clear();

        airport.SaveStatistics(path, clearFile: true);

        Assert.DoesNotContain("old content", File.ReadAllText(path));
    }
}
