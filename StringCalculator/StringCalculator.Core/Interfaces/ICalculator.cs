using StringCalculator.Core.Models;

namespace StringCalculator.Core.Interfaces
{
    public interface ICalculator
    {
        CalculationResult Calculate(string numbers);

        // Keep old method for backward compatibility
        int Add(string numbers);
    }
}
