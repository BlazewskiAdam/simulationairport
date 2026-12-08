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
            Console.WriteLine("\n ----- SYMULACJA LOTNISKA ------");
            Console.WriteLine("1. Uruchom symulacje ");
            Console.WriteLine($"2. Dodaj samolot (max {Airport.MaxPlanes})");
            Console.WriteLine("3. Dodaj pracownika");
            Console.WriteLine("4. Zmień cenę biletu");
            Console.WriteLine("5. Wyświetl budżet i podsumowanie");
            Console.WriteLine("0. Wyjście");
            Console.Write("Wybierz opcję: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    airport.RunSimulation();
                    Console.WriteLine("symulacja zakonczona");
                    airport.SaveStatistics(clearFile: true);
                    break;

                case "2":
                    Console.WriteLine(airport.TryAddPlane() ? "Dodano samolot." : "nie ma dostepnych samolotow");
                    break;

                case "3":
                    Console.WriteLine("Typ pracownika do dodania: 1-Ochrona, 2-Odprawa");
                    string type = Console.ReadLine();
                    Console.Write("Ile chcesz dodać pracowników tego typu? ");
                    int count = int.Parse(Console.ReadLine());

                    if (type == "1")
                        airport.HireEmployees(EmployeeRole.Security, count);
                    else if (type == "2")
                        airport.HireEmployees(EmployeeRole.CheckIn, count);
                    Console.WriteLine("Dodano pracowników.");
                    break;

                case "4":
                    Console.Write("Nowa cena biletu: ");
                    airport.TicketPrice = int.Parse(Console.ReadLine());
                    Console.WriteLine("Zmieniono cenę biletu.");
                    break;

                case "5":
                    Console.WriteLine("==========================");
                    Console.Write("\n");
                    Console.WriteLine($"Budżet: {airport.Budget}");
                    Console.WriteLine($"Liczba samolotów: {airport.Planes.Count}");
                    Console.WriteLine($"Liczba pracowników: {airport.Employees.Count}");
                    Console.WriteLine($"Cena biletu: {airport.TicketPrice}");
                    Console.Write("\n");
                    Console.WriteLine("==========================");
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Nieprawidłowa opcja.");
                    break;
            }
        }
    }
}
