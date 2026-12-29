using System;
using AirportSimulator.Core;

namespace AirportSimulator.Cli;

public static class Program
{
    public static int Main(string[] args)
    {
        if (!CommandLineOptions.TryParse(args, out var options, out string error))
        {
            Console.Error.WriteLine(error);
            Console.Error.WriteLine(CommandLineOptions.Usage);
            return 1;
        }
        if (options.ShowHelp)
        {
            Console.WriteLine(CommandLineOptions.Usage);
            return 0;
        }

        int seed = options.Seed ?? Random.Shared.Next();
        Console.WriteLine($"Seed: {seed} (run with --seed {seed} to repeat this simulation)");

        Plane plane1 = new Plane(true, null);
        Employee security1 = new SecurityWorker("John");
        Employee checkin1 = new CheckInWorker("Kate");

        var observer = new ConsoleSimulationObserver(options.Fast ? 0 : 10);
        Airport airport = new Airport(100, plane1, security1, checkin1, observer, new Random(seed));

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
            if (choice == null) return 0; // end of input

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
                    EmployeeRole? role = Console.ReadLine() switch
                    {
                        "1" => EmployeeRole.Security,
                        "2" => EmployeeRole.CheckIn,
                        _ => null,
                    };
                    if (role == null)
                    {
                        Console.WriteLine("Invalid staff type.");
                        break;
                    }

                    Console.Write("How many staff of this type? ");
                    if (!TryReadNonNegativeInt(out int count)) break;

                    airport.HireEmployees(role.Value, count);
                    Console.WriteLine("Staff hired.");
                    break;

                case "4":
                    Console.Write("New ticket price: ");
                    if (!TryReadNonNegativeInt(out int price)) break;

                    airport.TicketPrice = price;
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
                    return 0;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    private static bool TryReadNonNegativeInt(out int value)
    {
        if (int.TryParse(Console.ReadLine(), out value) && value >= 0) return true;

        Console.WriteLine("Please enter a whole number, 0 or more.");
        return false;
    }
}
