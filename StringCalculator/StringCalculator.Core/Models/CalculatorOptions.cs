namespace StringCalculator.Core.Models
{
    public class CalculatorOptions
    {
        public bool DenyNegativeNumbers { get; set; } = true;
        public int UpperBound { get; set; } = 1000;
        public string AlternateDelimiter { get; set; } = "\n";
    }
}
