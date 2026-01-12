using StringCalculator.Core.Exceptions;
using StringCalculator.Core.Interfaces;
using StringCalculator.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StringCalculator.Core.Services
{
    public class NegativeNumberValidator : INumberValidator
    {
        private readonly CalculatorOptions _options;

        public NegativeNumberValidator(CalculatorOptions options)
        {
            _options = options;
        }

        public void Validate(IEnumerable<int> numbers)
        {
            if (!_options.DenyNegativeNumbers)
                return;

            var negatives = numbers.Where(n => n < 0).ToList();

            if (negatives.Any())
                throw new NegativeNumberException(negatives);
        }
    }
}
