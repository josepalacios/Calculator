using StringCalculator.Core.Interfaces;
using StringCalculator.Core.Models;

namespace StringCalculator.Core.Services
{
    public class StringCalculator : ICalculator
    {
        private readonly IDelimiterParser _delimiterParser;
        private readonly INumberParser _numberParser;
        private readonly INumberValidator _validator;

        public StringCalculator(
            IDelimiterParser delimiterParser,
            INumberParser numberParser,
            INumberValidator validator)
        {
            _delimiterParser = delimiterParser;
            _numberParser = numberParser;
            _validator = validator;
        }

        public CalculationResult Calculate(string numbers)
        {
            if (string.IsNullOrEmpty(numbers))
                return new CalculationResult(0, "0 = 0");

            var (delimiters, numbersString) = _delimiterParser.Parse(numbers);

            var parts = numbersString.Split(delimiters, StringSplitOptions.None);

            var parsedNumbers = new List<int>();
            foreach (var part in parts)
            {
                parsedNumbers.Add(_numberParser.Parse(part));
            }

            _validator.Validate(parsedNumbers);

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
    }
}
