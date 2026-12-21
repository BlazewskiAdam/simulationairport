using System.Linq;

namespace AirportSimulator.Core.Tests;

public class FinanceTests
{
    private const int StartBudget = 100000;
    private const int Fuel = 9000;
    private const int DelayCost = 7000;
    private const int StaffSalary = 3000;
    private const int RepairCost = 8000;

    private static Airport AirportWithOnePlaneAndTwoStaff(params int[] draws)
    {
        var airport = new Airport(100, new Plane(true, null), new SecurityWorker("S"), new CheckInWorker("C"),
            random: new ScriptedRandom(draws));
        airport.Planes.Clear();
        airport.Employees.Clear();
        airport.Planes.Add(new Plane(true, null));
        airport.Employees.Add(new SecurityWorker("S"));
        airport.Employees.Add(new CheckInWorker("C"));
        return airport;
    }

    [Fact]
    public void Budget_starts_at_100000()
    {
        Assert.Equal(StartBudget, AirportWithOnePlaneAndTwoStaff().Budget);
    }

    [Fact]
    public void Profit_is_income_minus_salaries_and_fuel()
    {
        var airport = AirportWithOnePlaneAndTwoStaff(Draws.AnyName, Draws.NotCanceled, Draws.NotDelayed);
        airport.RunEpoch();

        int profit = airport.SettleProfit();

        int expected = 124 * 100 - 2 * StaffSalary - Fuel;
        Assert.Equal(expected, profit);
        Assert.Equal(StartBudget + expected, airport.Budget);
    }

    [Fact]
    public void Delay_adds_a_delay_cost()
    {
        var airport = AirportWithOnePlaneAndTwoStaff(Draws.AnyName, Draws.NotCanceled, Draws.Delayed);
        airport.RunEpoch();

        int profit = airport.SettleProfit();

        Assert.Equal(124 * 100 - 2 * StaffSalary - Fuel - DelayCost, profit);
    }

    [Fact]
    public void Canceled_flight_costs_no_fuel()
    {
        var airport = AirportWithOnePlaneAndTwoStaff(Draws.AnyName, Draws.Canceled, Draws.Weather);
        airport.RunEpoch();

        Assert.Equal(-2 * StaffSalary, airport.SettleProfit());
    }

    [Fact]
    public void Higher_ticket_price_with_the_same_flights_changes_income_by_demand()
    {
        var cheap = AirportWithOnePlaneAndTwoStaff(Draws.AnyName, Draws.NotCanceled, Draws.NotDelayed);
        var pricey = AirportWithOnePlaneAndTwoStaff(Draws.AnyName, Draws.NotCanceled, Draws.NotDelayed);
        pricey.TicketPrice = 200;

        cheap.RunEpoch();
        pricey.RunEpoch();

        Assert.Equal(124 * 100, cheap.Planes.Single().IncomeTotal);
        Assert.Equal(67 * 200, pricey.Planes.Single().IncomeTotal);
    }

    [Fact]
    public void Technical_failure_is_repaired_and_charged()
    {
        var airport = AirportWithOnePlaneAndTwoStaff(Draws.AnyName, Draws.Canceled, Draws.TechnicalFailure);
        airport.RunEpoch();

        var plane = airport.Planes.Single();
        Assert.Equal(1, plane.RepairsTotal);
        Assert.True(plane.IsOperational);
        Assert.Equal(-2 * StaffSalary - RepairCost, airport.SettleProfit());
    }

    [Fact]
    public void Weather_cancellation_needs_no_repair()
    {
        var airport = AirportWithOnePlaneAndTwoStaff(Draws.AnyName, Draws.Canceled, Draws.Weather);
        airport.RunEpoch();

        Assert.Equal(0, airport.Planes.Single().RepairsTotal);
    }

    [Fact]
    public void Each_settlement_counts_only_flights_since_the_previous_one()
    {
        var airport = AirportWithOnePlaneAndTwoStaff(
            Draws.AnyName, Draws.NotCanceled, Draws.NotDelayed,
            Draws.AnyName, Draws.NotCanceled, Draws.Delayed);

        airport.RunEpoch();
        int first = airport.SettleProfit();
        airport.RunEpoch();
        int second = airport.SettleProfit();

        Assert.Equal(124 * 100 - 2 * StaffSalary - Fuel, first);
        Assert.Equal(124 * 100 - 2 * StaffSalary - Fuel - DelayCost, second);
        Assert.Equal(StartBudget + first + second, airport.Budget);
    }

    [Fact]
    public void Settlement_without_new_flights_only_pays_salaries()
    {
        var airport = AirportWithOnePlaneAndTwoStaff(Draws.AnyName, Draws.NotCanceled, Draws.NotDelayed);
        airport.RunEpoch();
        airport.SettleProfit();

        Assert.Equal(-2 * StaffSalary, airport.SettleProfit());
    }
}
