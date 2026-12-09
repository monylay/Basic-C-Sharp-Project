using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Method_Submission_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Math math = new Math(); //creating instance

            Console.WriteLine("Please enter your first number: "); //ask user input
            int numberOne = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Please enter your second number (optional): ");
            Console.WriteLine("Press Enter to skip. ");
            string secondInput = Console.ReadLine();

            if (secondInput == "")
            {
                Console.WriteLine("Result: " + math.AddNumbers(numberOne)); //call method with only one number
            }
            else
            {
                int numberTwo = Convert.ToInt32(secondInput); // convert second input into an integer

                Console.WriteLine("Result: " + math.AddNumbers(numberOne, numberTwo)); //call method with both numbers
            }
        }
    }
}
