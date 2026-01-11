using StringCalculator.Core.Interfaces;
using StringCalculator.Core.Services;
using StringCalculator.Core.Exceptions;

var calculator = new StringCalculator.Core.Services.StringCalculator();

Console.WriteLine("String Calculator - Enter a comma-separated string (max 2 numbers)");
Console.WriteLine("Examples: 20, 1,5000, 4,-3");
Console.WriteLine();

Console.Write("Enter numbers: ");
var input = Console.ReadLine() ?? string.Empty;

try
{
    var result = calculator.Add(input);
    Console.WriteLine($"Result: {result}");
}
catch (TooManyNumbersException ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error: {ex.Message}");
    Console.ResetColor();
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Unexpected error: {ex.Message}");
    Console.ResetColor();
}