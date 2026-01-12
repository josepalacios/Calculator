namespace StringCalculator.Core.Interfaces
{
    public interface IDelimiterParser
    {
        (string[] delimiters, string numbers) Parse(string input);
    }
}
