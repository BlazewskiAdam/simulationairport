using System.Collections.Generic;

namespace AirportSimulator.Core;

/// <summary>
/// Events ordered by simulated time. Events at the same time come out
/// in the order they were scheduled.
/// </summary>
public sealed class EventQueue
{
    private readonly PriorityQueue<SimulationEvent, (long Ticks, long Sequence)> queue = new();
    private long sequence;

    public int Count => queue.Count;

    public void Schedule(SimulationEvent simulationEvent)
    {
        queue.Enqueue(simulationEvent, (simulationEvent.Time.Ticks, sequence++));
    }

    public bool TryDequeue(out SimulationEvent simulationEvent)
    {
        return queue.TryDequeue(out simulationEvent, out _);
    }
}
