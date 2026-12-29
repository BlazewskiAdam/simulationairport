using System;
using System.Collections.Generic;

namespace AirportSimulator.Core.Tests;

public class EventQueueTests
{
    private static SimulationEvent At(int minutes, string tag) =>
        new SimulationEvent(TimeSpan.FromMinutes(minutes), SimulationEventKind.Boarding, Detail: tag);

    private static List<string> Drain(EventQueue queue)
    {
        var tags = new List<string>();
        while (queue.TryDequeue(out var e)) tags.Add(e.Detail);
        return tags;
    }

    [Fact]
    public void Events_come_out_in_time_order()
    {
        var queue = new EventQueue();
        queue.Schedule(At(90, "c"));
        queue.Schedule(At(0, "a"));
        queue.Schedule(At(30, "b"));

        Assert.Equal(new[] { "a", "b", "c" }, Drain(queue));
    }

    [Fact]
    public void Events_at_the_same_time_keep_their_scheduling_order()
    {
        var queue = new EventQueue();
        queue.Schedule(At(60, "landed"));
        queue.Schedule(At(60, "finished"));
        queue.Schedule(At(60, "boarding of the next plane"));

        Assert.Equal(new[] { "landed", "finished", "boarding of the next plane" }, Drain(queue));
    }

    [Fact]
    public void Empty_queue_returns_nothing()
    {
        var queue = new EventQueue();

        Assert.False(queue.TryDequeue(out _));
        Assert.Equal(0, queue.Count);
    }
}
