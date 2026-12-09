using System;
using AirportSimulator.Core;

namespace AirportSimulator.Cli;

public static class Program
{
    public static void Main(string[] args)
    {
        Plane plane1 = new Plane(true, null);
        Employee security1 = new SecurityWorker("John");
        Employee checkin1 = new CheckInWorker("Kate");

        Airport airport = new Airport(100, plane1, security1, checkin1, new ConsoleSimulationObserver());

        while (true)
        {
            Console.WriteLine("\n ----- AIRPORT SIMULATION ------");
            Console.WriteLine("1. Run simulation");
            Console.WriteLine($"2. Add plane (max {Airport.MaxPlanes})");
            Console.WriteLine("3. Hire staff");
            Console.WriteLine("4. Change ticket price");
            Console.WriteLine("5. Show budget and summary");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    airport.RunSimulation();
                    Console.WriteLine("Simulation finished.");
                    airport.SaveStatistics(clearFile: true);
                    break;

                case "2":
                    Console.WriteLine(airport.TryAddPlane() ? "Plane added." : "No more planes available.");
                    break;

                case "3":
                    Console.WriteLine("Staff type to hire: 1 - Security, 2 - Check-in");
                    string type = Console.ReadLine();
                    Console.Write("How many staff of this type? ");
                    int count = int.Parse(Console.ReadLine());

                    if (type == "1")
                        airport.HireEmployees(EmployeeRole.Security, count);
                    else if (type == "2")
                        airport.HireEmployees(EmployeeRole.CheckIn, count);
                    Console.WriteLine("Staff hired.");
                    break;

                case "4":
                    Console.Write("New ticket price: ");
                    airport.TicketPrice = int.Parse(Console.ReadLine());
                    Console.WriteLine("Ticket price changed.");
                    break;

                case "5":
                    Console.WriteLine("==========================");
                    Console.Write("\n");
                    Console.WriteLine($"Budget: {airport.Budget}");
                    Console.WriteLine($"Planes: {airport.Planes.Count}");
                    Console.WriteLine($"Staff: {airport.Employees.Count}");
                    Console.WriteLine($"Ticket price: {airport.TicketPrice}");
                    Console.Write("\n");
                    Console.WriteLine("==========================");
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}
