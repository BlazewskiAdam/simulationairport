using System;

namespace AirportSimulator.Cli;

/// <summary>Options parsed from the command line.</summary>
public sealed class CommandLineOptions
{
    public const string Usage =
        "Usage: AirportSimulator.Cli [--seed <number>] [--fast]\n" +
        "  --seed <number>  seed for the random draws; the same seed and inputs give the same results\n" +
        "  --fast           print simulation events without pausing";

    /// <summary>The seed given with --seed, or null to pick one at random.</summary>
    public int? Seed { get; private set; }

    public bool Fast { get; private set; }

    public bool ShowHelp { get; private set; }

    /// <summary>Parses the arguments; returns false with an error message for invalid input.</summary>
    public static bool TryParse(string[] args, out CommandLineOptions options, out string error)
    {
        options = new CommandLineOptions();
        error = null;

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--seed":
                    if (i + 1 >= args.Length || !int.TryParse(args[i + 1], out int seed))
                    {
                        error = "--seed needs a whole number, for example --seed 42.";
                        return false;
                    }
                    options.Seed = seed;
                    i++;
                    break;

                case "--fast":
                    options.Fast = true;
                    break;

                case "-h":
                case "--help":
                    options.ShowHelp = true;
                    break;

                default:
                    error = $"Unknown option '{args[i]}'.";
                    return false;
            }
        }

        return true;
    }
}
