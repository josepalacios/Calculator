namespace StringCalculator.Core.Exceptions
{
    public class NegativeNumberException : Exception
    {
        public IReadOnlyList<int> NegativeNumbers { get; }

        public NegativeNumberException(IEnumerable<int> negativeNumbers)
            : base($"Negative numbers not allowed: {string.Join(", ", negativeNumbers)}")
        {
            NegativeNumbers = negativeNumbers.ToList();
        }
    }
}
