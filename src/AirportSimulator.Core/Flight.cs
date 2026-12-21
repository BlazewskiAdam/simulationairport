using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace AirportSimulator.Core;

public class Flight
{
    private static int lastFlightNumber;
    private readonly Random random;

    public string FlightNumber { get; }
    public Plane AssignedPlane { get; }
    public int PassengerCount { get; set; }
    public string Status { get; set; }
    public int DelayMinutes { get; set; }
    public string CancelReason { get; set; }
    public List<Passenger> Passengers { get; set; } = new List<Passenger>();

    public Flight(Plane assignedPlane, Random random = null)
    {
        this.random = random ?? new Random();
        FlightNumber = "FL" + Interlocked.Increment(ref lastFlightNumber);
        AssignedPlane = assignedPlane;
        DelayMinutes = 30;
    }

    public void Schedule(List<Plane> planes, List<Employee> employees)
    {
        int minCheckIn = planes.Count * 2;
        int minSecurity = planes.Count;

        int checkInCount = employees.Count(e => e is CheckInWorker);
        int securityCount = employees.Count(e => e is SecurityWorker);

        int delayChance = 20;

        delayChance += Math.Max(0, minCheckIn - checkInCount) * 10;
        delayChance += Math.Max(0, minSecurity - securityCount) * 10;

        delayChance -= Math.Max(0, checkInCount - minCheckIn) * 5;
        delayChance -= Math.Max(0, securityCount - minSecurity) * 5;

        if (delayChance < 5) delayChance = 5;
        if (delayChance > 70) delayChance = 70;

        const int cancelChance = 15;

        if (random.Next(100) < cancelChance)
        {
            Status = "Canceled";
            return;
        }

        if (random.Next(100) < delayChance)
        {
            Status = "Delayed";
            DelayMinutes = 30;
        }
        else
        {
            Status = "Ready";
            DelayMinutes = 0;
        }
    }

    public string DrawCancelReason()
    {
        if (random.Next(2) == 0)
        {
            return "Flight canceled due to bad weather.";
        }

        AssignedPlane.IsOperational = false;
        return "Flight canceled due to a technical failure.";
    }

    public void GeneratePassengers(int count, string name)
    {
        for (int i = 0; i < count; i++)
        {
            string id = $"{FlightNumber}-P{Passengers.Count + 1}";
            Passengers.Add(new Passenger(name, id));
        }
    }
}
