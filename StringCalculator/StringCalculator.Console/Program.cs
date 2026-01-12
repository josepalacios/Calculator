using StringCalculator.Core.Services;
using StringCalculator.Core.Exceptions;
using StringCalculator.Core.Models;

// Parse command line arguments
var options = new CalculatorOptions();
var showHelp = false;

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--alternate-delimiter":
        case "-d":
            if (i + 1 < args.Length)
            {
                var delimiter = args[++i];
                // Handle special escape sequences
                options.AlternateDelimiter = delimiter
                    .Replace("\\n", "\n")
                    .Replace("\\t", "\t")
                    .Replace("\\r", "\r");
            }
            else
            {
                Console.WriteLine("Error: --alternate-delimiter requires a value");
                return 1;
            }
            break;

        case "--allow-negatives":
        case "-n":
            options.DenyNegativeNumbers = false;
            break;

        case "--upper-bound":
        case "-u":
            if (i + 1 < args.Length && int.TryParse(args[++i], out var bound))
            {
                options.UpperBound = bound;
            }
            else
            {
                Console.WriteLine("Error: --upper-bound requires a valid integer");
                return 1;
            }
            break;

        case "--help":
        case "-h":
        case "/?":
            showHelp = true;
            break;

        default:
            Console.WriteLine($"Unknown argument: {args[i]}");
            Console.WriteLine("Use --help for usage information");
            return 1;
    }
}

if (showHelp)
{
    Console.WriteLine("STRING CALCULATOR");
    Console.WriteLine();
    Console.WriteLine("USAGE:");
    Console.WriteLine("  StringCalculator [options]");
    Console.WriteLine();
    Console.WriteLine("OPTIONS:");
    Console.WriteLine("  -d, --alternate-delimiter <delimiter>");
    Console.WriteLine("      Set alternate delimiter (default: \\n)");
    Console.WriteLine("      Examples: -d \";\"  or  -d \"\\t\"");
    Console.WriteLine();
    Console.WriteLine("  -n, --allow-negatives");
    Console.WriteLine("      Allow negative numbers in calculations");
    Console.WriteLine("      (by default, negative numbers throw an error)");
    Console.WriteLine();
    Console.WriteLine("  -u, --upper-bound <number>");
    Console.WriteLine("      Set upper bound for valid numbers (default: 1000)");
    Console.WriteLine("      Numbers above this value will be ignored");
    Console.WriteLine("      Example: -u 500");
    Console.WriteLine();
    Console.WriteLine("  -h, --help");
    Console.WriteLine("      Show this help message");
    Console.WriteLine();
    Console.WriteLine("EXAMPLES:");
    Console.WriteLine("  StringCalculator");
    Console.WriteLine("  StringCalculator --allow-negatives");
    Console.WriteLine("  StringCalculator --upper-bound 500");
    Console.WriteLine("  StringCalculator -d \";\" -u 2000 -n");
    Console.WriteLine();
    Console.WriteLine("Press Ctrl+C to exit the calculator");
    return 0;
}

var calculator = new StringCalculator.Core.Services.StringCalculator(options);

Console.WriteLine("==============================================");
Console.WriteLine("       STRING CALCULATOR");
Console.WriteLine("==============================================");
Console.WriteLine();
Console.WriteLine("CONFIGURATION:");
Console.WriteLine($"  • Upper Bound: {options.UpperBound}");
Console.WriteLine($"  • Allow Negatives: {!options.DenyNegativeNumbers}");
Console.WriteLine($"  • Alternate Delimiter: {EscapeDelimiter(options.AlternateDelimiter)}");
Console.WriteLine();
Console.WriteLine("SUPPORTED FORMATS:");
Console.WriteLine("  • Default: 1,2,3 or 1\\n2,3");
Console.WriteLine("  • Custom (single char): //#\\n2#5");
Console.WriteLine("  • Custom (any length): //[***]\\n11***22***33");
Console.WriteLine("  • Multiple delimiters: //[*][!!][r9r]\\n11r9r22*33!!44");
Console.WriteLine();
Console.WriteLine("Use \\n for newline in input");
Console.WriteLine("Press Ctrl+C to exit");
Console.WriteLine("==============================================");
Console.WriteLine();

// Setup Ctrl+C handler
Console.CancelKeyPress += (sender, e) =>
{
    Console.WriteLine();
    Console.WriteLine("==============================================");
    Console.WriteLine("Thank you for using String Calculator!");
    Console.WriteLine("==============================================");
    Environment.Exit(0);
};

// Main loop
int calculationCount = 0;
while (true)
{
    try
    {
        calculationCount++;
        Console.Write($"[{calculationCount}] Enter expression: ");
        var input = Console.ReadLine();

        if (input == null)
        {
            Console.WriteLine();
            Console.WriteLine("End of input detected. Exiting...");
            break;
        }

        input = input.Replace("\\n", "\n");

        var result = calculator.Calculate(input);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"    Formula: {result.Formula}");
        Console.WriteLine($"    Result: {result.Result}");
        Console.ResetColor();
        Console.WriteLine();
    }
    catch (NegativeNumberException ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"    ✗ Error: {ex.Message}");
        Console.ResetColor();
        Console.WriteLine();
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"    ✗ Unexpected error: {ex.Message}");
        Console.ResetColor();
        Console.WriteLine();
    }
}

return 0;

static string EscapeDelimiter(string delimiter)
{
    return delimiter
        .Replace("\n", "\\n")
        .Replace("\t", "\\t")
        .Replace("\r", "\\r");
}