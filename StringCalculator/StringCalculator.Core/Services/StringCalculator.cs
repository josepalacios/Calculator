using StringCalculator.Core.Exceptions;
using StringCalculator.Core.Interfaces;
using StringCalculator.Core.Models;
using System.Text.RegularExpressions;

namespace StringCalculator.Core.Services
{
    public class StringCalculator : ICalculator
    {
        private readonly CalculatorOptions _options;

        public StringCalculator(CalculatorOptions? options = null)
        {
            _options = options ?? new CalculatorOptions();
        }

        public CalculationResult Calculate(string numbers)
        {
            if (string.IsNullOrEmpty(numbers))
                return new CalculationResult(0, "0 = 0");

            // Parse custom or default delimiters
            var (delimiters, numbersString) = ParseDelimiters(numbers);

            var parts = numbersString.Split(delimiters, StringSplitOptions.None);

            var parsedNumbers = new List<int>();
            foreach (var part in parts)
            {
                parsedNumbers.Add(ParseNumber(part));
            }

            // Check for negative numbers if enabled
            if (_options.DenyNegativeNumbers)
            {
                var negatives = parsedNumbers.Where(n => n < 0).ToList();
                if (negatives.Any())
                {
                    throw new NegativeNumberException(negatives);
                }
            }

            var result = parsedNumbers.Sum();
            var formula = BuildFormula(parsedNumbers, result);

            return new CalculationResult(result, formula);
        }

        public int Add(string numbers)
        {
            return Calculate(numbers).Result;
        }

        private string BuildFormula(List<int> numbers, int result)
        {
            if (!numbers.Any())
                return "0 = 0";

            var numbersString = string.Join("+", numbers);
            return $"{numbersString} = {result}";
        }

        private (string[] delimiters, string numbers) ParseDelimiters(string input)
        {
            // Check for multiple custom delimiters: //[delim1][delim2]...\n
            if (input.StartsWith("//["))
            {
                var match = Regex.Match(input, @"^//(\[.+?\])+\n");
                if (match.Success)
                {
                    var delimiterSection = match.Value;
                    var delimiterMatches = Regex.Matches(delimiterSection, @"\[(.+?)\]");
                    var customDelimiters = delimiterMatches
                        .Select(m => m.Groups[1].Value)
                        .ToArray();

                    var numbersString = input.Substring(match.Length);
                    return (customDelimiters, numbersString);
                }
            }

            // Check for custom delimiter format: //{delimiter}\n
            if (input.StartsWith("//"))
            {
                var newlineIndex = input.IndexOf('\n');
                if (newlineIndex > 2)
                {
                    var delimiter = input.Substring(2, newlineIndex - 2);
                    var numbersString = input.Substring(newlineIndex + 1);
                    return (new[] { delimiter }, numbersString);
                }
            }

            // Default delimiters (comma and alternate delimiter from options)
            return (new[] { ",", _options.AlternateDelimiter }, input);
        }

        private int ParseNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return 0;

            if (!int.TryParse(value.Trim(), out var number))
                return 0;

            // Ignore numbers greater than upper bound from options
            if (number > _options.UpperBound)
                return 0;

            return number;
        }
    }
}
