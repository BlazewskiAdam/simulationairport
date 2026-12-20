using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AirportSimulator.Core;

public class Airport
{
    public const int MaxPlanes = 5;
    public const int DefaultEpochCount = 15;

    private const int InitialBudget = 100000;
    private const int FuelCostPerFlight = 9000;
    private const int RepairCost = 8000;
    private const int DelayCost = 7000;

    private static readonly List<string> PilotNames = new List<string>
    {
        "John", "Anna", "Walter", "Katarzyna", "Jaroslaw", "Jan", "Krol", "Wiktoria", "Henry"
    };

    private readonly Random random;
    private readonly ISimulationObserver observer;

    // Plane totals already included in an earlier SettleProfit call.
    private int settledIncome;
    private int settledFlights;
    private int settledDelayed;
    private int settledRepairs;

    public int Budget { get; private set; }
    public int TotalProfit { get; set; }
    public int TicketPrice { get; set; }
    public List<Plane> Planes { get; set; }
    public List<Employee> Employees { get; set; }
    public List<Flight> Flights { get; set; }

    public Airport(int initialTicketPrice, Plane initialPlane, Employee securityWorker, Employee checkInWorker,
        ISimulationObserver observer = null, Random random = null)
    {
        this.observer = observer ?? NullSimulationObserver.Instance;
        this.random = random ?? new Random();
        TicketPrice = initialTicketPrice;
        Planes = new List<Plane>();
        Employees = new List<Employee>();
        Flights = new List<Flight>();
        Budget = InitialBudget;

        if (initialPlane != null) Planes.Add(initialPlane);
        if (securityWorker != null) Employees.Add(securityWorker);
        if (checkInWorker != null) Employees.Add(checkInWorker);
    }

    public string GenerateName()
    {
        return PilotNames[random.Next(PilotNames.Count)];
    }

    /// <summary>Runs <paramref name="epochs"/> epochs and settles the profit once at the end.</summary>
    public int RunSimulation(int epochs = DefaultEpochCount)
    {
        for (int i = 0; i < epochs; i++) RunEpoch();
        return SettleProfit();
    }

    /// <summary>Adds a new operational plane unless the fleet is already full.</summary>
    public bool TryAddPlane()
    {
        if (Planes.Count >= MaxPlanes) return false;
        Planes.Add(new Plane(true, null));
        return true;
    }

    public void HireEmployees(EmployeeRole role, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Employees.Add(role switch
            {
                EmployeeRole.Security => new SecurityWorker(GenerateName()),
                EmployeeRole.CheckIn => new CheckInWorker(GenerateName()),
                _ => throw new ArgumentOutOfRangeException(nameof(role), role, null),
            });
        }
    }

    public void RunEpoch()
    {
        foreach (var plane in Planes)
        {
            plane.AssignedPilot = new Pilot(GenerateName());
            var flight = new Flight(plane, random);
            flight.Schedule(Planes, Employees);

            int passengers = CalculatePassengers(TicketPrice);
            flight.PassengerCount = passengers;

            observer.PlaneBoarding(plane);

            if (flight.Status != "Canceled" && flight.Status != "Delayed")
            {
                plane.FlightsTotal++;
                plane.PassengersTotal += passengers;
                plane.IncomeTotal += passengers * TicketPrice;

                observer.PlaneDeparted(plane);
                observer.PlaneLanded(plane);
            }
            else if (flight.Status == "Canceled")
            {
                plane.FlightsCanceled++;
                flight.CancelReason = flight.DrawCancelReason();
                observer.FlightCanceled(plane, flight.CancelReason);

                if (!plane.IsOperational)
                {
                    // The airport repairs a broken plane before its next flight.
                    plane.RepairsTotal++;
                    plane.IsOperational = true;
                }
            }
            else
            {
                plane.FlightsDelayed++;
                plane.FlightsTotal++;
                plane.PassengersTotal += passengers;
                plane.IncomeTotal += passengers * TicketPrice;

                observer.FlightDelayed(plane, flight.DelayMinutes);
                observer.PlaneDeparted(plane);
                observer.PlaneLanded(plane);
            }

            Flights.Add(flight);
            observer.FlightFinished(plane, flight.Status);
        }
    }

    public void RemoveCanceledFlights()
    {
        Flights.RemoveAll(flight => flight.Status == "Canceled");
    }

    internal static int CalculatePassengers(int ticketPrice)
    {
        const int maxPassengers = 180;
        const int minPassengers = 10;
        const int maxPrice = 300;

        int passengers = maxPassengers - (ticketPrice * (maxPassengers - minPassengers) / maxPrice);
        if (passengers < minPassengers) passengers = minPassengers;
        return passengers;
    }

    /// <summary>
    /// Settles one accounting period: income and flight costs since the
    /// previous settlement, plus one round of salaries for the current staff.
    /// The result is added to <see cref="Budget"/>.
    /// </summary>
    public int SettleProfit()
    {
        int income = Planes.Sum(p => p.IncomeTotal);
        int flights = Planes.Sum(p => p.FlightsTotal);
        int delayed = Planes.Sum(p => p.FlightsDelayed);
        int repairs = Planes.Sum(p => p.RepairsTotal);

        int salaries = Employees.Sum(e => (int)e.Salary);
        int fuel = (flights - settledFlights) * FuelCostPerFlight;
        int delay = (delayed - settledDelayed) * DelayCost;
        int repair = (repairs - settledRepairs) * RepairCost;
        int profit = (income - settledIncome) - salaries - fuel - repair - delay;

        settledIncome = income;
        settledFlights = flights;
        settledDelayed = delayed;
        settledRepairs = repairs;

        Budget += profit;
        return profit;
    }

    public void SaveStatistics(string filePath = "statistics.csv", bool clearFile = false)
    {
        string header = "Plane,Pilot,Flights,Delayed,Canceled,Passengers,Income";
        if (clearFile || !File.Exists(filePath))
            File.WriteAllText(filePath, header + Environment.NewLine);

        foreach (var plane in Planes)
        {
            string pilotName = plane.AssignedPilot != null ? plane.AssignedPilot.Name : "none";
            string line = $"{plane.PlaneId},{pilotName},{plane.FlightsTotal},{plane.FlightsDelayed},{plane.FlightsCanceled},{plane.PassengersTotal},{plane.IncomeTotal}";
            File.AppendAllText(filePath, line + Environment.NewLine);
        }
        int netProfit = Budget - InitialBudget;
        File.AppendAllText(filePath, Environment.NewLine + $"Airport net profit:;{netProfit}" + Environment.NewLine);
    }
}
