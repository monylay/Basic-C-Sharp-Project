using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_Submission_Assignment
{
     class Program
    {
        static void Main(string[] args)
        {
            MathOperations math = new MathOperations(); // instantiate the math operatons class

            Console.WriteLine("Please enter a number: "); //ask user to enter a number

            int userNumber = Convert.ToInt32(Console.ReadLine()); //Convert user input into integer

            math.DivideNumber(userNumber); // call the method and pass in the users number

            math.DivideWithOutput(userNumber, out int answer); //call the method with an output parameter

            Console.WriteLine("Output parameter result: " + answer); //display output parameter

            math.DivideNumber(15); // call the original method using an integer

            math.DivideNumber(15.0m); // call the overloaded method using a decimal

            //StaticMath.DivideNumber(userNumber); //Call static method


            Console.ReadLine();
        }
    }
}
