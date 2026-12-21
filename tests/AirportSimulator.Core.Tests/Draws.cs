namespace AirportSimulator.Core.Tests;

/// <summary>
/// Named values for ScriptedRandom. Per plane and epoch the engine draws:
/// pilot name (0-8), cancel roll (0-99), then either the delay roll (0-99)
/// or, for a canceled flight, the cancel reason (0 weather, 1 failure).
/// </summary>
internal static class Draws
{
    public const int AnyName = 0;
    public const int NotCanceled = 99;
    public const int Canceled = 0;
    public const int NotDelayed = 99;
    public const int Delayed = 0;
    public const int Weather = 0;
    public const int TechnicalFailure = 1;
}
