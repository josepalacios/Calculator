using StringCalculator.Core.Interfaces;

namespace StringCalculator.Core.Services
{
    public class StringCalculator : ICalculator
    {
        public int Add(string numbers)
        {
            if (string.IsNullOrEmpty(numbers))
                return 0;

            // Requirement 3: Support both comma and newline as delimiters
            var delimiters = new[] { ",", "\n" };
            var parts = numbers.Split(delimiters, StringSplitOptions.None);

            var sum = 0;
            foreach (var part in parts)
            {
                sum += ParseNumber(part);
            }

            return sum;
        }

        private int ParseNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return 0;

            if (!int.TryParse(value.Trim(), out var number))
                return 0;

            return number;
        }
    }
}
