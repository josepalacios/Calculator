using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StringCalculator.Core.Interfaces
{
    public interface INumberValidator
    {
        void Validate(IEnumerable<int> numbers);
    }
}
