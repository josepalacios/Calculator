using StringCalculator.Core.Exceptions;
using StringCalculator.Core.Interfaces;
using System.Text.RegularExpressions;

namespace StringCalculator.Core.Services
{
    public class StringCalculator : ICalculator
    {
        public int Add(string numbers)
        {
            if (string.IsNullOrEmpty(numbers))
                return 0;

            // Parse custom or default delimiters
            var (delimiters, numbersString) = ParseDelimiters(numbers);

            var parts = numbersString.Split(delimiters, StringSplitOptions.None);

            var parsedNumbers = new List<int>();
            foreach (var part in parts)
            {
                parsedNumbers.Add(ParseNumber(part));
            }

            // Check for negative numbers
            var negatives = parsedNumbers.Where(n => n < 0).ToList();
            if (negatives.Any())
            {
                throw new NegativeNumberException(negatives);
            }

            return parsedNumbers.Sum();
        }

        private (string[] delimiters, string numbers) ParseDelimiters(string input)
        {
            // Requirement 8: Check for multiple custom delimiters: //[delim1][delim2]...\n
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

            // Requirement 6: Check for custom delimiter format: //{delimiter}\n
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

            // Default delimiters
            return (new[] { ",", "\n" }, input);
        }

        private int ParseNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return 0;

            if (!int.TryParse(value.Trim(), out var number))
                return 0;

            // Ignore numbers greater than 1000
            if (number > 1000)
                return 0;

            return number;
        }
    }
}
