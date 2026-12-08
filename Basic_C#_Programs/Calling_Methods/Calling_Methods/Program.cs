using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calling_Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MathOperations math = new MathOperations(); //create object of the mathoperations class

            Console.WriteLine("Please enter a number. "); //ask user to enter a number
            int number = Convert.ToInt32(Console.ReadLine());

            //call each method and store returned integer
            int addition = math.Add(number);
            int multiplication = math.Multiply(number);
            int subtraction = math.Subtract(number);

            //display results to the console
            Console.WriteLine("Addition result: " + addition);
            Console.WriteLine("Mutiplication result: " + multiplication);
            Console.WriteLine("Subtraction result: " + subtraction);

            Console.ReadLine();

        }
    }
}
