using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Method_Class_Submission
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MathOperations math = new MathOperations();

            //math.Calculate(10, 20);

            math.Calculate(numberOne: 10, numberTwo: 20);

            Console.WriteLine();

            Console.WriteLine("Named Parameters: ");
            math.Calculate(numberOne: 15, numberTwo: 30);

            Console.ReadLine();
        }
    }
}
