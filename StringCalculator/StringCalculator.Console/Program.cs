using StringCalculator.Core.Services;
using StringCalculator.Core.Exceptions;

var calculator = new StringCalculator.Core.Services.StringCalculator();

Console.WriteLine("==============================================");
Console.WriteLine("       STRING CALCULATOR");
Console.WriteLine("==============================================");
Console.WriteLine();
Console.WriteLine("Supported formats:");
Console.WriteLine("  • Default: 1,2,3 or 1\\n2,3");
Console.WriteLine("  • Custom (single char): //#\\n2#5");
Console.WriteLine("  • Custom (any length): //[***]\\n11***22***33");
Console.WriteLine("  • Multiple delimiters: //[*][!!][r9r]\\n11r9r22*33!!44");
Console.WriteLine();
Console.WriteLine("Rules:");
Console.WriteLine("  • Negative numbers are not allowed");
Console.WriteLine("  • Numbers greater than 1000 will be ignored");
Console.WriteLine("  • Use \\n for newline in input");
Console.WriteLine();
Console.WriteLine("Press Ctrl+C to exit");
Console.WriteLine("==============================================");
Console.WriteLine();

// Setup Ctrl+C handler for graceful exit
Console.CancelKeyPress += (sender, e) =>
{
    Console.WriteLine();
    Console.WriteLine("==============================================");
    Console.WriteLine("Thank you for using String Calculator!");
    Console.WriteLine("==============================================");
    Environment.Exit(0);
};

// Main loop - process entries until Ctrl+C
int calculationCount = 0;
while (true)
{
    try
    {
        calculationCount++;
        Console.Write($"[{calculationCount}] Enter expression: ");
        var input = Console.ReadLine();

        // Handle EOF (Ctrl+D on Unix, Ctrl+Z on Windows)
        if (input == null)
        {
            Console.WriteLine();
            Console.WriteLine("End of input detected. Exiting...");
            break;
        }

        // Replace literal \n with actual newline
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