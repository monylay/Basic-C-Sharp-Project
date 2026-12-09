using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main_Method_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MathOperations math = new MathOperations(); //Instantiate math operations class

            int result1 = math.Calculate(5); //call method with an integer

            Console.WriteLine(result1);

            int result2 = math.Calculate(7.5m); //call method with decimal

            Console.WriteLine(result2); //display result

            int result3 = math.Calculate("20"); //third method by passing in a string

            Console.WriteLine("String result: " + result3);

        }

        
    }
}
