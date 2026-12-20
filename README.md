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

The engine does not write to the console and does not wait. It reports what happens
(boarding, departure, landing, delay, cancellation) through `ISimulationObserver`;
the console app implements that interface with messages and short pauses.

## Features
- Manage flights (arrival and departure)
- Track passengers
- Simulate airport operations

## Contributing
Contributions are welcome! Please feel free to submit a pull request or open an issue for any suggestions or improvements.
