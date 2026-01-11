using StringCalculator.Core.Interfaces;
using StringCalculator.Core.Services;

var calculator = new StringCalculator.Core.Services.StringCalculator();

Console.WriteLine("String Calculator - Enter comma-separated numbers");
Console.WriteLine("Examples: 20, 1,5000, 1,2,3,4,5,6,7,8,9,10,11,12");
Console.WriteLine();

Console.Write("Enter numbers: ");
var input = Console.ReadLine() ?? string.Empty;

try
{
    var result = calculator.Add(input);
    Console.WriteLine($"Result: {result}");
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Unexpected error: {ex.Message}");
    Console.ResetColor();
}