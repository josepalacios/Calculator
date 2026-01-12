using StringCalculator.Core.Interfaces;
using StringCalculator.Core.Models;

namespace StringCalculator.Core.Services
{
    public class NumberParser : INumberParser
    {
        private readonly CalculatorOptions _options;

        public NumberParser(CalculatorOptions options)
        {
            _options = options;
        }

        public int Parse(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return 0;

            if (!int.TryParse(value.Trim(), out var number))
                return 0;

            // Ignore numbers greater than upper bound
            if (number > _options.UpperBound)
                return 0;

            return number;
        }
    }
}
