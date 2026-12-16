using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parsing_Enums_Submission
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ask user to enter the current day of the week
            Console.WriteLine("Please enter the current day of the week: ");

            //store user input as string
            string userInput = Console.ReadLine();

            try
            {

                //convert user string input into daysofweek enum value
                DaysOfWeek today = (DaysOfWeek)Enum.Parse(typeof(DaysOfWeek), userInput, true);

                //check whether the converted value exists in the enum
                if (!Enum.IsDefined(typeof(DaysOfWeek), today))
                {
                    //throw an exception if the value is not a valid enum
                    throw new ArgumentException();
                }

                //display current day of the week
                Console.WriteLine("Today is " + today);
            }
            catch (ArgumentException)
            {
                //display error message if the user enters an invalid day
                Console.WriteLine("Please enter an actual day of the week.");
            }
            Console.ReadLine();
        }
    }
}
