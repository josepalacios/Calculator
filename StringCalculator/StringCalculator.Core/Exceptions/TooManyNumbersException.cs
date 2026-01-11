using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StringCalculator.Core.Exceptions
{
    public class TooManyNumbersException : Exception
    {
        public TooManyNumbersException(int count): base($"Too many numbers provided. Maximum is 2, but got {count}")
        {
        }
    }
}
