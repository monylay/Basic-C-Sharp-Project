using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Branching_Submission_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int currentWeight = 50;
            int currentDimension = 50;
            Console.WriteLine("Welcome To Package Express. Please follow the Instructions below.");
            Console.WriteLine("Please enter the package weight:"); //Prompt user to enter package weight
            int weight = Convert.ToInt32(Console.ReadLine()); //Convert user input to integer

            if (weight >= currentWeight) //Check if weight is greater than or equal to 50
            {
                Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
                Console.ReadLine();
                return; //Exit the program if weight is too heavy
            }
            Console.WriteLine("Please ensure that the package dimensions are less than 50 inches.");
            Console.WriteLine("Please enter the package width: "); //Prompt user to enter package width
            int width = Convert.ToInt32(Console.ReadLine()); //Convert user input to integer
            Console.WriteLine("Please enter the package height: "); //Prompt user to enter package height
            int height = Convert.ToInt32(Console.ReadLine()); //Convert user input to integer
            Console.WriteLine("Please enter the package length: "); //Prompt user to enter package length
            int length = Convert.ToInt32(Console.ReadLine()); //Convert user input to integer

            if (width + height + length > currentDimension)
            {
                Console.WriteLine("Package too big to be shipped via Package Express.");
                Console.ReadLine();
                return; //Exit the program if dimensions are too large
            }
            else
            {
                int total = width * height * length * weight; //Calculate total cost based on dimensions and weight
                Console.WriteLine("Your estimated total for shipping this package is: $" + total / 100.00); //Display total cost in dollars
                Console.WriteLine("Thank you!");
                Console.ReadLine();
            }
        }
    }
}
