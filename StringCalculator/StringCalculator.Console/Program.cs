using StringCalculator.Core.Services;

var calculator = new StringCalculator.Core.Services.StringCalculator();

Console.WriteLine("String Calculator - Enter comma or newline separated numbers");
Console.WriteLine("Examples: 20, 1,5000, 1\\n2,3");
Console.WriteLine("Note: Use \\n for newline in input");
Console.WriteLine();

Console.Write("Enter numbers: ");
var input = Console.ReadLine() ?? string.Empty;

// Replace literal \n with actual newline for testing
input = input.Replace("\\n", "\n");

try
{
    var result = calculator.Add(input);
    Console.WriteLine($"Result: {result}");
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error: {ex.Message}");
    Console.ResetColor();
}