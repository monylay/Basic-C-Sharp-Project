using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boolean_Logic_Submission_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("What is your age?"); // Prompt the user for their age
            int age = Convert.ToInt32(Console.ReadLine()); // Read the user's input and convert it to an integer

            Console.WriteLine("Have you ever had a DUI? (true/false)"); // Prompt the user for DUI status
            bool hasDUI = Convert.ToBoolean(Console.ReadLine()); // Read the user's input and convert it to a boolean

            Console.WriteLine("How many speeding tickets do you have?"); // Prompt the user for the number of speeding tickets
            int numTickets = Convert.ToInt32(Console.ReadLine()); // Read the user's input and convert it to an integer


            if (age > 15 && !hasDUI && numTickets <= 3) // Check if the user meets all the conditions for insurance qualification
            {
                Console.WriteLine("You are qualified for insurance."); // If the user meets all the conditions, they are qualified for insurance
            }
            else
            {
                Console.WriteLine("You are not qualified for insurance."); // If the user does not meet all the conditions, they are not qualified for insurance
            }
        }
    }
}
