using System;
using System.Collections.Generic;

namespace AirportSimulator.Core.Tests;

/// <summary>
/// A Random that returns a fixed sequence from Next(maxValue), so a test
/// decides every draw the engine makes. Fails loudly if the engine makes
/// more draws than the test planned for.
/// </summary>
internal sealed class ScriptedRandom : Random
{
    private readonly Queue<int> values;

    public ScriptedRandom(params int[] values)
    {
        this.values = new Queue<int>(values);
    }

    public override int Next(int maxValue)
    {
        if (values.Count == 0)
            throw new InvalidOperationException("ScriptedRandom ran out of values.");

        int value = values.Dequeue();
        if (value < 0 || value >= maxValue)
            throw new InvalidOperationException($"Scripted value {value} is outside [0, {maxValue}).");
        return value;
    }
}
