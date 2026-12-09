using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Method_Class_Submission
{
    public class MathOperations
    {
        public void Calculate(int numberOne, int numberTwo)
        {
            int result = numberOne * 5; //perform math on the first integer

            Console.WriteLine("Math result: " + result); //display result of the math

            Console.WriteLine("Second number: " + numberTwo); //display second integer
        }
    }
}
