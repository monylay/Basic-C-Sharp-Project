using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calling_Methods
{
    public class MathOperations
    {
        //method 1 add 10 to received number
        public int Add(int number)
        {
            return number + 10;
        }

        //method 2 multiply the received number by 5
        public int Multiply(int number)
        {
            return number * 5;
        }

        //method 3 subtract 3 from the received number
        public int Subtract(int number)
        {
            return number - 3;
        }
    }
}
