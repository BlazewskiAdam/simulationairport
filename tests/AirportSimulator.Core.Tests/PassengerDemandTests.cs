namespace AirportSimulator.Core.Tests;

public class PassengerDemandTests
{
    [Theory]
    [InlineData(0, 180)]
    [InlineData(100, 124)]
    [InlineData(150, 95)]
    [InlineData(300, 10)]
    public void Demand_falls_linearly_with_ticket_price(int ticketPrice, int expectedPassengers)
    {
        Assert.Equal(expectedPassengers, Airport.CalculatePassengers(ticketPrice));
    }

    [Theory]
    [InlineData(301)]
    [InlineData(1000)]
    public void Demand_never_drops_below_ten_passengers(int ticketPrice)
    {
        Assert.Equal(10, Airport.CalculatePassengers(ticketPrice));
    }
}
