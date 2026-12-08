namespace AirportSimulator.Core;

public class Passenger
{
    public string Name { get; }
    public string PassengerId { get; }

    public Passenger(string name, string passengerId)
    {
        Name = name;
        PassengerId = passengerId;
    }
}
