using StringCalculator.Core.Services;
using StringCalculator.Core.Exceptions;

var calculator = new StringCalculator.Core.Services.StringCalculator();

Console.WriteLine("String Calculator - Enter numbers with custom or default delimiters");
Console.WriteLine("Examples:");
Console.WriteLine("  Default: 1,2,3 or 1\\n2,3");
Console.WriteLine("  Custom (single char): //#\\n2#5");
Console.WriteLine("  Custom (any length): //[***]\\n11***22***33");
Console.WriteLine("  Multiple delimiters: //[*][!!][r9r]\\n11r9r22*33!!44");
Console.WriteLine();
Console.WriteLine("Rules:");
Console.WriteLine("  - Negative numbers are not allowed");
Console.WriteLine("  - Numbers greater than 1000 will be ignored");
Console.WriteLine("  - Use \\n for newline in input");
Console.WriteLine();

Console.Write("Enter numbers: ");
var input = Console.ReadLine() ?? string.Empty;

// Replace literal \n with actual newline
input = input.Replace("\\n", "\n");

try
{
    var result = calculator.Calculate(input);
    Console.WriteLine($"Formula: {result.Formula}");
    Console.WriteLine($"Result: {result.Result}");
}
catch (NegativeNumberException ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error: {ex.Message}");
    Console.ResetColor();
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error: {ex.Message}");
    Console.ResetColor();
}