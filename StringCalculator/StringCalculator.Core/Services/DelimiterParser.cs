using StringCalculator.Core.Interfaces;
using StringCalculator.Core.Models;

namespace StringCalculator.Core.Services
{


    using System.Text.RegularExpressions;

    public class DelimiterParser : IDelimiterParser
    {
        private readonly CalculatorOptions _options;

        public DelimiterParser(CalculatorOptions options)
        {
            _options = options;
        }

        public (string[] delimiters, string numbers) Parse(string input)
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

            // Default delimiters
            return (new[] { ",", _options.AlternateDelimiter }, input);
        }
    }
}
