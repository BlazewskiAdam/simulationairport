# Airport Console Application

[![CI](https://github.com/BlazewskiAdam/simulationairport/actions/workflows/ci.yml/badge.svg)](https://github.com/BlazewskiAdam/simulationairport/actions/workflows/ci.yml)

## Overview
The Airport Simulation project is a C# console application designed to simulate airport operations. It provides functionalities to manage flights, passengers, and other airport-related activities.

## Setup Instructions
1. Ensure you have the .NET 8 SDK installed on your machine (`global.json` pins the 8.0 SDK).
2. Clone the repository or download the project files.
3. Open a terminal and navigate to the project directory.
4. Restore the project dependencies by running:
   ```
   dotnet restore AirportSimulation.sln
   ```
5. Build the project using:
   ```
   dotnet build AirportSimulation.sln
   ```

## Usage
To run the application, use the following command in the terminal:
```
dotnet run --project src/AirportSimulator.Cli
dotnet run --project src/AirportSimulator.Cli -- --seed 42 --fast
```

| Option | Effect |
| --- | --- |
| `--seed <number>` | Seed for the random draws. The same seed and the same menu inputs give the same results. Without it a seed is picked and printed, so any run can be repeated. |
| `--fast` | Print simulation events without pausing. |

Each epoch is three hours of simulated time. Planes start boarding 15 minutes apart, depart
30 minutes later (plus a 30-minute delay when delayed) and land after a 60-minute flight:

```
--- Epoch 1 ---
[Day 1 06:00] Plane PLEU-1: passengers are boarding.
[Day 1 06:15] Plane PLEU-2: passengers are boarding.
[Day 1 06:30] Plane PLEU-1: departed.
[Day 1 06:45] Plane PLEU-2: flight delayed by 30 minutes.
[Day 1 07:15] Plane PLEU-2: departed.
[Day 1 07:30] Plane PLEU-1: landed.
[Day 1 07:30] Plane PLEU-1: flight status COMPLETED
[Day 1 08:15] Plane PLEU-2: landed.
[Day 1 08:15] Plane PLEU-2: flight status DELAYED
```

## Tests
```
dotnet test AirportSimulation.sln
```
The engine tests live in `tests/AirportSimulator.Core.Tests` (xUnit). They feed the
engine a scripted sequence of random draws, so every scenario (completed, delayed or
canceled flight, staffing levels, finances) is deterministic. GitHub Actions runs the
build and the tests on every push to `master` and on every pull request.

## Project structure
```
AirportSimulation.sln
src/
  AirportSimulator.Core/   simulation engine: airport, flights, planes, staff, finances
  AirportSimulator.Cli/    console menu and console output of simulation events
tests/
  AirportSimulator.Core.Tests/   xUnit tests for the engine
```

The engine does not write to the console and does not wait. Each epoch it draws every
flight's outcome, puts the flight's events on an `EventQueue` ordered by simulated time and
delivers them to an `ISimulationObserver`. The console app's observer prints each event
with its time and pauses in proportion to the simulated time that passed.

## Features
- Manage flights (arrival and departure)
- Track passengers
- Simulate airport operations

## Contributing
Contributions are welcome! Please feel free to submit a pull request or open an issue for any suggestions or improvements.
